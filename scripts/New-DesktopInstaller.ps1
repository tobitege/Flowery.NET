param(
    [Parameter(Mandatory)][ValidateSet('Gallery', 'Photos')][string]$App,
    [Parameter(Mandatory)][ValidateSet('x64', 'arm64')][string]$Architecture,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version,
    [Parameter(Mandatory)][string]$AppDirectory,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$NsisPath
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$appRoot = (Resolve-Path -LiteralPath $AppDirectory).Path
$compiler = (Resolve-Path -LiteralPath $NsisPath).Path
$script = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../installer/FloweryDesktop.nsi')).Path
$output = [IO.Path]::GetFullPath($OutputDirectory)
$appExe = "Flowery.NET.$App.Desktop.exe"
if (!(Test-Path -LiteralPath (Join-Path $appRoot $appExe) -PathType Leaf)) { throw "Missing $appExe." }

New-Item -ItemType Directory -Path $output -Force | Out-Null
$build = Join-Path $output "build-$App-$Architecture"
New-Item -ItemType Directory -Path $build -Force | Out-Null

function Escape-Nsis([string]$Value) {
    $Value.Replace('$', '$$').Replace('"', '$\"')
}

$commands = [Collections.Generic.List[string]]::new()
$manifest = [Collections.Generic.List[string]]::new()
$files = Get-ChildItem -LiteralPath $appRoot -Recurse -File | Sort-Object FullName
foreach ($file in $files) {
    $relative = [IO.Path]::GetRelativePath($appRoot, $file.FullName)
    if ($relative -match '[*?:"<>|]' -or $relative.Contains('..') -or $relative -in @('Uninstall.exe', 'files.lst')) {
        throw 'Unsafe payload filename.'
    }
    $parent = Split-Path -Parent $relative
    $commands.Add('SetOutPath "$Stage\' + (Escape-Nsis $parent) + '"')
    $commands.Add('File "' + (Escape-Nsis $file.FullName) + '"')
    $commands.Add('IfErrors install_failed')
    $manifest.Add($relative)
}
[IO.File]::WriteAllLines((Join-Path $build 'payload.nsh'), $commands, [Text.UTF8Encoding]::new($true))
[IO.File]::WriteAllLines((Join-Path $build 'payload.lst'), $manifest, [Text.Encoding]::Unicode)
$installer = Join-Path $output "Flowery.$App-Setup-$Version-$Architecture.exe"
$arguments = @('/V3', '/WX', '/INPUTCHARSET', 'UTF8', "/DAPP=$App", "/DAPP_EXE=$appExe",
    "/DPRODUCT_VERSION=$Version", "/DBUILD_DIR=$build", "/DOUTPUT_FILE=$installer", $script)
& $compiler @arguments
if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $installer -PathType Leaf)) { throw 'NSIS compilation failed.' }
