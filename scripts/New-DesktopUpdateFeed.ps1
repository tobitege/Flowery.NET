param(
    [Parameter(Mandatory)][ValidateSet('Gallery', 'Photos')][string]$App,
    [Parameter(Mandatory)][ValidateSet('x64', 'arm64')][string]$Architecture,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+\.\d+$')][string]$Version,
    [Parameter(Mandatory)][ValidatePattern('^v\d+\.\d+\.\d+(-(gallery|photos)\.[1-9]\d*)?$')][string]$Tag,
    [Parameter(Mandatory)][string]$InstallerPath,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$KeyDirectory,
    [string]$PublicKeyPath = (Join-Path $PSScriptRoot '../Flowery.NET.DesktopUpdates/UpdatePublicKey.txt')
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$installer = (Resolve-Path -LiteralPath $InstallerPath).Path
$keys = (Resolve-Path -LiteralPath $KeyDirectory).Path
$out = [IO.Path]::GetFullPath($OutputDirectory)
$parsed = [version]$Version
$baseTag = 'v' + $parsed.ToString(3)
$expectedTag = if ($parsed.Revision -eq 0 -and $App -eq 'Gallery') { $baseTag } else {
    '{0}-{1}.{2}' -f $baseTag, $App.ToLowerInvariant(), $parsed.Revision
}
if ($Tag -cne $expectedTag) { throw 'The release tag does not match the app and version.' }
$name = "Flowery.$App-Setup-$Version-$Architecture.exe"
if ([IO.Path]::GetFileName($installer) -cne $name) { throw 'Unexpected installer name.' }
$expected = (Get-Content -LiteralPath $PublicKeyPath -Raw -Encoding utf8).Trim()
$actual = (Get-Content -LiteralPath (Join-Path $keys 'NetSparkle_Ed25519.pub') -Raw -Encoding utf8).Trim()
if ($actual -cne $expected) { throw 'The signing key does not match the updater key.' }

$staging = Join-Path $out "feed-$App-$Architecture"
New-Item -ItemType Directory -Path $staging -Force | Out-Null
$base = "https://github.com/tobitege/Flowery.NET/releases/download/$Tag"
$arguments = @('tool', 'run', 'netsparkle-generate-appcast', '--single-file', $installer,
    '--file-version', $Version, '--os', "windows-$Architecture", '--product-name', "Flowery $App",
    '--base-url', $base, '--appcast-output-directory', $staging, '--key-path', $keys, '--human-readable', 'true')
& dotnet @arguments
if ($LASTEXITCODE -ne 0) { throw 'Update feed generation failed.' }
$feed = Join-Path $staging 'appcast.xml'
$signature = (Get-Content -LiteralPath ($feed + '.signature') -Raw -Encoding utf8).Trim()
$arguments = @('tool', 'run', 'netsparkle-generate-appcast', '--verify', $feed, '--signature', $signature, '--key-path', $keys)
& dotnet @arguments
if ($LASTEXITCODE -ne 0) { throw 'Update feed signature verification failed.' }
[xml]$document = Get-Content -LiteralPath $feed -Raw -Encoding utf8
$enclosure = $document.rss.channel.item.enclosure
if ($enclosure.url -cne "$base/$name" -or [long]$enclosure.length -ne (Get-Item -LiteralPath $installer).Length -or
    $enclosure.os -cne "windows-$Architecture" -or [version]$enclosure.version -ne $parsed) {
    throw 'Generated update feed has unexpected metadata.'
}
$arguments = @('tool', 'run', 'netsparkle-generate-appcast', '--verify', $installer, '--signature', [string]$enclosure.signature, '--key-path', $keys)
& dotnet @arguments
if ($LASTEXITCODE -ne 0) { throw 'Installer signature verification failed.' }
$destination = Join-Path $out "Flowery.$App-$Architecture-appcast.xml"
Copy-Item -LiteralPath $feed -Destination $destination
Copy-Item -LiteralPath ($feed + '.signature') -Destination ($destination + '.signature')
