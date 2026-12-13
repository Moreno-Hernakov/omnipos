param(
    [ValidateSet('migration', 'migration-catalog', 'catalog', 'master', 'customer', 'stock', 'transfer', 'history', 'ui', 'integration', 'raymond', 'all')]
    [string] $Group = 'all',
    [string] $Case,
    [string] $EngineRoot = 'C:\Users\Reno\AppData\Local\omnipos-db\mariadb-11.4.5-winx64',
    [int] $Port = 33422,
    [string] $MsBuildPath = 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe',
    [switch] $KeepTemp
)

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$appProject = Join-Path $repo 'src\OmniPos\OmniPos.csproj'
$testProject = Join-Path $PSScriptRoot 'InventoryChecks.csproj'
$newSchema = Join-Path $repo 'database\schema_pos.sql'
$migrationScript = Join-Path $repo 'database\migrations\001_t22_transfer.ps1'

if (-not (Test-Path -LiteralPath $MsBuildPath)) { throw "MSBuild tidak ditemukan: $MsBuildPath" }
if (-not (Test-Path -LiteralPath $EngineRoot)) { throw "EngineRoot tidak ditemukan: $EngineRoot" }
if (-not (Test-Path -LiteralPath $newSchema)) { throw "Schema aplikasi tidak ditemukan: $newSchema" }
if (-not (Test-Path -LiteralPath $migrationScript)) { throw "Skrip migrasi tidak ditemukan: $migrationScript" }

$engineFull = (Resolve-Path -LiteralPath $EngineRoot).Path
if (Test-Path (Join-Path $engineFull 'bin\mariadbd.exe')) {
    $engineHome = $engineFull
    $bin = Join-Path $engineFull 'bin'
} elseif ((Split-Path $engineFull -Leaf) -eq 'bin' -and (Test-Path (Join-Path $engineFull 'mariadbd.exe'))) {
    $bin = $engineFull
    $engineHome = Split-Path $engineFull -Parent
} else {
    throw "Folder EngineRoot harus berisi bin\mariadbd.exe atau langsung menunjuk folder bin: $engineFull"
}

$serverExe = Join-Path $bin 'mariadbd.exe'
$installExe = Join-Path $bin 'mariadb-install-db.exe'
$mysqlExe = Join-Path $bin 'mysql.exe'
if (-not (Test-Path $installExe)) { $installExe = Join-Path $bin 'mysql_install_db.exe' }
if (-not (Test-Path $serverExe)) { $serverExe = Join-Path $bin 'mysqld.exe' }
if (-not (Test-Path $mysqlExe)) { $mysqlExe = Join-Path $bin 'mariadb.exe' }
foreach ($path in @($serverExe, $installExe, $mysqlExe)) {
    if (-not (Test-Path $path)) { throw "Executable MariaDB tidak ditemukan: $path" }
}

$listener = New-Object System.Net.Sockets.TcpListener([System.Net.IPAddress]::Loopback, $Port)
try { $listener.Start() } catch { throw "Port $Port sedang dipakai atau tidak dapat dibuka: $($_.Exception.Message)" }
finally { $listener.Stop() }

$runId = [Guid]::NewGuid().ToString('N')
$tempRoot = Join-Path $env:TEMP "omnipos-inventory-$PID-$runId"
$artifactDir = Join-Path $env:TEMP "omnipos-inventory-artifacts-$runId"
$dataDir = Join-Path $tempRoot 'datadir'
$workDir = Join-Path $tempRoot 'work'
$runnerDir = Join-Path $tempRoot 'runner'
$serverOut = Join-Path $tempRoot 'mariadbd.stdout.log'
$serverErr = Join-Path $tempRoot 'mariadbd.stderr.log'
$server = $null
$savedMysqlPwd = $env:MYSQL_PWD

function Get-V1Schema {
    param([string] $OutputPath, [string] $RepoPath)
    $commit = 'c20b4b71ce06fe9cde158ec2b239f502c90be63f'
    $text = & git -C $RepoPath show ($commit + ':database/schema_pos.sql') 2>$null
    if ($LASTEXITCODE -ne 0) {
        $text = & git -C $RepoPath show ($commit + ':UAS_POS/database/schema_pos.sql') 2>$null
    }
    if ($LASTEXITCODE -ne 0 -or $null -eq $text) {
        throw "Tidak dapat membaca schema v1 $commit dari riwayat Git."
    }
    [System.IO.File]::WriteAllText($OutputPath, (($text -join [Environment]::NewLine) + [Environment]::NewLine), (New-Object System.Text.UTF8Encoding($false)))
}

function Invoke-Mysql {
    param([string] $Sql)
    $previousPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        $output = & $mysqlExe --no-defaults --protocol=tcp --host=127.0.0.1 --port=$Port --user=root --batch --skip-column-names --default-character-set=utf8mb4 -e $Sql 2>&1
        $code = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $previousPreference }
    if ($code -ne 0) { throw "Perintah MariaDB gagal (exit $code): $output" }
    return $output
}

