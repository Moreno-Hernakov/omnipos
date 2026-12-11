#Requires -Version 5.1
<#
.SYNOPSIS
    Preview/apply ekstensi transfer T-22 pada db_uas_pos.
.DESCRIPTION
    Default hanya membaca. Apply memerlukan downtime seluruh aplikasi serta backup
    nonkosong yang sudah diuji restore oleh operator. DDL memiliki implicit commit;
    hanya penulisan mapping yang dilindungi transaksi DML.
#>
[CmdletBinding()]
param(
    [string]$ConfigPath = '',
    [string]$MappingCsv = '',
    [switch]$Apply,
    [string]$BackupPath = ''
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2.0
$Database = 'db_uas_pos'
$RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$DefaultOutput = Join-Path $RepoRoot 'src\OmniPos\bin\Debug'
$Stage = 'configuration'
$Connection = $null
$Transaction = $null
$DdlAttempted = $false
$SourcesV1 = "enum('sale','restock','opname','transfer_in','transfer_out','void')"
$SourcesT22 = "enum('sale','restock','opname','transfer_in','transfer_out','void','transfer_cancel')"
$AddTarget = @'
ALTER TABLE stock_transfer_details
  ADD COLUMN tujuan_product_id INT NULL AFTER item_id,
  ADD CONSTRAINT fk_std_tujuan_product
    FOREIGN KEY (tujuan_product_id) REFERENCES products(id) ON DELETE RESTRICT;
'@
$ExtendSource = "ALTER TABLE stock_movements MODIFY COLUMN sumber $SourcesT22 NOT NULL;"

function New-Command {
    param([string]$Sql, [hashtable]$Parameters = @{})
    $command = $Connection.CreateCommand()
    $command.CommandText = $Sql
    $command.CommandTimeout = 300
    if ($null -ne $Transaction) { $command.Transaction = $Transaction }
    foreach ($name in $Parameters.Keys) {
        [void]$command.Parameters.AddWithValue($name, $Parameters[$name])
    }
    return $command
}

function Read-Rows {
    param([string]$Sql, [hashtable]$Parameters = @{})
    $command = New-Command $Sql $Parameters
    $rows = New-Object 'System.Collections.Generic.List[object]'
    try {
        $reader = $command.ExecuteReader()
        try {
            while ($reader.Read()) {
                $row = @{}
                for ($i = 0; $i -lt $reader.FieldCount; $i++) {
                    $value = $null
                    if (-not $reader.IsDBNull($i)) { $value = $reader.GetValue($i) }
                    $row[$reader.GetName($i)] = $value
                }
                $rows.Add($row)
            }
        }
        finally { $reader.Dispose() }
    }
    finally { $command.Dispose() }
    # Wrapper prevents empty/single-row pipeline unrolling.
    return [pscustomobject]@{ Rows = $rows.ToArray() }
}

function Execute-Sql {
    param([string]$Sql, [hashtable]$Parameters = @{})
    $command = New-Command $Sql $Parameters
    try { return $command.ExecuteNonQuery() }
    finally { $command.Dispose() }
}

function Normalize-Type {
    param([string]$Value)
    # Canonicalize syntax whitespace outside quoted ENUM values. Metadata often
    # removes comma spaces while schema_pos.sql keeps them; values/order/case stay exact.
    $lower = $Value.ToLowerInvariant()
    if ($lower.StartsWith('enum(')) {
        $body = $Value.Substring(4)
        $builder = New-Object Text.StringBuilder
        $quoted = $false
        for ($i = 0; $i -lt $body.Length; $i++) {
            $char = $body[$i]
            if ($char -eq "'") {
                [void]$builder.Append($char)
                if ($quoted -and $i + 1 -lt $body.Length -and $body[$i + 1] -eq "'") {
                    [void]$builder.Append($body[$i + 1]); $i++
                }
                else { $quoted = -not $quoted }
            }
            elseif ($quoted -or -not [char]::IsWhiteSpace($char)) { [void]$builder.Append($char) }
        }
        return 'enum' + $builder.ToString()
    }
    return ($lower -replace '\s+', '' -replace '\b(tinyint|smallint|mediumint|int|bigint)\(\d+\)', '$1')
}

function Read-SchemaContract {
    # The shipped new-install schema is the authority for unchanged v1 columns/FKs.
    # Only tujuan_product_id/FK and the final sumber value are optional pre-upgrade.
    $path = Join-Path $RepoRoot 'tools\inventory-tests\fixtures\schema-t22-before-catalog.sql'
    $sql = [IO.File]::ReadAllText($path)
    $tables = [ordered]@{}
    $foreignKeys = @{}
    foreach ($match in [regex]::Matches($sql, '(?ms)CREATE TABLE IF NOT EXISTS `([^`]+)` \((.*?)\) ENGINE=InnoDB')) {
        $name = $match.Groups[1].Value
        $columns = New-Object 'System.Collections.Generic.List[object]'
        foreach ($line in ($match.Groups[2].Value -split '\r?\n')) {
            if ($line -match '^\s*`([^`]+)`\s+((?:ENUM\([^)]*\))|(?:[A-Z]+(?:\([^)]*\))?))(.*)$') {
                $columnName = $Matches[1]; $columnType = $Matches[2]; $tail = $Matches[3]
                $columns.Add(@{
                    Name = $columnName; Type = (Normalize-Type $columnType)
                    Nullable = -not ($tail -match 'NOT NULL|PRIMARY KEY')
                    Auto = ($tail -match 'AUTO_INCREMENT')
                })
            }
        }
        $tables[$name] = $columns.ToArray()
        foreach ($fk in [regex]::Matches($match.Groups[2].Value, '(?s)CONSTRAINT `([^`]+)`\s+FOREIGN KEY \(`([^`]+)`\) REFERENCES `([^`]+)` \(`([^`]+)`\) ON DELETE (CASCADE|RESTRICT|SET NULL)')) {
            $key = $name + '/' + $fk.Groups[1].Value
            $foreignKeys[$key] = ($fk.Groups[2].Value, $fk.Groups[3].Value, $fk.Groups[4].Value, $fk.Groups[5].Value) -join '|'
        }
    }
    if ($tables.Count -ne 16 -or -not $foreignKeys.ContainsKey('stock_transfer_details/fk_std_tujuan_product')) {
        throw 'Kontrak schema_pos.sql tidak dikenali (wajib 16 tabel dan FK tujuan T-22).'
    }
    return [pscustomobject]@{ Tables = $tables; ForeignKeys = $foreignKeys }
}

function Inspect-Schema {
    param([bool]$Final)
    $errors = New-Object 'System.Collections.Generic.List[string]'
    $actualTables = @{}
    foreach ($row in (Read-Rows "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=@db AND TABLE_TYPE='BASE TABLE'" @{ '@db' = $Database }).Rows) {
        $actualTables[$row.TABLE_NAME] = $row.ENGINE
    }
    foreach ($table in $Contract.Tables.Keys) {
        if (-not $actualTables.ContainsKey($table)) { $errors.Add("Tabel wajib tidak ada: $table") }
        elseif ($actualTables[$table] -ne 'InnoDB') { $errors.Add("Engine $table bukan InnoDB") }
    }
    foreach ($table in $actualTables.Keys) {
        if (-not $Contract.Tables.Contains($table)) { $errors.Add("Tabel asing: $table") }
    }
    $allColumns = (Read-Rows 'SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@db ORDER BY TABLE_NAME,ORDINAL_POSITION' @{ '@db' = $Database }).Rows
    $hasTarget = @($allColumns | Where-Object { $_.TABLE_NAME -eq 'stock_transfer_details' -and $_.COLUMN_NAME -eq 'tujuan_product_id' }).Count -eq 1
    $needsEnum = $false
    foreach ($table in $Contract.Tables.Keys) {
        $expected = @($Contract.Tables[$table] | Where-Object { $Final -or $hasTarget -or $_.Name -ne 'tujuan_product_id' -or $table -ne 'stock_transfer_details' })
        $actual = @($allColumns | Where-Object { $_.TABLE_NAME -eq $table })
        if ($expected.Count -ne $actual.Count) { $errors.Add("Jumlah kolom $table berbeda: $($actual.Count), diharapkan $($expected.Count)") }
        for ($i = 0; $i -lt [Math]::Min($expected.Count, $actual.Count); $i++) {
            $e = $expected[$i]; $a = $actual[$i]
            $type = Normalize-Type $a.COLUMN_TYPE
            if ($a.COLUMN_NAME -ne $e.Name) { $errors.Add("Urutan/nama kolom $table berbeda pada posisi $($i + 1): $($a.COLUMN_NAME)") }
            if ($table -eq 'stock_movements' -and $a.COLUMN_NAME -eq 'sumber' -and -not $Final -and $type -ceq $SourcesV1) {
                $needsEnum = $true
            }
            elseif ($type -cne $e.Type) { $errors.Add("Tipe $table.$($a.COLUMN_NAME): $type, diharapkan $($e.Type)") }
            if (($a.IS_NULLABLE -eq 'YES') -ne $e.Nullable) { $errors.Add("Nullability $table.$($a.COLUMN_NAME) berbeda") }
            if (($a.EXTRA -match 'auto_increment') -ne $e.Auto -or $a.EXTRA -match 'VIRTUAL GENERATED|STORED GENERATED') { $errors.Add("Identitas/generated column $table.$($a.COLUMN_NAME) berbeda") }
        }
    }
    $actualFks = @{}
    $fkRows = (Read-Rows @'
SELECT k.TABLE_NAME,k.CONSTRAINT_NAME,k.COLUMN_NAME,k.REFERENCED_TABLE_NAME,
       k.REFERENCED_COLUMN_NAME,k.REFERENCED_TABLE_SCHEMA,r.DELETE_RULE,r.UPDATE_RULE
FROM information_schema.KEY_COLUMN_USAGE k
JOIN information_schema.REFERENTIAL_CONSTRAINTS r
 ON r.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND r.CONSTRAINT_NAME=k.CONSTRAINT_NAME AND r.TABLE_NAME=k.TABLE_NAME
WHERE k.TABLE_SCHEMA=@db AND k.REFERENCED_TABLE_NAME IS NOT NULL
'@ @{ '@db' = $Database }).Rows
    foreach ($row in $fkRows) {
        $key = $row.TABLE_NAME + '/' + $row.CONSTRAINT_NAME
        if ($actualFks.ContainsKey($key)) { $errors.Add("FK majemuk tidak diharapkan: $key") }
        $actualFks[$key] = ($row.COLUMN_NAME, $row.REFERENCED_TABLE_NAME, $row.REFERENCED_COLUMN_NAME, $row.DELETE_RULE) -join '|'
        if ($row.REFERENCED_TABLE_SCHEMA -ne $Database -or $row.UPDATE_RULE -notin @('RESTRICT','NO ACTION')) { $errors.Add("FK asing/update rule berbeda: $key") }
    }
    foreach ($key in $Contract.ForeignKeys.Keys) {
        if (-not $Final -and -not $hasTarget -and $key -eq 'stock_transfer_details/fk_std_tujuan_product') { continue }
        if (-not $actualFks.ContainsKey($key) -or $actualFks[$key] -ne $Contract.ForeignKeys[$key]) { $errors.Add("FK hilang/berbeda: $key") }
    }
    foreach ($key in $actualFks.Keys) {
        if (-not $Contract.ForeignKeys.ContainsKey($key) -or (-not $hasTarget -and $key -eq 'stock_transfer_details/fk_std_tujuan_product')) { $errors.Add("FK asing: $key") }
    }
    $checks = (Read-Rows "SELECT CONSTRAINT_NAME FROM information_schema.TABLE_CONSTRAINTS WHERE TABLE_SCHEMA=@db AND CONSTRAINT_TYPE='CHECK'" @{ '@db' = $Database }).Rows
    foreach ($row in $checks) { $errors.Add("CHECK asing: $($row.CONSTRAINT_NAME)") }
    if ($errors.Count -gt 0) { throw ("Preflight struktur ditolak:`n - " + ($errors -join "`n - ")) }
    return [pscustomobject]@{ HasTarget = $hasTarget; NeedsEnum = $needsEnum }

}
function Check-TargetOrphans {
    param([bool]$HasTarget)
    if (-not $HasTarget) { return }
    $orphans = (Read-Rows @'
SELECT d.id FROM stock_transfer_details d
LEFT JOIN products p ON p.id=d.tujuan_product_id
WHERE d.tujuan_product_id IS NOT NULL AND p.id IS NULL
LIMIT 1
'@).Rows
    if ($orphans.Count -gt 0) { throw "Target produk yatim pada detail $($orphans[0].id); preflight ditolak." }
}

function Read-Details {
    param([bool]$HasTarget, [bool]$Lock)
    $target = 'NULL'
    if ($HasTarget) { $target = 'd.tujuan_product_id' }
    $lockClause = ''
    if ($Lock) { $lockClause = ' FOR UPDATE' }
    return (Read-Rows @"
SELECT d.id,d.transfer_id,d.tipe_item,d.item_id,d.qty,$target AS target,
       t.status,t.ke_branch_id,t.dari_branch_id
FROM stock_transfer_details d LEFT JOIN stock_transfers t ON t.id=d.transfer_id
ORDER BY d.id$lockClause
"@).Rows
}

function Read-CsvMapping {
    $mapping = @{}
    if ([string]::IsNullOrWhiteSpace($MappingCsv)) { return $mapping }
    if (-not (Test-Path -LiteralPath $MappingCsv -PathType Leaf)) { throw 'MappingCsv tidak ditemukan.' }
    $first = $true
    $number = 0
    $encoding = New-Object Text.UTF8Encoding -ArgumentList $false,$true
    foreach ($line in [IO.File]::ReadAllLines((Resolve-Path -LiteralPath $MappingCsv).Path, $encoding)) {
        $number++
        if ([string]::IsNullOrWhiteSpace($line)) { continue }
        $fields = $line.Split(',')
        if ($fields.Count -ne 2) { throw "CSV baris $number harus memiliki tepat dua kolom." }
        if ($first -and $fields[0].Trim() -ceq 'detail_id' -and $fields[1].Trim() -ceq 'tujuan_product_id') { $first = $false; continue }
        $first = $false
        $detail = 0; $product = 0
        if (-not [int]::TryParse($fields[0].Trim(), [ref]$detail) -or $detail -le 0 -or
            -not [int]::TryParse($fields[1].Trim(), [ref]$product) -or $product -le 0) { throw "CSV baris $number harus berisi integer > 0." }
        if ($mapping.ContainsKey($detail)) { throw "CSV detail_id $detail duplikat." }
        $mapping[$detail] = $product
    }
    return $mapping
}

function Validate-Mapping {
    param([object[]]$Details, [hashtable]$Mapping)
    $byId = @{}
    $writes = @{}
    foreach ($row in $Details) {
        $byId[[int]$row.id] = $row
        if ($null -eq $row.status) { throw "Detail $($row.id) tidak memiliki header transfer." }
        if ($row.tipe_item -eq 'material' -and $null -ne $row.target) { throw "Detail bahan $($row.id) harus memiliki target NULL." }
        if ($row.status -eq 'pending' -and $row.tipe_item -eq 'product' -and $null -eq $row.target -and -not $Mapping.ContainsKey([int]$row.id)) {
            throw "Detail produk pending $($row.id) belum dipetakan; lengkapi MappingCsv sebelum DDL."
        }
        if ($row.status -eq 'pending' -and $row.tipe_item -eq 'product' -and $null -ne $row.target) {
            # Existing mappings may be inactive now, but their branch and retail
            # identity must remain valid, with or without a matching CSV row.
            $existing = (Read-Rows 'SELECT branch_id,tipe FROM products WHERE id=@id' @{ '@id' = $row.target }).Rows
            if ($existing.Count -ne 1 -or $existing[0].branch_id -ne $row.ke_branch_id -or $existing[0].tipe -ne 'retail') {
                throw "Detail $($row.id): target existing harus retail di cabang tujuan."
            }
        }
    }
    foreach ($id in $Mapping.Keys) {
        if (-not $byId.ContainsKey($id) -or $byId[$id].status -ne 'pending' -or $byId[$id].tipe_item -ne 'product') { throw "CSV detail $id bukan pending product target." }
        $row = $byId[$id]
        if ($null -ne $row.target) {
            if ([int]$row.target -ne $Mapping[$id]) { throw "Detail $id memiliki target existing berbeda; tidak boleh ditimpa." }
            continue
        }
        $products = (Read-Rows 'SELECT branch_id,tipe,is_active FROM products WHERE id=@id' @{ '@id' = $Mapping[$id] }).Rows
        if ($products.Count -ne 1) { throw "Detail ${id}: produk tujuan tidak ada." }
        $product = $products[0]
        if ($product.branch_id -ne $row.ke_branch_id -or $product.tipe -ne 'retail' -or $null -eq $product.is_active -or [int]$product.is_active -ne 1) { throw "Detail ${id}: target harus retail aktif di cabang tujuan." }
        $writes[$id] = $Mapping[$id]
    }
    return $writes
}

function Data-Fingerprints {
    # Stream rows in PK order. Length-framed UTF-8 plus a separate NULL marker
    # distinguishes empty strings, separators, trailing spaces and NULL precisely.
    # SHA-256 fingerprints do not substitute for an operator backup restore test.
    $result = @{}
    foreach ($table in $Contract.Tables.Keys) {
        $columns = @($Contract.Tables[$table] | Where-Object { $table -ne 'stock_transfer_details' -or $_.Name -ne 'tujuan_product_id' } | ForEach-Object { '`' + $_.Name + '`' })
        $command = New-Command ("SELECT " + ($columns -join ',') + " FROM ``$table`` ORDER BY id")
        $hash = [Security.Cryptography.SHA256]::Create()
        $count = [long]0
        try {
            $reader = $command.ExecuteReader()
            try {
                while ($reader.Read()) {
                    for ($i = 0; $i -lt $reader.FieldCount; $i++) {
                        if ($reader.IsDBNull($i)) { $bytes = [byte[]]@(0) }
                        else {
                            $value = $reader.GetValue($i)
                            if ($value -is [DateTime]) { $text = $value.ToString('yyyy-MM-dd HH:mm:ss.fffffff', [Globalization.CultureInfo]::InvariantCulture) }
                            else { $text = [Convert]::ToString($value, [Globalization.CultureInfo]::InvariantCulture) }
                            $payload = [Text.Encoding]::UTF8.GetBytes($text)
                            [byte[]]$prefix = [byte[]]@(1) + [BitConverter]::GetBytes([long]$payload.Length)
                            [void]$hash.TransformBlock($prefix, 0, $prefix.Length, $null, 0)
                            $bytes = $payload
                        }
                        [void]$hash.TransformBlock($bytes, 0, $bytes.Length, $null, 0)
                    }
                    $count++
                }
            }
            finally { $reader.Dispose() }
            [void]$hash.TransformFinalBlock([byte[]]@(), 0, 0)
            $result[$table] = @{ Count = $count; Hash = [BitConverter]::ToString($hash.Hash) }
        }
        finally { $hash.Dispose(); $command.Dispose() }
    }
    return $result
}

function Compare-Fingerprints {
    param([hashtable]$Before, [hashtable]$After)
    foreach ($table in $Before.Keys) {
        if ($Before[$table]['Count'] -ne $After[$table]['Count'] -or $Before[$table]['Hash'] -cne $After[$table]['Hash']) { throw "Data/jumlah baris $table berubah; migration belum terverifikasi." }
    }
}

try {
    if ([string]::IsNullOrWhiteSpace($ConfigPath)) { $ConfigPath = Join-Path $DefaultOutput 'OmniPos.exe.config' }
    if (-not (Test-Path -LiteralPath $ConfigPath -PathType Leaf)) { throw 'ConfigPath tidak ditemukan. Build aplikasi atau gunakan config salinan.' }
    $ConfigPath = (Resolve-Path -LiteralPath $ConfigPath).Path
    $configDirectory = Split-Path -Parent $ConfigPath
    $probeDirectories = @($configDirectory, $DefaultOutput) | Where-Object { Test-Path -LiteralPath $_ -PathType Container } | Select-Object -Unique
    $script:AssemblyProbeDirectories = @($probeDirectories)
    # PowerShell's default AppDomain probes its own directory, not an arbitrary
    # copied app output. Resolve every MySql.Data package dependency from the
    # config/output folders, including System.Runtime.CompilerServices.Unsafe.
    $script:AssemblyResolveHandler = [System.ResolveEventHandler]{
        param($sender, $eventArgs)
        $requested = New-Object System.Reflection.AssemblyName -ArgumentList $eventArgs.Name
        foreach ($directory in $script:AssemblyProbeDirectories) {
            $candidate = Join-Path $directory ($requested.Name + '.dll')
            if (Test-Path -LiteralPath $candidate -PathType Leaf) {
                return [System.Reflection.Assembly]::LoadFrom($candidate)
            }
        }
        return $null
    }
    [AppDomain]::CurrentDomain.add_AssemblyResolve($script:AssemblyResolveHandler)
    $dll = Join-Path $configDirectory 'MySql.Data.dll'
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { $dll = Join-Path $DefaultOutput 'MySql.Data.dll' }
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw 'MySql.Data.dll tidak ditemukan; build aplikasi terlebih dahulu.' }
    [void][Reflection.Assembly]::LoadFrom($dll)
    $xml = New-Object Xml.XmlDocument
    $xml.Load($ConfigPath)
    $node = $xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']")
    if ($null -eq $node) { throw 'Connection string OmniPosDb tidak ditemukan.' }
    $builder = New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder
    $builder.set_ConnectionString($node.GetAttribute('connectionString'))
    if ($builder.Database -cne $Database) { throw 'Database wajib db_uas_pos; nama database lain tidak diterima.' }
    Write-Host "Target: server=$($builder.Server) port=$($builder.Port) database=$Database"
    if ($Apply) {
        if ([string]::IsNullOrWhiteSpace($BackupPath) -or -not (Test-Path -LiteralPath $BackupPath -PathType Leaf)) { throw '-Apply memerlukan BackupPath file existing nonkosong.' }
        if ((Get-Item -LiteralPath $BackupPath).Length -le 0) { throw 'BackupPath kosong.' }
        Write-Host 'Prasyarat Apply: seluruh aplikasi target ditutup; operator sudah menguji restore backup pada salinan.'
        Write-Host 'BackupPath hanya membuktikan keberadaan file nonkosong, bukan validitas isi backup.'
    }
    $Connection = New-Object MySql.Data.MySqlClient.MySqlConnection -ArgumentList ($builder.get_ConnectionString())
    $Connection.Open()
    $Stage = 'preflight schema'
    $Contract = Read-SchemaContract
    $schema = Inspect-Schema $false
    Check-TargetOrphans $schema.HasTarget
    $details = @(Read-Details $schema.HasTarget $false)
    $detailsById = @{}
    foreach ($row in $details) { $detailsById[[int]$row.id] = $row }
    $pending = @($details | Where-Object { $_.status -eq 'pending' -and $_.tipe_item -eq 'product' })
    Write-Host "Pending product: $($pending.Count); belum terpetakan: $(@($pending | Where-Object { $null -eq $_.target }).Count)"
    if (-not $schema.HasTarget) { Write-Host $AddTarget }
    if ($schema.NeedsEnum) { Write-Host $ExtendSource }
    if ($schema.HasTarget -and -not $schema.NeedsEnum) { Write-Host 'DDL: tidak ada; struktur sudah T-22.' }
    $Stage = 'preflight mapping'
    $mapping = Read-CsvMapping
    $writes = Validate-Mapping $details $mapping
    Write-Host "Mapping baru tervalidasi: $($writes.Count)"
    if (-not $Apply) { Write-Host 'PLAN selesai; tidak ada perubahan yang ditulis.'; exit 0 }
    if ($schema.HasTarget -and -not $schema.NeedsEnum -and $writes.Count -eq 0) { Write-Host 'Apply no-op; struktur dan mapping sudah lengkap.'; exit 0 }

    $Stage = 'snapshot data sebelum DDL'
    $before = Data-Fingerprints
    if (-not $schema.HasTarget) { $Stage = 'DDL column/FK'; $DdlAttempted = $true; [void](Execute-Sql $AddTarget) }
    if ($schema.NeedsEnum) { $Stage = 'DDL sumber'; $DdlAttempted = $true; [void](Execute-Sql $ExtendSource) }
    $Stage = 'revalidation dan mapping DML'
    $Transaction = $Connection.BeginTransaction([Data.IsolationLevel]::RepeatableRead)
    try {
        [void](Inspect-Schema $true)
        Compare-Fingerprints $before (Data-Fingerprints)
        $locked = @(Read-Details $true $true)
        if ($locked.Count -ne $details.Count) { throw 'Jumlah detail berubah sejak preflight.' }
        foreach ($row in $locked) {
            if (-not $detailsById.ContainsKey([int]$row.id)) { throw 'Identitas detail berubah sejak preflight.' }
            $old = $detailsById[[int]$row.id]
            foreach ($field in @('transfer_id','tipe_item','item_id','qty','status','ke_branch_id','dari_branch_id','target')) {
                if ($row[$field] -ne $old[$field]) { throw "Header/detail $($row.id) berubah sejak preflight ($field)." }
            }
        }
        $revalidated = Validate-Mapping $locked $mapping
        if ($revalidated.Count -ne $writes.Count) { throw 'Mapping berubah sejak preflight; batalkan DML.' }
        foreach ($id in $writes.Keys) {
            if (-not $revalidated.ContainsKey($id) -or $revalidated[$id] -ne $writes[$id]) { throw 'Header/detail berubah sejak preflight.' }
            $changed = Execute-Sql 'UPDATE stock_transfer_details SET tujuan_product_id=@target WHERE id=@id AND tujuan_product_id IS NULL' @{ '@id' = $id; '@target' = $writes[$id] }
            if ($changed -ne 1) { throw "Mapping detail $id tidak dapat ditulis." }
        }
        $Stage = 'verification sebelum commit DML'
        [void](Inspect-Schema $true)
        $afterDetails = @(Read-Details $true $false)
        [void](Validate-Mapping $afterDetails $mapping)
        foreach ($row in $afterDetails) {
            if (-not $detailsById.ContainsKey([int]$row.id)) { throw 'Jumlah/identitas detail berubah.' }
            $expected = $detailsById[[int]$row.id].target
            if ($writes.ContainsKey([int]$row.id)) { $expected = $writes[[int]$row.id] }
            if ($row.target -ne $expected) { throw "Target detail $($row.id) berbeda dari mapping yang disetujui." }
        }
        Compare-Fingerprints $before (Data-Fingerprints)
        $Transaction.Commit()
    }
    catch { $Transaction.Rollback(); throw }
    finally { $Transaction.Dispose(); $Transaction = $null }
    $Stage = 'verification setelah commit'
    [void](Inspect-Schema $true)
    [void](Validate-Mapping @(Read-Details $true $false) $mapping)
    Compare-Fingerprints $before (Data-Fingerprints)
    Write-Host 'Migration T-22 selesai; struktur/mapping, 16 row counts dan fingerprint SHA-256 data lama sesuai.'
    exit 0
}
catch {
    [Console]::Error.WriteLine("GAGAL [$Stage]: $($_.Exception.Message)")
    if ($DdlAttempted) { [Console]::Error.WriteLine('DDL melakukan implicit commit; tidak ada rollback DDL atau retry otomatis. Periksa tahap gagal dan pulihkan backup bila perlu.') }
    exit 1
}
finally { if ($null -ne $Connection) { $Connection.Dispose() } }
