param(
    [Parameter(Mandatory)][string]$Directory,
    [switch]$PackageOnly
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = [IO.Path]::GetFullPath($Directory)
if (Test-Path -LiteralPath $root) { throw 'Use a new installer fixture directory.' }
New-Item -ItemType Directory -Path $root | Out-Null
$nsis = & (Join-Path $PSScriptRoot 'Get-Nsis.ps1') -Directory (Join-Path $root 'tools')
$keys = Join-Path $root 'keys'
& dotnet tool restore
if ($LASTEXITCODE) { throw 'Signing tool restore failed.' }
& dotnet tool run netsparkle-generate-appcast --generate-keys --key-path $keys
if ($LASTEXITCODE) { throw 'Test key generation failed.' }
$public = Join-Path $keys 'NetSparkle_Ed25519.pub'

foreach ($app in @('Gallery', 'Photos')) {
    $payload = Join-Path $root "payload-$app"
    $final = Join-Path $root "final-$app"
    New-Item -ItemType Directory -Path (Join-Path $payload 'Assets') -Force | Out-Null
    $executable = Join-Path $payload "Flowery.NET.$app.Desktop.exe"
    $asset = Join-Path $payload 'Assets/fixture.txt'
    [IO.File]::WriteAllText($executable, "fixture $app 1")
    [IO.File]::WriteAllText($asset, 'external asset')
    $destination = Join-Path $root "installed-$app"
    $argsList = @('/S', "/D=$destination")
    foreach ($revision in @(1, 2)) {
        $version = "4.2.1.$revision"
        $arch = if ($app -eq 'Gallery') { 'x64' } else { 'arm64' }
        [IO.File]::WriteAllText($executable, "fixture $app $revision")
        & (Join-Path $PSScriptRoot 'New-DesktopInstaller.ps1') -App $app -Architecture $arch -Version $version -AppDirectory $payload -OutputDirectory $final -NsisPath $nsis
        $installer = Join-Path $final "Flowery.$app-Setup-$version-$arch.exe"
        $tag = 'v4.2.1-{0}.{1}' -f $app.ToLowerInvariant(), $revision
        & (Join-Path $PSScriptRoot 'New-DesktopUpdateFeed.ps1') -App $app -Architecture $arch -Tag $tag -Version $version -InstallerPath $installer -OutputDirectory $final -KeyDirectory $keys -PublicKeyPath $public
        if ($PackageOnly) { continue }
        $process = Start-Process -FilePath $installer -ArgumentList $argsList -PassThru -Wait -WindowStyle Hidden
        if ($process.ExitCode -ne 0) { throw "Installer failed for $app $version." }
        $installed = Join-Path $destination "Flowery.NET.$app.Desktop.exe"
        if ((Get-Content -LiteralPath $installed -Raw -Encoding utf8) -cne "fixture $app $revision") { throw 'Wrong installed payload.' }
        if (!(Test-Path -LiteralPath (Join-Path $destination 'Assets/fixture.txt'))) { throw 'Missing external asset.' }
        if ($revision -eq 1) { [IO.File]::WriteAllText((Join-Path $destination 'keep.txt'), 'user file') }
    }
    if ($PackageOnly) { continue }
    $uninstaller = Join-Path $destination 'Uninstall.exe'
    $uninstallArgs = @('/S')
    $process = Start-Process -FilePath $uninstaller -ArgumentList $uninstallArgs -PassThru -Wait -WindowStyle Hidden
    if ($process.ExitCode -ne 0) { throw "Uninstall failed for $app." }
    if (Test-Path -LiteralPath $installed) { throw 'Uninstall left the installed executable.' }
    if (!(Test-Path -LiteralPath (Join-Path $destination 'keep.txt'))) { throw 'Uninstall removed the user file.' }
}
