param([Parameter(Mandatory)][string]$PackageDirectory)
$ErrorActionPreference = 'Stop'

function Invoke-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $LASTEXITCODE" }
}

$feed = (Resolve-Path -LiteralPath $PackageDirectory).Path
$packages = @(Get-ChildItem -LiteralPath $feed -Filter 'Laveyana.Registry.*.nupkg' -File)
if ($packages.Count -ne 1) { throw 'Expected exactly one Registry package.' }
$package = $packages[0]
$version = $package.BaseName.Substring('Laveyana.Registry.'.Length)
[xml]$props = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot '../../Directory.Build.props')
if ($version -ne $props.Project.PropertyGroup.Version) { throw 'Package version differs from project version.' }

$zip = [System.IO.Compression.ZipFile]::OpenRead($package.FullName)
try {
    $names = @($zip.Entries | ForEach-Object FullName)
    foreach ($entry in @('Laveyana.Registry.nuspec', 'README.md', 'lib/net10.0/Laveyana.Registry.dll')) {
        if ($entry -cnotin $names) { throw "Missing package entry: $entry" }
    }
    $reader = [System.IO.StreamReader]::new($zip.GetEntry('Laveyana.Registry.nuspec').Open())
    try { [xml]$nuspec = $reader.ReadToEnd() } finally { $reader.Dispose() }
    $metadata = $nuspec.SelectSingleNode("/*[local-name()='package']/*[local-name()='metadata']")
    foreach ($pair in @{ id = 'Laveyana.Registry'; version = $version; license = 'MIT'; readme = 'README.md' }.GetEnumerator()) {
        $node = $metadata.SelectSingleNode("*[local-name()='$($pair.Key)']")
        if ($null -eq $node -or $node.InnerText -cne $pair.Value) { throw "Invalid package metadata: $($pair.Key)" }
    }
    if ($metadata.SelectNodes(".//*[local-name()='dependency']").Count -ne 0) {
        throw 'Registry must not acquire package dependencies.'
    }
} finally { $zip.Dispose() }

$symbols = Join-Path $feed "Laveyana.Registry.$version.snupkg"
if (-not (Test-Path -LiteralPath $symbols -PathType Leaf)) { throw 'Missing symbol package.' }
$symbolZip = [System.IO.Compression.ZipFile]::OpenRead($symbols)
try {
    if ('lib/net10.0/Laveyana.Registry.pdb' -cnotin @($symbolZip.Entries | ForEach-Object FullName)) {
        throw 'Missing portable PDB in symbol package.'
    }
} finally { $symbolZip.Dispose() }

# No project references, inherited repo build props, NuGet.org, or shared package cache.
$temp = Join-Path ([System.IO.Path]::GetTempPath()) ("registry-consumer-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temp | Out-Null
try {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Consumer.csproj') -Destination $temp
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Program.cs') -Destination $temp
    $project = Join-Path $temp 'Consumer.csproj'
    $cache = Join-Path $temp 'packages'
    $config = Join-Path $temp 'NuGet.Config'
    $escapedFeed = [System.Security.SecurityElement]::Escape($feed)
    Set-Content -LiteralPath $config -Value "<configuration><packageSources><clear/><add key=`"candidate`" value=`"$escapedFeed`"/></packageSources><fallbackPackageFolders><clear/></fallbackPackageFolders></configuration>"
    Invoke-Dotnet restore $project --configfile $config --packages $cache --no-http-cache "-p:RegistryPackageVersion=$version"
    Invoke-Dotnet build $project -c Release --no-restore "-p:RegistryPackageVersion=$version"
    Invoke-Dotnet (Join-Path $temp 'bin/Release/net10.0/Consumer.dll')
    Write-Host "Verified package $($package.Name), SHA256: $((Get-FileHash -LiteralPath $package.FullName -Algorithm SHA256).Hash)"
} finally { Remove-Item -LiteralPath $temp -Recurse -Force }
