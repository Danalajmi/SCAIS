[CmdletBinding()]
param(
    [string]$AssemblyPath = (
        Join-Path $PSScriptRoot '..\SCAIS\bin\Debug\SCAIS.exe'
    )
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $AssemblyPath)) {
    throw "Build SCAIS or provide the built executable with -AssemblyPath."
}

[void][System.Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $AssemblyPath).Path)

$accounts = @(
    @{ Email = 'admin@example.test'; Label = 'seeded administrator' },
    @{ Email = 'samira.ali@example.test'; Label = 'adviser 1' },
    @{ Email = 'khalid.noor@example.test'; Label = 'adviser 2' }
)

$updates = New-Object 'System.Collections.Generic.List[string]'

foreach ($account in $accounts) {
    $securePassword = Read-Host `
        "Enter a local development password for the $($account.Label)" `
        -AsSecureString
    $secureConfirmation = Read-Host `
        "Confirm the password for the $($account.Label)" `
        -AsSecureString

    if ($securePassword.Length -lt 12) {
        $securePassword.Dispose()
        $secureConfirmation.Dispose()
        throw 'Development passwords must be at least 12 characters.'
    }

    $passwordPointer = [IntPtr]::Zero
    $confirmationPointer = [IntPtr]::Zero
    $password = $null
    $confirmation = $null

    try {
        $passwordPointer =
            [Runtime.InteropServices.Marshal]::SecureStringToBSTR(
                $securePassword)
        $confirmationPointer =
            [Runtime.InteropServices.Marshal]::SecureStringToBSTR(
                $secureConfirmation)
        $password =
            [Runtime.InteropServices.Marshal]::PtrToStringBSTR(
                $passwordPointer)
        $confirmation =
            [Runtime.InteropServices.Marshal]::PtrToStringBSTR(
                $confirmationPointer)

        if ($password -cne $confirmation) {
            throw "Password confirmation did not match for $($account.Label)."
        }

        $hash = [PasswordHasher]::Hash($password)
    }
    finally {
        if ($passwordPointer -ne [IntPtr]::Zero) {
            [Runtime.InteropServices.Marshal]::ZeroFreeBSTR(
                $passwordPointer)
        }
        if ($confirmationPointer -ne [IntPtr]::Zero) {
            [Runtime.InteropServices.Marshal]::ZeroFreeBSTR(
                $confirmationPointer)
        }
        $securePassword.Dispose()
        $secureConfirmation.Dispose()
        $password = $null
        $confirmation = $null
    }

    $updates.Add(
        "    UPDATE [dbo].[User] SET [PasswordHash] = '$hash' " +
        "WHERE [Email] = '$($account.Email)' AND [IsActive] = 1;")
    $updates.Add(
        "    IF @@ROWCOUNT <> 1 THROW 51000, " +
        "'Expected exactly one active account for $($account.Email)', 1;")
    $hash = $null
}

$sql = @(
    '-- Generated locally; contains hashes only, not plaintext passwords.'
    'SET XACT_ABORT ON;'
    'BEGIN TRY'
    '    BEGIN TRANSACTION;'
) + $updates.ToArray() + @(
    '    COMMIT TRANSACTION;'
    'END TRY'
    'BEGIN CATCH'
    '    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;'
    '    THROW;'
    'END CATCH;'
)

$sql -join [Environment]::NewLine
