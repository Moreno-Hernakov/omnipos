<#
.SYNOPSIS
    Menyiapkan database OmniPOS: import schema + seed.

.DESCRIPTION
    Dijalankan sekali setelah git clone, sebelum aplikasi pertama kali dibuka.
    Server MySQL/MariaDB harus sudah menyala (XAMPP/Laragon Start).

    Skrip mencari mysql.exe secara otomatis pada urutan:
      1. parameter -Server
      2. klien dari instalasi server yang sedang menyala (mysqld/mariadbd),
         jadi Laragon tidak tertukar dengan XAMPP yang masih terpasang
      3. XAMPP   : C:\xampp\mysql\bin\mysql.exe
      4. Laragon : C:\laragon\bin\mysql\*\bin\mysql.exe
      5. Portable: %LOCALAPPDATA%\omnipos-db\mariadb-*\bin\mysql.exe

    Aplikasi terhubung sebagai user root (lihat src/OmniPos/App.config),
    jadi tidak ada user MySQL tambahan yang perlu dibuat.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File database\setup.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File database\setup.ps1 -Password root

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File database\setup.ps1 -Server "C:\xampp\mysql\bin\mysql.exe" -Port 3307
#>
param(
    [string]$Server = "",
    [string]$DbUser = "root",
    [string]$Password = "",
    [string]$DbHost = "127.0.0.1",
    [int]$Port = 3306
)

$ErrorActionPreference = 'Stop'

function Find-MysqlServer {
    # Klien diambil dari folder yang sama dengan server yang menyala, supaya
    # Laragon tidak tertukar dengan XAMPP yang mungkin masih terpasang.
    $proses = Get-Process -Name mysqld, mariadbd -ErrorAction SilentlyContinue |
        Select-Object -First 1

    if ($null -eq $proses) { return "" }

    try {
        $jalurServer = $proses.Path
    }
    catch {
        # Proses milik user lain (mis. service) tidak bisa dibaca tanpa admin.
        return ""
    }

    if (-not $jalurServer) { return "" }

    $klien = Join-Path (Split-Path -Parent $jalurServer) "mysql.exe"
    if (Test-Path $klien) { return (Resolve-Path $klien).Path }

    return ""
}

function Find-MysqlClient {
    $kandidat = New-Object System.Collections.Generic.List[string]

    if ($Server) { $kandidat.Add($Server) }

    $klienServer = Find-MysqlServer
    if ($klienServer) { $kandidat.Add($klienServer) }

    $kandidat.Add("C:\xampp\mysql\bin\mysql.exe")

    $pola = @(
        "C:\laragon\bin\mysql\*\bin\mysql.exe",
        (Join-Path $env:LOCALAPPDATA "omnipos-db\mariadb-*\bin\mysql.exe")
    )

    foreach ($p in $pola) {
        Get-ChildItem $p -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending |
            ForEach-Object { $kandidat.Add($_.FullName) }
    }

    foreach ($jalur in $kandidat) {
        if (Test-Path $jalur) { return (Resolve-Path $jalur).Path }
    }

    throw "mysql.exe tidak ditemukan. Jalankan dengan -Server ""<path ke mysql.exe>""."
}

function Invoke-Mysql {
    param(
        [string]$Client,
        [string]$Argumen
    )

    # cmd /c dipakai karena PowerShell tidak mendukung operator redirection '<'.
    $baris = "`"$Client`" -h $DbHost -P $Port -u $DbUser $Argumen"
    $hasil = cmd /c $baris 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Perintah mysql gagal (exit $LASTEXITCODE):`n$($hasil -join "`n")"
    }
    return $hasil
}

$folderSkrip = Split-Path -Parent $MyInvocation.MyCommand.Path
$skema = Join-Path $folderSkrip "schema_pos.sql"
$seed = Join-Path $folderSkrip "seed_demo.sql"

if (-not (Test-Path $skema)) { throw "schema_pos.sql tidak ditemukan di $folderSkrip" }
if (-not (Test-Path $seed)) { throw "seed_demo.sql tidak ditemukan di $folderSkrip" }

$client = Find-MysqlClient
Write-Host "Klien MySQL : $client"

# Password dikirim lewat MYSQL_PWD supaya tidak tampil di daftar proses.
$passwordLama = $env:MYSQL_PWD
if ($Password) { $env:MYSQL_PWD = $Password } else { $env:MYSQL_PWD = $null }

try {
    Invoke-Mysql -Client $client -Argumen "-e ""SELECT 1""" | Out-Null
}
catch {
    throw "Tidak bisa login sebagai '$DbUser' ke $DbHost`:$Port. Pastikan server menyala, lalu ulangi dengan -Password <password root> dan -Port <port> yang benar.`n$($_.Exception.Message)"
}

Write-Host "Import schema_pos.sql ..."
Invoke-Mysql -Client $client -Argumen "--default-character-set=utf8mb4 < `"$skema`"" | Out-Null

Write-Host "Import seed_demo.sql ..."
Invoke-Mysql -Client $client -Argumen "--default-character-set=utf8mb4 < `"$seed`"" | Out-Null

# Verifikasi: pastikan database benar-benar terisi dan bisa dibaca.
$cek = cmd /c "`"$client`" -h $DbHost -P $Port -u $DbUser --skip-column-names --batch -e ""SELECT COUNT(*) FROM db_uas_pos.users"""
$kodeCek = $LASTEXITCODE
$env:MYSQL_PWD = $passwordLama

if ($kodeCek -ne 0) {
    throw "Import selesai, tetapi query verifikasi gagal.`n$($cek -join "`n")"
}

Write-Host ""
Write-Host "Database siap. Jumlah user: $($cek -join ' ')"
Write-Host "Login aplikasi: admin / admin123"
Write-Host "Akun lain ada di database\README.md bagian Akun demo."
