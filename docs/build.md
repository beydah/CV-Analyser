# Build and test on Windows

## Prerequisites

- Visual Studio or Visual Studio Build Tools with MSBuild and NuGet.
- The .NET Framework 4.8 Developer Pack, which includes the reference assemblies.
- An interactive Windows desktop for WinForms integration checks.

Run these commands from a Visual Studio Developer PowerShell at the repository root.

```powershell
nuget restore CV_Analyser.sln
msbuild CV_Analyser.csproj /p:Configuration=Release /p:Platform=AnyCPU
powershell -NoProfile -File scripts/run-tests.ps1
```

Start `bin/Release/CV_Analyser.exe` from its output folder. Keep dependency DLLs alongside the executable.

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