try {
    New-Item -ItemType Directory -Path $tempRoot, $dataDir, $workDir, $runnerDir, $artifactDir -Force | Out-Null
    $env:MYSQL_PWD = ''
    $schemaV1 = Join-Path $workDir 'schema-v1.sql'
    Get-V1Schema -OutputPath $schemaV1 -RepoPath $repo

    Write-Host 'Building OmniPos project and integration runner...'
    & $MsBuildPath $appProject /restore /t:Build /p:Configuration=Debug /p:Platform=AnyCPU /m /verbosity:minimal
    if ($LASTEXITCODE -ne 0) { throw "Build OmniPos gagal dengan exit code $LASTEXITCODE" }
    & $MsBuildPath $testProject /restore /t:Build /p:Configuration=Debug /p:Platform=AnyCPU /m /verbosity:minimal
    if ($LASTEXITCODE -ne 0) { throw "Build InventoryChecks gagal dengan exit code $LASTEXITCODE" }

    $appOut = Join-Path $repo 'src\OmniPos\bin\Debug'
    $testOut = Join-Path $PSScriptRoot 'bin\Debug'
    if (-not (Test-Path (Join-Path $appOut 'OmniPos.exe.config'))) { throw 'OmniPos.exe.config output tidak ditemukan.' }
    if (-not (Test-Path (Join-Path $testOut 'InventoryChecks.exe'))) { throw 'InventoryChecks.exe tidak ditemukan.' }
    Copy-Item (Join-Path $appOut '*') $runnerDir -Recurse -Force
    Copy-Item (Join-Path $testOut '*') $runnerDir -Recurse -Force

    $configPath = Join-Path $runnerDir 'InventoryChecks.exe.config'
    $appConfigPath = Join-Path $appOut 'OmniPos.exe.config'
    [xml] $runnerConfig = Get-Content -LiteralPath $configPath
    $existingConnections = $runnerConfig.configuration.connectionStrings
    if ($null -ne $existingConnections) { [void] $runnerConfig.configuration.RemoveChild($existingConnections) }
    $connections = $runnerConfig.CreateElement('connectionStrings')
    $entry = $runnerConfig.CreateElement('add')
    $entry.SetAttribute('name', 'OmniPosDb')
    $entry.SetAttribute('connectionString', "Server=127.0.0.1;Port=$Port;Database=db_uas_pos;Uid=inventory_checks;Pwd=inventory_checks;CharSet=utf8mb4;SslMode=Disabled;AllowPublicKeyRetrieval=True;Pooling=False;Connection Timeout=3;")
    $entry.SetAttribute('providerName', 'MySql.Data.MySqlClient')
    [void] $connections.AppendChild($entry)
    [void] $runnerConfig.configuration.AppendChild($connections)
    $runnerConfig.Save($configPath)

    Write-Host "Initializing isolated MariaDB datadir on port $Port..."
    & $installExe ("--datadir=" + $dataDir) ("--port=" + $Port) '--password='
    if ($LASTEXITCODE -ne 0) { throw "mariadb-install-db failed with exit code $LASTEXITCODE" }

    $serverArgs = '--no-defaults --console --datadir="' + $dataDir + '" --port=' + $Port + ' --bind-address=127.0.0.1'
    $server = Start-Process -FilePath $serverExe -ArgumentList $serverArgs -PassThru -WindowStyle Hidden -RedirectStandardOutput $serverOut -RedirectStandardError $serverErr
    $ready = $false
    $lastProbeError = ''
    $deadline = [DateTime]::UtcNow.AddSeconds(10)
    while ([DateTime]::UtcNow -lt $deadline) {
        if ($server.HasExited) { throw "MariaDB berhenti sebelum siap. Lihat $serverErr" }
        try {
            $probe = Invoke-Mysql 'SELECT 1'
            if (@($probe | Where-Object { $_.ToString().Trim() -eq '1' }).Count -eq 1) { $ready = $true; break }
        } catch { $lastProbeError = $_.Exception.Message }
        Start-Sleep -Milliseconds 200
    }
    if (-not $ready) { throw "MariaDB probe gagal dalam 10 detik. Error terakhir: $lastProbeError. Log: $serverErr" }

    $grantSql = "DROP USER IF EXISTS 'inventory_checks'@'%'; " +
        "CREATE USER 'inventory_checks'@'%' IDENTIFIED BY 'inventory_checks'; " +
        "GRANT CREATE, DROP, CREATE USER ON *.* TO 'inventory_checks'@'%'; " +
        "GRANT ALL PRIVILEGES ON db_uas_pos.* TO 'inventory_checks'@'%' WITH GRANT OPTION; FLUSH PRIVILEGES;"
    [void] (Invoke-Mysql $grantSql)

    $runnerExe = Join-Path $runnerDir 'InventoryChecks.exe'
    $arguments = @(
        '--group', $Group,
        '--root', $repo,
        '--schema-v1', $schemaV1,
        '--schema-new', $newSchema,
        '--migration', $migrationScript,
        '--config', $configPath,
        '--engine-root', $engineFull,
        '--port', [string]$Port,
        '--work', $workDir,
        '--artifacts', $artifactDir
    )
    if (-not [string]::IsNullOrWhiteSpace($Case)) { $arguments += @('--case', $Case) }

    Write-Host "Running group '$Group' on isolated database db_uas_pos."
    & $runnerExe @arguments
    $result = $LASTEXITCODE
    Write-Host "UI artifacts: $artifactDir"
    if ($result -ne 0) { throw "Integration checks failed with exit code $result" }
}
catch {
    $_ | Out-String | Set-Content -LiteralPath (Join-Path $artifactDir 'runner-error.txt')
    throw
}
finally {
    $env:MYSQL_PWD = $savedMysqlPwd
    if ($null -ne $server) {
        try {
            if (-not $server.HasExited) { Stop-Process -Id $server.Id -Force -ErrorAction Stop }
        } catch { }
    }
    foreach ($logPath in @($serverOut, $serverErr)) {
        if (Test-Path -LiteralPath $logPath) {
            Copy-Item -LiteralPath $logPath -Destination $artifactDir -Force -ErrorAction SilentlyContinue
        }
    }
    if (-not $KeepTemp -and (Test-Path -LiteralPath $tempRoot)) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
    } elseif ($KeepTemp) {
        Write-Host "Temporary MariaDB/config retained at $tempRoot"
    }
    if (Test-Path -LiteralPath $artifactDir) {
        Write-Host "UI artifacts retained at $artifactDir"
    }
}