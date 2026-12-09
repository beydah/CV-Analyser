# CV Analyser

**Compare PDF resumes against a rubric you control.** CV Analyser is a Windows desktop app for finding criterion matches, inspecting the supporting text, and comparing candidates side by side.

The current source opens directly into the workspace.

[Windows releases](https://github.com/beydah/CV-Analyser/releases) · [Build and test](docs/build.md) · [User guide](docs/usage.md) · [MIT license](LICENSE)

[![Windows build](https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml/badge.svg)](https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml)

![CV Analyser on Windows: import two synthetic CVs, enter criteria, and compare matches](docs/media/cv-analyser-demo.gif)

[Import screen](docs/media/01-import.png) · [Criteria and results](docs/media/02-criteria.png) · [Comparison matrix](docs/media/03-compare.png)

## First comparison

1. Open CV Analyser and add two or more PDF resumes.
2. Enter the job criteria and run the analysis.
3. Inspect matches and open the comparison matrix to review differences and supporting evidence.
4. Export an HTML or PDF scorecard if you need a record for review.

## What it supports

| Capability | What you can do |
| --- | --- |
| PDF matching | Review selectable-text resumes, including Turkish and English two-column layouts. |
| Candidate comparison | Compare candidates by criterion and inspect the evidence behind matches. |
| Scorecards | Export individual or comparison results as HTML or PDF. |
| Language | Use the Windows interface in English or Turkish. |
| Offline workflow | Run PDF matching without setting a Gemini key. Online analysis and OCR have separate settings. |

## Get started on Windows

Use the [Releases page](https://github.com/beydah/CV-Analyser/releases) to find the latest packaged build. To work with the current source, follow [Build and test on Windows](docs/build.md). Releases may lag behind the source.

## Project guide

- [Usage and data handling](docs/usage.md)
- [Build, tests, and repository layout](docs/build.md)
- [Contributing](CONTRIBUTING.md)
