$ErrorActionPreference = 'Stop'
$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$fixtureRoot = [IO.Path]::GetFullPath((Join-Path $repositoryRoot '.codex-build/publish-pipeline-test'))
if (-not $fixtureRoot.StartsWith(($repositoryRoot + [IO.Path]::DirectorySeparatorChar), [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Test directory must stay inside the repository.'
}
$originalConnection = $env:ConnectionStrings__Portal
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
function Assert-True($condition, [string]$message) { if (-not $condition) { throw $message } }
try {
    New-Item -ItemType Directory -Path $fixtureRoot -Force | Out-Null
    Copy-Item (Join-Path $repositoryRoot 'AiTeachingAssistant.csproj') $fixtureRoot
    $profileFolder = Join-Path $fixtureRoot 'Properties/PublishProfiles'
    New-Item -ItemType Directory -Path $profileFolder -Force | Out-Null
    $profile = Join-Path $profileFolder 'FolderProfile.pubxml'
    Copy-Item (Join-Path $repositoryRoot 'Properties/PublishProfiles/FolderProfile.pubxml') $profile
    # VS evaluates the profile independently for its settings UI: the project
    # directory is then PublishProfiles and TargetFramework is not available.
    $profileJson = @(& $dotnet msbuild $profile -getProperty:PublishUrl,PublishDir -nologo -nr:false)
    Assert-True ($LASTEXITCODE -eq 0) 'Standalone Visual Studio profile evaluation must succeed.'
    $profileProperties = ($profileJson -join "`n" | ConvertFrom-Json).Properties
    $expectedPublishPath = 'bin\Release\net8.0\publish\'
    Assert-True ($profileProperties.PublishUrl -eq $expectedPublishPath) 'Visual Studio must see the project-relative release destination without depending on unavailable project properties.'
    Assert-True ($profileProperties.PublishDir -eq $expectedPublishPath) 'CLI and Visual Studio must use the same release destination.'
    New-Item -ItemType Directory -Path (Join-Path $fixtureRoot 'deploy/publish') -Force | Out-Null
    $script = Join-Path $repositoryRoot 'deploy/publish/Write-PortalSettings.ps1'
    if (Test-Path $script) { Copy-Item $script (Join-Path $fixtureRoot 'deploy/publish') }
    $source = Join-Path $fixtureRoot 'appsettings.Local.json'
    $output = Join-Path $fixtureRoot 'generated/appsettings.Local.json'
    $project = Join-Path $fixtureRoot 'AiTeachingAssistant.csproj'
    $synthetic = 'Host=synthetic.invalid;Database=synthetic;Username=synthetic;Password=synthetic-only'
    [IO.File]::WriteAllText($source, (@{ ConnectionStrings = @{ Portal = $synthetic }; Portal = @{ BootstrapToken = 'synthetic-do-not-publish' }; Ollama = @{ Profile = 'synthetic-do-not-publish' } } | ConvertTo-Json -Depth 5))
    Remove-Item Env:ConnectionStrings__Portal -ErrorAction SilentlyContinue
    function Invoke-Settings([bool]$include, [bool]$expectFailure = $false) {
        $enabled = $include.ToString().ToLowerInvariant()
        $messages = @(& $dotnet msbuild $project -t:IncludePortalPublishSettings "-p:IncludePortalConnectionString=$enabled" "-p:PortalPublishSettingsFile=$output" -v:q -nologo -nr:false 2>&1)
        $code = $LASTEXITCODE
        if ($expectFailure) { Assert-True ($code -ne 0) 'Invalid publish configuration must fail.' }
        else { Assert-True ($code -eq 0) ('Publish configuration target failed: ' + ($messages -join "`n")) }
        Assert-True (-not (($messages -join "`n").Contains($synthetic))) 'Build output must not print connection credentials.'
    }
    Invoke-Settings $false
    Assert-True (-not (Test-Path $output)) 'Default publish must not export local secrets.'
    Invoke-Settings $true
    $settings = Get-Content $output -Raw | ConvertFrom-Json
    Assert-True ($settings.ConnectionStrings.Portal -eq $synthetic) 'Folder publish must populate Portal.'
    Assert-True (@($settings.PSObject.Properties.Name).Count -eq 1) 'Only ConnectionStrings may be exported.'
    Assert-True (@($settings.ConnectionStrings.PSObject.Properties.Name).Count -eq 1) 'Only Portal may be exported.'
    $env:ConnectionStrings__Portal = 'Host=synthetic-env.invalid;Database=synthetic'
    Invoke-Settings $true
    Assert-True (((Get-Content $output -Raw | ConvertFrom-Json).ConnectionStrings.Portal) -eq $env:ConnectionStrings__Portal) 'Environment connection must override the local file.'
    Remove-Item Env:ConnectionStrings__Portal
    Remove-Item $source
    Invoke-Settings $true $true
    [IO.File]::WriteAllText($source, '{"ConnectionStrings":{"Portal":"  "}}')
    Invoke-Settings $true $true
    [IO.File]::WriteAllText($source, '{malformed-json')
    Invoke-Settings $true $true
    'Publish pipeline behavior tests passed: standalone VS profile destination, opt-in, Portal-only export, environment precedence, missing/blank/invalid input.'
}
finally {
    $env:ConnectionStrings__Portal = $originalConnection
    if (Test-Path $fixtureRoot) { Remove-Item -LiteralPath $fixtureRoot -Recurse -Force }
}
$global:LASTEXITCODE = 0
