# CV Analyser

**Compare PDF resumes against a rubric you control.** CV Analyser is a Windows desktop app for finding criterion matches, inspecting the supporting text, and comparing candidates side by side.

The Windows workspace takes you from source PDFs to a side-by-side comparison in four steps. Choose System, Light, or Dark from the toolbar, and switch between English and Turkish in Settings.

[Windows releases](https://github.com/beydah/CV-Analyser/releases) · [Build and test](docs/build.md) · [User guide](docs/usage.md) · [MIT license](LICENSE)

[![Windows build](https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml/badge.svg)](https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml)

![CV Analyser on Windows: add two synthetic CVs, enter criteria, review results, and compare matches](docs/media/cv-analyser-demo.gif)

[CVs](docs/media/01-import.png) · [Criteria](docs/media/02-criteria.png) · [Results](docs/media/03-results.png) · [Comparison](docs/media/04-compare.png)

## First comparison

1. **CVs.** Add two or more PDF resumes.
2. **Criteria.** Enter the job criteria and run the analysis.
3. **Results.** Review each candidate’s score and the matching evidence.
4. **Comparison.** Compare candidates against the same criteria. Export an HTML or PDF scorecard when you need a record.

## What it supports

| Capability | What you can do |
| --- | --- |
| PDF matching | Review selectable-text resumes, including Turkish and English two-column layouts. |
| Candidate comparison | Compare candidates by criterion and inspect the evidence behind matches. |
| Scorecards | Export individual or comparison results as HTML or PDF. |
| Interface | Use English or Turkish with a system, light, or dark theme. |
| Offline workflow | Run PDF matching without setting a Gemini key. Online analysis and OCR have separate settings. |

## Get started on Windows

Download the [Windows x64 setup](https://github.com/beydah/CV-Analyser/releases/download/v2.0.0/CV-Analyser-2.0.0-win-x64-setup.exe), run the wizard, and open **CV Analyser** from Start. The installer includes the .NET 10 desktop runtime. Remove the app from **Settings → Apps → Installed apps**.

To build from source, follow [Build and test on Windows](docs/build.md).

## Project guide

- [Usage and data handling](docs/usage.md)
- [Build, tests, and repository layout](docs/build.md)
- [Contributing](CONTRIBUTING.md)
