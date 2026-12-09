param(
    [Parameter(Mandatory)]
    [string]$Installer
)

$ErrorActionPreference = 'Stop'
$installerPath = (Resolve-Path -LiteralPath $Installer).Path
$appRegistration = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{C9ADB8B9-1FD9-4954-ACF2-68CE26AD8FAD}_is1'
$shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) 'CV Analyser/CV Analyser.lnk'
if ((Test-Path -LiteralPath $appRegistration) -or (Test-Path -LiteralPath $shortcut)) {
    throw 'Run the installer smoke test in a Windows account without CV Analyser already installed.'
}

$testRoot = Join-Path ([IO.Path]::GetTempPath()) ('cv-installer-' + [Guid]::NewGuid().ToString('N'))
$appDir = Join-Path $testRoot 'app'
$uninstaller = Join-Path $appDir 'unins000.exe'
New-Item -ItemType Directory -Path $testRoot | Out-Null
$previousDataDir = $env:CV_ANALYSER_DATA_DIR
$process = $null
try {
    $installLog = Join-Path $testRoot 'install.log'
    $setup = Start-Process -FilePath $installerPath -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
        '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/DIR=`"$appDir`"", "/LOG=`"$installLog`""
    )
    if ($setup.ExitCode -ne 0) { throw "Installer failed with exit code $($setup.ExitCode). See $installLog" }

    $registration = Get-ItemProperty -LiteralPath $appRegistration
    if ($registration.DisplayVersion -ne '2.0.1' -or !(Test-Path -LiteralPath $shortcut)) {
        throw 'The installer did not register CV Analyser 2.0.1 and its Start menu shortcut.'
    }
    $link = (New-Object -ComObject WScript.Shell).CreateShortcut($shortcut)
    $installedExe = Join-Path $appDir 'CV_Analyser.exe'
    if ($link.TargetPath -ne $installedExe) { throw 'The shortcut points outside the installation directory.' }

    $env:CV_ANALYSER_DATA_DIR = Join-Path $testRoot 'settings'
    $process = Start-Process -FilePath $link.TargetPath -WindowStyle Hidden -PassThru
    if (!$process.WaitForInputIdle(20000) -or $process.HasExited) {
        throw 'The installed Windows application did not reach its message loop.'
    }
    Write-Host 'Installed CV Analyser 2.0.1, verified the Start menu target and started its GUI.'
}
finally {
    if ($process -and !$process.HasExited) {
        $null = $process.CloseMainWindow()
        if (!$process.WaitForExit(5000)) { Stop-Process -Id $process.Id }
    }
    $env:CV_ANALYSER_DATA_DIR = $previousDataDir
    if (Test-Path -LiteralPath $uninstaller) {
        $remove = Start-Process -FilePath $uninstaller -WindowStyle Hidden -Wait -PassThru -ArgumentList @(
            '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART'
        )
        if ($remove.ExitCode -ne 0) { throw "Uninstaller failed with exit code $($remove.ExitCode)." }
    }
}

if ((Test-Path -LiteralPath $appRegistration) -or (Test-Path -LiteralPath $shortcut) -or
    (Test-Path -LiteralPath (Join-Path $appDir 'CV_Analyser.exe'))) {
    throw 'The installed executable, shortcut or Windows uninstall registration survived removal.'
}
Write-Host 'Verified Windows uninstall registration and removal.'
