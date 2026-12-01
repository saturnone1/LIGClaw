[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$sourcePath = Join-Path (Split-Path -Parent $PSScriptRoot) 'src'
$domain = Join-Path $sourcePath 'LIGClaw.Domain/LIGClaw.Domain.csproj'
$contracts = Join-Path $sourcePath 'LIGClaw.Contracts/LIGClaw.Contracts.csproj'
$application = Join-Path $sourcePath 'LIGClaw.Application/LIGClaw.Application.csproj'

foreach ($project in @($domain, $contracts, $application)) {
    $projectName = [IO.Path]::GetFileNameWithoutExtension($project)
    $allowedPaths = @()
    if ($project -eq $application) {
        $allowedPaths = @([IO.Path]::GetFullPath($domain), [IO.Path]::GetFullPath($contracts))
    }

    $msbuildArgs = @(
        $project, '-nologo', '-getItem:ProjectReference,PackageReference,FrameworkReference',
        '-getProperty:UseWPF,UseWindowsForms,TargetFramework,TargetFrameworks'
    )
    $result = & dotnet msbuild @msbuildArgs
    if ($LASTEXITCODE -ne 0) { throw "Could not evaluate $projectName." }
    $graph = ($result -join [Environment]::NewLine) | ConvertFrom-Json

    foreach ($reference in $graph.Items.ProjectReference) {
        if ($reference.FullPath -notin $allowedPaths) {
            throw "$projectName cannot reference $($reference.Identity). Place Windows and adapter code in LIGClaw.Desktop."
        }
    }

    if ($graph.Properties.UseWPF -eq 'true' -or $graph.Properties.UseWindowsForms -eq 'true' -or
        "$($graph.Properties.TargetFramework);$($graph.Properties.TargetFrameworks)" -match '-windows' -or
        $graph.Items.FrameworkReference.Identity -match '^Microsoft\.WindowsDesktop(?:\.|$)') {
        throw "$projectName must remain platform-independent. Put Windows UI code in LIGClaw.Desktop."
    }

    foreach ($package in $graph.Items.PackageReference) {
        if ($package.Identity -match '^(?:Microsoft\.Data\.Sqlite|System\.Data\.SQLite|SQLitePCLRaw|Cline|ModelContextProtocol)(?:\.|$)') {
            throw "$projectName cannot reference $($package.Identity). Use a core interface and implement it in an adapter."
        }
    }
}
Write-Host 'Core architecture boundaries passed.'
