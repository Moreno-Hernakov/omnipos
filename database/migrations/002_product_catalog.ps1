#Requires -Version 5.1
[CmdletBinding()]
param([string]$ConfigPath='', [string]$MappingCsv='', [switch]$Apply, [string]$BackupPath='')
$ErrorActionPreference='Stop'
Set-StrictMode -Version 2
$Database='db_uas_pos'
$RepoRoot=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$Output=Join-Path $RepoRoot 'src\OmniPos\bin\Debug'
$Connection=$null; $Transaction=$null; $Stage='configuration'; $DdlAttempted=$false
function Command([string]$Sql,[hashtable]$Parameters=@{}) {
    $c=$Connection.CreateCommand();$c.CommandText=$Sql;$c.CommandTimeout=30
    if($null-ne $Transaction){$c.Transaction=$Transaction}
    foreach($key in $Parameters.Keys){[void]$c.Parameters.AddWithValue($key,$Parameters[$key])};return $c
}
function Rows([string]$Sql,[hashtable]$Parameters=@{}) {
    $c=Command $Sql $Parameters;$list=New-Object 'System.Collections.Generic.List[object]'
    try{$r=$c.ExecuteReader();try{while($r.Read()){$row=@{};for($i=0;$i-lt $r.FieldCount;$i++){$row[$r.GetName($i)]=$null;if(-not $r.IsDBNull($i)){$row[$r.GetName($i)]=$r.GetValue($i)}};$list.Add($row)}}finally{$r.Dispose()}}finally{$c.Dispose()}
    return [pscustomobject]@{Rows=$list.ToArray()}
}
function Exec([string]$Sql,[hashtable]$Parameters=@{}) {$c=Command $Sql $Parameters;try{return $c.ExecuteNonQuery()}finally{$c.Dispose()}}
function Normalize-CatalogType([string]$s){return ($s.ToLowerInvariant()-replace '\s+',''-replace '\b(tinyint|smallint|mediumint|int|bigint)\(\d+\)','$1')}
function Contract([string]$path) {
    $sql=[IO.File]::ReadAllText($path);$tables=@{};$fks=@{};$indexes=@{}
    foreach($m in [regex]::Matches($sql,'(?ms)CREATE TABLE IF NOT EXISTS `([^`]+)` \((.*?)\) ENGINE=InnoDB')) {
        $table=$m.Groups[1].Value;$cols=New-Object 'System.Collections.Generic.List[object]'
        foreach($line in ($m.Groups[2].Value -split '\r?\n')) {
            if($line-match '^\s*`([^`]+)`\s+((?:ENUM\([^)]*\))|(?:[A-Z]+(?:\([^)]*\))?))(.*)$') {
                $columnName=$Matches[1];$columnType=$Matches[2];$tail=$Matches[3]
                $cols.Add(@{Name=$columnName;Type=(Normalize-CatalogType $columnType);Nullable=(-not ($tail-match 'NOT NULL|PRIMARY KEY'));Auto=($tail-match 'AUTO_INCREMENT')})
            }
        };$tables[$table]=$cols.ToArray()
        foreach($f in [regex]::Matches($m.Groups[2].Value,'CONSTRAINT `([^`]+)` FOREIGN KEY \(`([^`]+)`\) REFERENCES `([^`]+)` \(`([^`]+)`\) ON DELETE (CASCADE|RESTRICT|SET NULL)')) {
            $fks[$table+'/'+$f.Groups[1].Value]=($f.Groups[2].Value,$f.Groups[3].Value,$f.Groups[4].Value,$f.Groups[5].Value)-join '|'
        }
        foreach($ix in [regex]::Matches($m.Groups[2].Value,'UNIQUE KEY `([^`]+)` \(([^)]+)\)')) {
            $indexes[$table+'/'+$ix.Groups[1].Value]=($ix.Groups[2].Value-replace '[`\s]','')
        }
    };return @{Tables=$tables;Fks=$fks;Indexes=$indexes}
}
function Inspect($contract) {
    $actual=(Rows "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=@db AND TABLE_TYPE='BASE TABLE'" @{'@db'=$Database}).Rows
    if($actual.Count-ne $contract.Tables.Count){throw 'Jumlah tabel schema tidak sesuai kontrak.'}
    foreach($a in $actual){if(-not $contract.Tables.ContainsKey($a.TABLE_NAME)-or $a.ENGINE-ne 'InnoDB'){throw "Tabel/engine tidak sesuai: $($a.TABLE_NAME)"}}
    foreach($table in $contract.Tables.Keys) {
        $cols=(Rows 'SELECT COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,EXTRA,COLLATION_NAME,COLUMN_DEFAULT FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@db AND TABLE_NAME=@t ORDER BY ORDINAL_POSITION' @{'@db'=$Database;'@t'=$table}).Rows
        $expected=@($contract.Tables[$table]);if($cols.Count-ne $expected.Count){throw "Kolom $table tidak sesuai kontrak."}
        for($i=0;$i-lt $expected.Count;$i++) {
            $a=$cols[$i];$e=$expected[$i]
            if($a.COLUMN_NAME-cne $e.Name-or (Normalize-CatalogType $a.COLUMN_TYPE)-cne $e.Type-or ($a.IS_NULLABLE-eq 'YES')-ne $e.Nullable-or ($a.EXTRA-match 'auto_increment')-ne $e.Auto){throw "Definisi $table.$($e.Name) tidak sesuai kontrak."}
            if($table-eq 'product_catalog'-and $a.COLUMN_NAME-eq 'sku'-and $a.COLLATION_NAME-ne 'ascii_bin'){throw 'Kolasi SKU wajib ascii_bin.'}
        }
    }
    $fk=(Rows 'SELECT k.TABLE_NAME,k.CONSTRAINT_NAME,k.COLUMN_NAME,k.REFERENCED_TABLE_SCHEMA,k.REFERENCED_TABLE_NAME,k.REFERENCED_COLUMN_NAME,r.DELETE_RULE,r.UPDATE_RULE FROM information_schema.KEY_COLUMN_USAGE k JOIN information_schema.REFERENTIAL_CONSTRAINTS r ON r.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND r.TABLE_NAME=k.TABLE_NAME AND r.CONSTRAINT_NAME=k.CONSTRAINT_NAME WHERE k.TABLE_SCHEMA=@db' @{'@db'=$Database}).Rows
    if($fk.Count-ne $contract.Fks.Count){throw 'Jumlah FK tidak sesuai kontrak.'}
    foreach($f in $fk){$key=$f.TABLE_NAME+'/'+$f.CONSTRAINT_NAME;$value=($f.COLUMN_NAME,$f.REFERENCED_TABLE_NAME,$f.REFERENCED_COLUMN_NAME,$f.DELETE_RULE)-join '|';if(-not $contract.Fks.ContainsKey($key)-or $contract.Fks[$key]-cne $value-or $f.REFERENCED_TABLE_SCHEMA-cne $Database-or $f.UPDATE_RULE-notin @('RESTRICT','NO ACTION')){throw "Foreign key salah: $key"}}
    foreach($key in $contract.Indexes.Keys) {
        $parts=$key.Split('/');$ix=(Rows 'SELECT COLUMN_NAME,NON_UNIQUE FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=@db AND TABLE_NAME=@t AND INDEX_NAME=@n ORDER BY SEQ_IN_INDEX' @{'@db'=$Database;'@t'=$parts[0];'@n'=$parts[1]}).Rows
        if(($ix.COLUMN_NAME-join ',')-cne $contract.Indexes[$key]-or @($ix|Where-Object{$_.NON_UNIQUE-ne 0}).Count-ne 0){throw "Unique index salah: $key"}
    }
}
function Fingerprints {
    $result=@{}
    foreach($table in $Baseline.Tables.Keys) {
        $names=@($Baseline.Tables[$table]|ForEach-Object{'`'+$_.Name+'`'})
        $c=Command ('SELECT '+($names-join ',')+' FROM `'+$table+'` ORDER BY id')
        $hash=[Security.Cryptography.SHA256]::Create();$count=0
        try{$r=$c.ExecuteReader();try{while($r.Read()){for($i=0;$i-lt $r.FieldCount;$i++){
            [byte[]]$bytes=@(0)
            if(-not $r.IsDBNull($i)){$v=$r.GetValue($i);if($v-is [DateTime]){$s=$v.ToString('yyyy-MM-dd HH:mm:ss.fffffff',[Globalization.CultureInfo]::InvariantCulture)}else{$s=[Convert]::ToString($v,[Globalization.CultureInfo]::InvariantCulture)};$payload=[Text.Encoding]::UTF8.GetBytes($s);[byte[]]$bytes=@(1)+[BitConverter]::GetBytes([long]$payload.Length)+$payload}
            [void]$hash.TransformBlock($bytes,0,$bytes.Length,$null,0)
        };$count++}}finally{$r.Dispose()};[void]$hash.TransformFinalBlock([byte[]]@(),0,0);$result[$table]="$count/$([BitConverter]::ToString($hash.Hash))"}finally{$c.Dispose();$hash.Dispose()}
    };return $result
}
function Compare-CatalogFingerprints($before){$after=Fingerprints;foreach($key in $before.Keys){if($before[$key]-cne $after[$key]){throw "Data existing berubah: $key"}}}
function ReadMapping {
    $map=@{};$definitions=@{}
    if([string]::IsNullOrWhiteSpace($MappingCsv)){return $map}
    if(-not (Test-Path -LiteralPath $MappingCsv -PathType Leaf)){throw 'MappingCsv tidak ditemukan.'}
    [void][Reflection.Assembly]::LoadWithPartialName('Microsoft.VisualBasic')
    $p=New-Object Microsoft.VisualBasic.FileIO.TextFieldParser -ArgumentList $MappingCsv,([Text.Encoding]::UTF8),$true
    try {
        $p.SetDelimiters(',');$p.HasFieldsEnclosedInQuotes=$true
        if($p.EndOfData){throw 'CSV harus memiliki header product_id,sku,nama_barang.'}
        $header=$p.ReadFields();if(($header-join ',')-cne 'product_id,sku,nama_barang'){throw 'Header CSV harus product_id,sku,nama_barang.'}
        while(-not $p.EndOfData) {
            $f=$p.ReadFields();$id=0
            if($f.Count-ne 3-or -not [int]::TryParse($f[0],[ref]$id)-or $id-le 0){throw 'CSV membutuhkan tiga kolom dan product_id positif.'}
            $sku=$f[1].Trim().ToUpperInvariant();$nama=$f[2].Trim()
            if($sku-cnotmatch '^[A-Z0-9][A-Z0-9._-]{0,49}$'-or $nama.Length-lt 1-or $nama.Length-gt 150){throw 'SKU/nama CSV tidak valid.'}
            if($map.ContainsKey($id)){throw 'product_id CSV duplikat.'}
            if($definitions.ContainsKey($sku)-and $definitions[$sku]-cne $nama){throw 'Definisi SKU CSV berbeda.'}
            $definitions[$sku]=$nama;$map[$id]=@{Sku=$sku;Nama=$nama}
        }
    } finally {$p.Close();$p.Dispose()};return $map
}
function Validate($map,[bool]$final) {
    $projection=if($final){'catalog_product_id'}else{'NULL AS catalog_product_id'}
    $products=(Rows "SELECT id,branch_id,tipe,$projection FROM products").Rows;$byId=@{};$identities=@{};$occupied=@{}
    $catalogs=@{}
    if($final){foreach($c in (Rows 'SELECT id,sku,nama_barang,satuan FROM product_catalog').Rows){$catalogs[[int]$c.id]=$c}}
    foreach($p in $products) {
        $id=[int]$p.id;$byId[$id]=$p
        if($null-ne $p.catalog_product_id) {
            if($p.tipe-ne 'retail'-or -not $catalogs.ContainsKey([int]$p.catalog_product_id)){throw 'Pengaitan existing invalid.'}
            $identities[$id]=$catalogs[[int]$p.catalog_product_id].sku
        }
    }
    foreach($id in $map.Keys) {
        if(-not $byId.ContainsKey($id)-or $byId[$id].tipe-ne 'retail'){throw "Mapping produk$id bukan retail existing."}
        if($identities.ContainsKey($id)-and $identities[$id]-cne $map[$id].Sku){throw 'Pemetaan existing berbeda; tidak boleh ditimpa.'}
        foreach($c in $catalogs.Values){if($c.sku-ceq $map[$id].Sku-and ($c.nama_barang-cne $map[$id].Nama-or $c.satuan-cne 'pcs')){throw 'Definisi katalog existing berbeda.'}}
        $identities[$id]=$map[$id].Sku
    }
    foreach($id in $identities.Keys){$key=$byId[$id].branch_id.ToString()+'/'+$identities[$id];if($occupied.ContainsKey($key)){throw 'Duplikat cabang+SKU.'};$occupied[$key]=$id}
    $snapshot=if($final){'d.catalog_product_id'}else{'NULL AS catalog_product_id'}
    $pending=(Rows "SELECT d.id,d.transfer_id,d.tipe_item,d.item_id,d.tujuan_product_id,d.qty,$snapshot,h.dari_branch_id,h.ke_branch_id,h.nomor_transfer FROM stock_transfer_details d JOIN stock_transfers h ON h.id=d.transfer_id WHERE h.status='pending' ORDER BY d.id").Rows
    foreach($d in $pending) {
        if($d.dari_branch_id-eq $d.ke_branch_id-or $d.qty-le 0){throw 'Pending cabang/qty tidak valid.'}
        if($d.tipe_item-eq 'material') {
            if($null-ne $d.tujuan_product_id-or $null-ne $d.catalog_product_id){throw 'Pending bahan memiliki target/snapshot retail.'}
            if((Rows 'SELECT id FROM raw_materials WHERE id=@id' @{'@id'=$d.item_id}).Rows.Count-ne 1){throw 'Identitas bahan pending tidak ditemukan.'}
            continue
        }
        $s=[int]$d.item_id;$target=if($null-eq $d.tujuan_product_id){0}else{[int]$d.tujuan_product_id}
        if(-not $identities.ContainsKey($s)-or -not $identities.ContainsKey($target)-or $identities[$s]-cne $identities[$target]){throw 'Pending retail belum terverifikasi seidentitas; batalkan lewat build recovery sebelum migrasi.'}
        if($byId[$s].branch_id-ne $d.dari_branch_id-or $byId[$target].branch_id-ne $d.ke_branch_id){throw 'Cabang produk pending berbeda.'}
        if($null-ne $d.catalog_product_id-and (-not $catalogs.ContainsKey([int]$d.catalog_product_id)-or $catalogs[[int]$d.catalog_product_id].sku-cne $identities[$s])){throw 'Snapshot pending existing berbeda.'}
        if($d.qty-ne [decimal]::Truncate($d.qty)){throw 'Qty retail pending pecahan.'}
    }
    # Validate original dispatch ledger as grouped source quantities, not guessed balances.
    foreach($h in (Rows "SELECT id,dari_branch_id,nomor_transfer FROM stock_transfers WHERE status='pending'").Rows) {
        $details=@($pending|Where-Object{$_.transfer_id-eq $h.id});if($details.Count-eq 0){throw 'Pending tanpa detail.'}
        $totals=@{};foreach($d in $details){$key=$d.tipe_item+'/'+$d.item_id;if(-not $totals.ContainsKey($key)){$totals[$key]=[decimal]0};$totals[$key]+=[decimal]$d.qty}
        $ledger=@{};foreach($m in (Rows "SELECT branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,nomor_dokumen FROM stock_movements WHERE sumber='transfer_out' AND ref_id=@id" @{'@id'=$h.id}).Rows) {
            if($m.tipe_item-ne 'product'-and $m.tipe_item-ne 'material'){throw 'Tipe ledger pending tidak valid.'}
            $limit=if($m.tipe_item-eq 'product'){[decimal]99999999}else{[decimal]99999999.99}
            foreach($number in @($m.qty,$m.stok_sebelum,$m.stok_sesudah)) {
                if($number-lt 0-or $number-gt $limit-or [decimal]::Round($number,2)-ne $number-or ($m.tipe_item-eq 'product'-and [decimal]::Truncate($number)-ne $number)){throw 'Presisi/batas ledger pending tidak valid.'}
            }
            if($m.branch_id-ne $h.dari_branch_id-or $m.arah-ne 'out'-or $m.qty-le 0-or $m.stok_sebelum-lt $m.qty-or $m.stok_sesudah-ne ($m.stok_sebelum-$m.qty)-or $m.nomor_dokumen-cne $h.nomor_transfer){throw 'Ledger pending tidak sehat.'}
            $key=$m.tipe_item+'/'+$m.item_id;if(-not $ledger.ContainsKey($key)){$ledger[$key]=[decimal]0};$ledger[$key]+=[decimal]$m.qty
        }
        if($ledger.Count-ne $totals.Count){throw 'Ledger pending tidak cocok detail.'};foreach($key in $totals.Keys){if(-not $ledger.ContainsKey($key)-or $ledger[$key]-ne $totals[$key]){throw 'Ledger pending tidak cocok jumlah.'}}
    }
    Write-Host "Retail belum tertaut: $(@($products|Where-Object{$_.tipe-eq 'retail'-and -not $identities.ContainsKey([int]$_.id)}).Count); pending:$($pending.Count)"
}
try {
    if([string]::IsNullOrWhiteSpace($ConfigPath)){$ConfigPath=Join-Path $Output 'OmniPos.exe.config'}
    $configDirectory=Split-Path -Parent (Resolve-Path -LiteralPath $ConfigPath).Path
    $script:ProbeDirectories=@($configDirectory,$Output)
    $script:ResolveHandler=[ResolveEventHandler]{param($sender,$eventArgs);$name=(New-Object Reflection.AssemblyName $eventArgs.Name).Name;foreach($dir in $script:ProbeDirectories){$candidate=Join-Path $dir ($name+'.dll');if(Test-Path -LiteralPath $candidate){return [Reflection.Assembly]::LoadFrom($candidate)}};return $null}
    [AppDomain]::CurrentDomain.add_AssemblyResolve($script:ResolveHandler)
    $dll=Join-Path $configDirectory 'MySql.Data.dll';if(-not(Test-Path $dll)){$dll=Join-Path $Output 'MySql.Data.dll'}
    [void][Reflection.Assembly]::LoadFrom($dll)
    $xml=New-Object Xml.XmlDocument;$xml.Load((Resolve-Path $ConfigPath).Path)
    $node=$xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']");if($null-eq $node){throw 'Koneksi OmniPosDb tidak ditemukan.'}
    $b=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder;$b.set_ConnectionString($node.GetAttribute('connectionString'))
    if($b.Database-cne $Database){throw 'Database wajib db_uas_pos.'}
    Write-Host "Target:$($b.Server):$($b.Port)/$Database"
    if($Apply){if([string]::IsNullOrWhiteSpace($BackupPath)-or -not(Test-Path -LiteralPath $BackupPath -PathType Leaf)-or (Get-Item -LiteralPath $BackupPath).Length-le 0){throw 'Apply membutuhkan BackupPath nonkosong.'};Write-Host 'Operator wajib menutup seluruh writer dan sudah menguji restore; file nonkosong bukan bukti restore.'}
    $Connection=New-Object MySql.Data.MySqlClient.MySqlConnection -ArgumentList ($b.get_ConnectionString());$Connection.Open()
    $Baseline=Contract (Join-Path $RepoRoot 'tools\inventory-tests\fixtures\schema-t22-before-catalog.sql')
    $Final=Contract (Join-Path $RepoRoot 'database\schema_pos.sql')
    if($Baseline.Tables.Count-ne 16-or $Final.Tables.Count-ne 17){throw 'Kontrak schema baseline/final tidak dikenali.'}
    $Stage='preflight schema'
    $objects=(Rows "SELECT TABLE_NAME,COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@db AND (TABLE_NAME='product_catalog' OR COLUMN_NAME='catalog_product_id')" @{'@db'=$Database}).Rows
    $isFinal=$objects.Count-gt 0
    if($isFinal){Inspect $Final}else{Inspect $Baseline}
    $Stage='preflight mapping';$mapping=ReadMapping;Validate $mapping $isFinal
    if(-not $Apply){Write-Host 'PLAN selesai; tidak ada perubahan.';exit 0}
    $before=Fingerprints
    if(-not $isFinal) {
        $Stage='DDL katalog';$DdlAttempted=$true
        [void](Exec 'CREATE TABLE product_catalog(id INT AUTO_INCREMENT PRIMARY KEY,sku VARCHAR(50) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,nama_barang VARCHAR(150) NOT NULL,satuan VARCHAR(20) NOT NULL DEFAULT ''pcs'',is_active TINYINT(1) NOT NULL DEFAULT 1,UNIQUE KEY uk_catalog_sku(sku)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4')
        $Stage='DDL produk';[void](Exec 'ALTER TABLE products ADD COLUMN catalog_product_id INT NULL AFTER category_id,ADD UNIQUE KEY uk_product_branch_catalog(branch_id,catalog_product_id),ADD CONSTRAINT fk_product_catalog FOREIGN KEY(catalog_product_id) REFERENCES product_catalog(id) ON DELETE RESTRICT')
        $Stage='DDL snapshot';[void](Exec 'ALTER TABLE stock_transfer_details ADD COLUMN catalog_product_id INT NULL AFTER tujuan_product_id,ADD CONSTRAINT fk_std_catalog FOREIGN KEY(catalog_product_id) REFERENCES product_catalog(id) ON DELETE RESTRICT')
    }
    $Stage='DML mapping';$Transaction=$Connection.BeginTransaction([Data.IsolationLevel]::ReadCommitted)
    try {
        Inspect $Final;Compare-CatalogFingerprints $before;Validate $mapping $true
        foreach($id in $mapping.Keys) {
            $m=$mapping[$id];$found=(Rows 'SELECT id FROM product_catalog WHERE sku=@s' @{'@s'=$m.Sku}).Rows
            if($found.Count-eq 0){[void](Exec "INSERT INTO product_catalog(sku,nama_barang,satuan,is_active) VALUES(@s,@n,'pcs',1)" @{'@s'=$m.Sku;'@n'=$m.Nama});$found=(Rows 'SELECT id FROM product_catalog WHERE sku=@s' @{'@s'=$m.Sku}).Rows}
            [void](Exec 'UPDATE products SET catalog_product_id=@k WHERE id=@id AND catalog_product_id IS NULL' @{'@id'=$id;'@k'=$found[0].id})
        }
        [void](Exec "UPDATE stock_transfer_details d JOIN stock_transfers h ON h.id=d.transfer_id JOIN products s ON s.id=d.item_id AND s.branch_id=h.dari_branch_id JOIN products t ON t.id=d.tujuan_product_id AND t.branch_id=h.ke_branch_id SET d.catalog_product_id=s.catalog_product_id WHERE h.status='pending' AND d.tipe_item='product' AND s.tipe='retail' AND t.tipe='retail' AND s.catalog_product_id IS NOT NULL AND s.catalog_product_id=t.catalog_product_id AND d.catalog_product_id IS NULL")
        Validate $mapping $true;Compare-CatalogFingerprints $before;$Transaction.Commit()
    }catch{$Transaction.Rollback();throw}finally{$Transaction.Dispose();$Transaction=$null}
    $Stage='verification';Inspect $Final;Compare-CatalogFingerprints $before;Validate $mapping $true
    Write-Host 'Migration002 selesai; fingerprint seluruh16tabel existing tetap, mapping eksplisit terverifikasi.';exit 0
}catch{[Console]::Error.WriteLine("GAGAL [$Stage]: $($_.Exception.Message)");if($DdlAttempted){[Console]::Error.WriteLine('DDL implicit commit: struktur parsial harus dipulihkan operator; tidak ada retry/DROP otomatis.');try{foreach($r in (Rows "SELECT TABLE_NAME,COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@db AND (TABLE_NAME='product_catalog' OR COLUMN_NAME='catalog_product_id')" @{'@db'=$Database}).Rows){[Console]::Error.WriteLine("Objek:$($r.TABLE_NAME).$($r.COLUMN_NAME)")}}catch{}};exit 1
}finally{if($null-ne $Connection){$Connection.Dispose()}}
