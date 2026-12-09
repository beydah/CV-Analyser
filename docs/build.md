# Build and test on Windows

## Prerequisites

- The [.NET 10 SDK for Windows](https://dotnet.microsoft.com/download/dotnet/10.0).
- An interactive Windows desktop for WinForms integration checks.

Run these commands from PowerShell at the repository root.

```powershell
dotnet build CV_Analyser.sln --configuration Release
powershell -NoProfile -File scripts/run-tests.ps1
```

Start `bin/Release/net10.0-windows/CV_Analyser.exe` from its output folder. The build requires the .NET 10 Desktop Runtime on the machine running it. Keep the runtime configuration and dependency files alongside the executable.

## Package the Windows installer

The public setup targets Windows x64 and includes the desktop runtime. The [Windows installer workflow](../.github/workflows/windows-installer.yml) publishes the app, compiles the per-user setup, and tests installation, startup, and removal.

To build it locally with Inno Setup 6.7.4:

```powershell
dotnet publish CV_Analyser.csproj -c Release -r win-x64 --self-contained true -o "$env:TEMP/cv-publish"
ISCC.exe "/DPublishDir=$env:TEMP/cv-publish" "/DOutputDir=$env:TEMP/cv-installer" installer/cv-analyser.iss
./scripts/test-installer.ps1 -Installer "$env:TEMP/cv-installer/CV-Analyser-2.0.1-win-x64-setup.exe"
```

Run the installer test in a Windows account without an existing CV Analyser installation. The installer installs for the current user. Existing CVs and local settings stay in their original locations.

## Repository layout

| Path | Purpose |
| --- | --- |
| `frontend/` | Windows Forms screens, dialogs, and shared interface controls |
| `backend/resume/` | PDF text extraction and criteria matching |
| `backend/ai/` | Optional AI analysis, comparisons, and scorecard export |
| `backend/core/` | Preferences and shared application utilities |
| `tests/` | Matching, export, security, and Windows UI checks |
| `docs/` | User and contributor documentation |

## Reproducing a PDF issue

Use a synthetic PDF and document the exact input criteria, expected matches, actual matches, and page layout. For text split across lines, preserve the original break and distinguish a printed hyphen from a discretionary break. For a two-column issue, include a phrase that would match only if separate columns were joined.
