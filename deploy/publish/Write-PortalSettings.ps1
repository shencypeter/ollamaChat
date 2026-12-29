param(
    [Parameter(Mandatory = $true)][string]$Source,
    [Parameter(Mandatory = $true)][string]$Destination
)

$ErrorActionPreference = 'Stop'
try {
    # Match runtime precedence without placing credentials in MSBuild arguments/logs.
    $connection = [Environment]::GetEnvironmentVariable('ConnectionStrings__Portal')
    if ([string]::IsNullOrWhiteSpace($connection)) {
        $settings = [IO.File]::ReadAllText($Source) | ConvertFrom-Json -ErrorAction Stop
        $connection = $settings.ConnectionStrings.Portal
    }
    if ($connection -isnot [string] -or [string]::IsNullOrWhiteSpace($connection)) {
        throw 'Missing Portal connection.'
    }
    # Deliberately exclude bootstrap tokens and all other developer-local settings.
    $json = @{ ConnectionStrings = @{ Portal = $connection } } | ConvertTo-Json -Depth 3
    $fullDestination = [IO.Path]::GetFullPath($Destination)
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($fullDestination)) | Out-Null
    [IO.File]::WriteAllText($fullDestination, $json, (New-Object Text.UTF8Encoding($false)))
}
catch {
    # JSON/parser exceptions may include the secret text. Never print the exception.
    [Console]::Error.WriteLine('Portal publish settings could not be created. Configure a nonempty ConnectionStrings__Portal environment variable or ConnectionStrings:Portal in the local JSON settings file.')
    exit 1
}
