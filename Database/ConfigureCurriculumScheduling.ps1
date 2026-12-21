# Apply curriculum schema changes to the same LocalDB database as the built application.
# An independently verified SQL Server backup is required before any schema change.
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$build = Get-Item -LiteralPath (Join-Path $repo "SCAIS\bin\$Configuration")
$configPath = Join-Path $build.FullName 'SCAIS.exe.config'
$migrationPath = Join-Path $PSScriptRoot 'SCAIS_AdminCurriculumMigration.sql'
if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) {
    throw "Build SCAIS in $Configuration first. Runtime configuration was not found."
}
if (-not (Test-Path -LiteralPath $migrationPath -PathType Leaf)) {
    throw 'The curriculum migration script is missing.'
}
if (Get-Process -Name 'SCAIS' -ErrorAction SilentlyContinue) {
    throw 'Close SCAIS and stop debugging before applying the migration.'
}

[xml]$config = Get-Content -LiteralPath $configPath -Raw
$setting = $config.SelectSingleNode("/configuration/connectionStrings/add[@name='SCAIS.Properties.Settings.SCAISConnectionString']")
if ($null -eq $setting -or [string]::IsNullOrWhiteSpace($setting.connectionString)) {
    throw 'The administrator connection string was not found in the built application configuration.'
}

$builder = [System.Data.SqlClient.SqlConnectionStringBuilder]::new([string]$setting.connectionString)
if ($builder.DataSource -notmatch '^\(LocalDB\)\\' -or -not $builder.IntegratedSecurity) {
    throw 'This setup only supports a Windows-authenticated local LocalDB instance. No changes were made.'
}

# A desktop application's DataDirectory normally resolves to the executable directory.
# Resolve it explicitly instead of allowing PowerShell to choose its own directory.
if ($builder.AttachDBFilename) {
    $file = $builder.AttachDBFilename.Replace('|DataDirectory|', $build.FullName)
    if (-not [IO.Path]::IsPathRooted($file)) {
        $file = Join-Path $build.FullName $file
    }
    $builder.AttachDBFilename = [IO.Path]::GetFullPath($file)
    if (-not (Test-Path -LiteralPath $builder.AttachDBFilename -PathType Leaf)) {
        throw 'The database file specified by the built application does not exist.'
    }
}

$connection = [System.Data.SqlClient.SqlConnection]::new($builder.ConnectionString)
function New-Command([string]$Sql) {
    $command = $connection.CreateCommand()
    $command.CommandText = $Sql
    $command.CommandTimeout = 180
    return $command
}

try {
    $connection.Open()
    $check = New-Command @'
SELECT CASE WHEN DB_ID() > 4
 AND OBJECT_ID(N'dbo.Curriculum', N'U') IS NOT NULL
 AND OBJECT_ID(N'dbo.CurriculumCourse', N'U') IS NOT NULL
 AND OBJECT_ID(N'dbo.Specialization', N'U') IS NOT NULL
 AND OBJECT_ID(N'dbo.Course', N'U') IS NOT NULL
 THEN 1 ELSE 0 END
'@
    try {
        if ([int]$check.ExecuteScalar() -ne 1) {
            throw 'The connected database does not contain the expected SCAIS tables.'
        }
    } finally { $check.Dispose() }

    $identity = New-Command "SELECT physical_name FROM sys.database_files WHERE type = 0"
    try { $databaseFile = [string]$identity.ExecuteScalar() } finally { $identity.Dispose() }
    if ([string]::IsNullOrWhiteSpace($databaseFile)) {
        throw 'SQL Server could not identify the database file.'
    }
    if ($builder.AttachDBFilename -and -not [string]::Equals(
        [IO.Path]::GetFullPath($databaseFile), $builder.AttachDBFilename, [StringComparison]::OrdinalIgnoreCase)) {
        throw 'SQL Server is attached to a different file than the application configuration specifies. No changes were made.'
    }

    Write-Host "Instance: $($builder.DataSource)"
    Write-Host "Database: $($connection.Database)"
    Write-Host "Database file: $databaseFile"
    Write-Host 'The migration adds only curriculum scheduling fields and constraints.'
    Write-Host 'A verified database backup will be created in Documents before the change.'
    if ((Read-Host 'Type MIGRATE to back up and update this exact database') -cne 'MIGRATE') {
        Write-Host 'Cancelled. No schema changes were made.'
        return
    }

    $backupDirectory = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'SCAIS-Database-Backups'
    New-Item -Path $backupDirectory -ItemType Directory -Force | Out-Null
    $backupName = 'SCAIS-before-curriculum-' + (Get-Date -Format 'yyyyMMdd-HHmmss') +
        '-' + ([Guid]::NewGuid().ToString('N').Substring(0,8)) + '.bak'
    $backupPath = Join-Path $backupDirectory $backupName
    $database = $connection.Database.Replace(']', ']]')
    $backup = New-Command "BACKUP DATABASE [$database] TO DISK = @path WITH COPY_ONLY, CHECKSUM"
    try {
        $backup.Parameters.Add('@path', [System.Data.SqlDbType]::NVarChar, 4000).Value = $backupPath
        [void]$backup.ExecuteNonQuery()
    } finally { $backup.Dispose() }

    $verifyBackup = New-Command 'RESTORE VERIFYONLY FROM DISK = @path WITH CHECKSUM'
    try {
        $verifyBackup.Parameters.Add('@path', [System.Data.SqlDbType]::NVarChar, 4000).Value = $backupPath
        [void]$verifyBackup.ExecuteNonQuery()
    } finally { $verifyBackup.Dispose() }
    Write-Host "Verified backup: $backupPath"

    $migration = New-Command (Get-Content -LiteralPath $migrationPath -Raw)
    try { [void]$migration.ExecuteNonQuery() } finally { $migration.Dispose() }

    $verifySchema = New-Command @'
SELECT CASE WHEN COL_LENGTH('dbo.CurriculumCourse','RecommendedTerm') IS NOT NULL
 AND COL_LENGTH('dbo.CurriculumCourse','RequirementCategory') IS NOT NULL
 AND COL_LENGTH('dbo.CurriculumCourse','PrecedingCourseID') IS NOT NULL
 AND COL_LENGTH('dbo.Curriculum','PlannedYearCount') IS NOT NULL THEN 1 ELSE 0 END
'@
    try {
        if ([int]$verifySchema.ExecuteScalar() -ne 1) {
            throw "The expected schema could not be verified. Keep the backup at $backupPath."
        }
    } finally { $verifySchema.Dispose() }
    Write-Host 'Curriculum scheduling is ready. Start the application again.'
} finally {
    $connection.Dispose()
}
