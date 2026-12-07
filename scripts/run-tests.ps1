#Requires -Version 5.1
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$csprojPath = Join-Path $repoRoot 'CV_Analyser.csproj'
$releaseDir = Join-Path $repoRoot 'bin\Release'
$releaseExe = Join-Path $releaseDir 'CV_Analyser.exe'
$testsDir = Join-Path $repoRoot 'tests'
$testOutDir = Join-Path $repoRoot 'obj\Tests'
$testExePath = Join-Path $testOutDir 'CV_Analyser_Tests.exe'

function Resolve-MSBuildPath {
    $cmd = Get-Command 'msbuild.exe' -ErrorAction SilentlyContinue
    if ($cmd -and (Test-Path $cmd.Source)) {
        return $cmd.Source
    }

    $candidates = @(
        'C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe',
        'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe'
    )

    foreach ($candidate in $candidates) {
        if (Test-Path $candidate) {
            return $candidate
        }
    }

    throw 'MSBuild.exe could not be located.'
}

function Resolve-CscPath {
    param([string]$MsbuildPath)

    $msbuildDir = Split-Path -Parent $MsbuildPath
    $roslynCsc = Join-Path $msbuildDir 'Roslyn\csc.exe'
    if (Test-Path $roslynCsc) {
        return $roslynCsc
    }

    $cmd = Get-Command 'csc.exe' -ErrorAction SilentlyContinue
    if ($cmd -and (Test-Path $cmd.Source)) {
        return $cmd.Source
    }

    $fxCsc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (Test-Path $fxCsc) {
        return $fxCsc
    }

    throw 'csc.exe could not be located.'
}

if (-not (Test-Path $csprojPath)) {
    throw "Project file not found: $csprojPath"
}

$msbuildExe = Resolve-MSBuildPath
Write-Host "Building CV_Analyser.csproj (Release) using: $msbuildExe"
& $msbuildExe $csprojPath /p:Configuration=Release /p:Platform=AnyCPU /nologo /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "MSBuild failed with exit code $LASTEXITCODE."
}

if (-not (Test-Path $releaseExe)) {
    throw "Release executable was not produced: $releaseExe"
}

$cscExe = Resolve-CscPath -MsbuildPath $msbuildExe
Write-Host "Compiling tests using: $cscExe"

if (-not (Test-Path $testOutDir)) {
    New-Item -ItemType Directory -Force -Path $testOutDir | Out-Null
}

$testSources = Get-ChildItem -Path $testsDir -Filter '*.cs' | Sort-Object Name | ForEach-Object { $_.FullName }
if (-not $testSources -or $testSources.Count -eq 0) {
    throw "No test source files found in: $testsDir"
}

$itextDll = Join-Path $releaseDir 'itextsharp.dll'
if (-not (Test-Path $itextDll)) {
    $itextDll = Join-Path $repoRoot 'packages\iTextSharp.5.5.13.7\lib\net461\itextsharp.dll'
}

$newtonsoftDll = Join-Path $releaseDir 'Newtonsoft.Json.dll'
if (-not (Test-Path $newtonsoftDll)) {
    $newtonsoftDll = Join-Path $repoRoot 'packages\Newtonsoft.Json.13.0.4\lib\net45\Newtonsoft.Json.dll'
}

$bouncyDll = Join-Path $releaseDir 'BouncyCastle.Cryptography.dll'
if (-not (Test-Path $bouncyDll)) {
    $bouncyDll = Join-Path $repoRoot 'packages\BouncyCastle.Cryptography.2.7.0\lib\net461\BouncyCastle.Cryptography.dll'
}

$cscArgs = @(
    '/nologo',
    '/target:exe',
    "/out:$testExePath",
    '/main:CV_Analyser.Tests.TestRunner',
    "/reference:$releaseExe",
    "/reference:$itextDll",
    "/reference:$newtonsoftDll",
    "/reference:$bouncyDll",
    '/reference:System.dll',
    '/reference:System.Core.dll',
    '/reference:System.Data.dll',
    '/reference:System.Net.Http.dll',
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Xml.dll',
    '/reference:System.Configuration.dll'
) + $testSources

& $cscExe @cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "csc.exe failed with exit code $LASTEXITCODE."
}

Write-Host "Staging runtime assemblies to: $testOutDir"
Get-ChildItem -Path $releaseDir -Filter '*.dll' | ForEach-Object {
    Copy-Item -Path $_.FullName -Destination (Join-Path $testOutDir $_.Name) -Force
}
foreach ($depDll in @($itextDll, $newtonsoftDll, $bouncyDll)) {
    if (Test-Path $depDll) {
        Copy-Item -Path $depDll -Destination (Join-Path $testOutDir (Split-Path -Leaf $depDll)) -Force
    }
}
Copy-Item -Path $releaseExe -Destination (Join-Path $testOutDir 'CV_Analyser.exe') -Force

$releaseConfig = Join-Path $releaseDir 'CV_Analyser.exe.config'
if (Test-Path $releaseConfig) {
    Copy-Item -Path $releaseConfig -Destination (Join-Path $testOutDir 'CV_Analyser_Tests.exe.config') -Force
}

Write-Host "Running test suite: $testExePath $releaseExe"
& $testExePath $releaseExe
$testExitCode = $LASTEXITCODE
if ($testExitCode -ne 0) {
    throw "Test suite failed with exit code $testExitCode."
}

Write-Host 'All test suites completed successfully.'
