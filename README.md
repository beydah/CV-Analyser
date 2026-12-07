<h1 align="center">CV Analyser</h1>

<p align="center">
  <strong>v2.0 &mdash; Layout-aware PDF resume parsing, 4-stage Agentic Gemini 3.8 auditing, side-by-side Comparison Matrix, HTML5/PDF Scorecards, and Zinc Light/Dark High-DPI UI</strong>
</p>

<p align="center">
  <a href="https://github.com/beydah/CV-Analyser/actions"><img src="https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml/badge.svg" alt="Build Status" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-green.svg" alt="License" /></a>
  <img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/Platform-Windows-0078D6.svg" alt="Windows" />
</p>

---

## Overview

CV Analyser v2.0 is a Windows desktop application (.NET Framework 4.8 / WinForms, `PerMonitorV2` High-DPI) designed for recruiters and hiring teams to batch-process PDF resumes, rank candidates against structured criteria, run grounded AI evaluations, compare candidates side-by-side, and export committee-ready scorecards.

### Key Capabilities

| Capability | Description |
| --- | --- |
| **2-Column PDF Parser** | Geometric layout extraction (`C_Pdf_Layout`) detects multi-baseline column gutters to prevent cross-column phrase merging, rejoins line-wrapped hyphenated words, and normalizes English/Turkish text (`İ`/`ı`, `FormKC`). |
| **4-Stage Agentic Gemini 3.8 Pipeline** | Orchestrates screening through `C_Recruiter_Agent` and `C_Gemini_Client` using `gemini-3.8-flash` (`x-goog-api-key` header, `responseMimeType: "application/json"`), with a deterministic offline fallback when no API key is configured. |
| **Side-by-Side Comparison Matrix** | `C_Candidate_Comparison` evaluates top candidates against a shared weighted rubric (`CandidateComparisonMatrix`), aligns evidence cells by criterion, flags `HasDifference` rows, and surfaces verbatim quotes, rationales, and interview questions in an interactive inspector. |
| **HTML5 & PDF Scorecard Exporter** | `C_Scorecard_Exporter` generates standalone, XSS-encoded HTML5 scorecards (A4 print-ready) and formatted PDF hiring reports (via iTextSharp) for both single candidates and multi-candidate comparisons. |
| **Default-Off Image-PDF OCR Policy** | `C_App_Settings.EnableImagePdfOcrFallback` is **off by default** (`false`) to enforce strict ATS compliance: textless/image-only PDFs are placed in `FilesWithoutText` with zero network calls unless explicitly opted in via Settings (`gemini-3.8-flash` `inline_data` `application/pdf`, bounded by `MaxOcrPdfBytes` and scrubbed by `C_Prompt_Guard`). |
| **Modern Zinc Light/Dark High-DPI UI** | `C_Theme` and `C_Vector_Icons` provide crisp GDI+ vector icons, Zinc Light (`#F9FAFB` / `#FFFFFF`) and Zinc Dark (`#09090B` / `#18181B`) tokens, `C_Modern_Card`, `C_Badge_Pill`, `C_Toast_Banner`, drag-and-drop folder/PDF loading, comma-delimited multi-criteria entry, and live candidate filtering. |
| **Memory-Only Session API Key & Settings** | `C_Settings_Dialog` persists non-secret preferences atomically to `settings.json` via `C_App_Settings`, while `SessionGeminiApiKey` stays strictly in process memory and is never written to disk. |
| **Prompt-Injection Shield** | `C_Prompt_Guard` strips indirect prompt-injection payloads embedded in untrusted PDF resumes (including OCR output) and enforces `VerifyVerbatimQuote` grounding so fabricated or unverified quotes are discarded. |
| **PBKDF2 + CSPRNG OTP Security** | `C_Password_Hasher` protects credentials with salted PBKDF2-HMAC-SHA256 (`600,000` iterations, constant-time comparison). Account workflows enforce 5-attempt lockout, CSPRNG OTP codes with expiration, and single-use replay prevention. |
| **Path & URL Guardrails** | `C_Path_Guard` blocks `..` directory traversal, Windows reserved device names (`CON`, etc.), non-PDF files, and unsafe URI schemes (`file://`, `http://`), allowing only validated paths and `https://` URLs. |

---

## 4-Stage Agentic Gemini 3.8 Pipeline & Comparison Matrix

When processing candidate resumes, the recruiter agent executes a bounded four-stage workflow:

1. **Layout-Aware Extraction & Policy-Gated Sanitization** — Extracts column-ordered text blocks via `C_Pdf_Layout` and scrubs adversarial instructions with `C_Prompt_Guard`. Image-only PDFs are skipped (`FilesWithoutText` / `IsImageOnlyPdfSkipped`) with zero HTTP requests unless OCR fallback is explicitly enabled in Settings.
2. **Deterministic Baseline & Verbatim Evidence Extraction** — Computes exact token/phrase coverage and Turkish-safe keyword matches (`C_Resume`), serving as the standalone offline fallback when no API key is set.
3. **Structured Gemini 3.8 Evaluation & Audit** — Calls the `gemini-3.8-flash` REST endpoint over HTTPS using the `x-goog-api-key` header (never query-string `?key=`) and `responseMimeType: "application/json"` for schema-constrained candidate assessment.
4. **Verbatim Quote Grounding, Matrix Alignment & Scorecard Export** — Verifies every returned evidence quote via `VerifyVerbatimQuote`, aligns candidates side-by-side in `CandidateComparisonMatrix` (highlighting differing criteria), generates targeted interview questions, and exports XSS-safe HTML5 or PDF scorecards.

---

## Keyboard Shortcuts

| Shortcut | Action |
| --- | --- |
| `Ctrl+O` | Open resume folder (also supports dragging and dropping a folder or PDF onto the workspace) |
| `F5` | Rank candidates against current screening criteria |
| `Ctrl+E` | Switch to Agentic Audit tab and run 4-stage Gemini 3.8 evaluation on the selected candidate |
| `Ctrl+M` | Switch to Comparison Matrix tab and build multi-candidate comparison |
| `Ctrl+,` | Open Settings & Session API Key modal (`C_Settings_Dialog`) |
| `Enter` *(in criteria input)* | Add one or more comma/semicolon/newline-delimited screening criteria |
| `Delete` *(in criteria list)* | Remove selected screening criteria |

---

## Project Structure

```text
CV-Analyser/
├── .github/workflows/                 # CI build & automated test workflow
│   └── dotnet-desktop.yml
├── backend/                           # Business logic, security, AI, & data layer
│   ├── ai/                            # Prompt guard, Gemini 3.8 client, agent, matrix, & exporter
│   ├── auth/                          # PBKDF2 password hashing & local account/OTP store
│   ├── core/                          # App utilities, settings, path/URL guards, validation
│   └── resume/                        # 2-column PDF parser, matcher, & resume store
├── frontend/                          # WinForms UI layer (Atomic Design, Zinc Light/Dark)
│   ├── atoms/                         # Theme tokens, GDI+ vector icons, cards/pills/toasts, helpers
│   └── pages/                         # Entry, Account, Password, Analyser, & Settings dialog
├── scripts/
│   └── run-tests.ps1                  # Release build + test compilation & 5-suite execution
├── tests/                             # Automated unit, integration, & UI accessibility suites
│   ├── resume-matching.cs             # PDF layout, bilingual matching, & WinForms checks
│   ├── security-auth-tests.cs         # PBKDF2, path guard, lockout, & CSPRNG OTP checks
│   ├── agentic-recruiter-tests.cs     # Prompt-injection shield & Gemini client checks
│   ├── matrix-ocr-scorecard-tests.cs  # Default-off OCR policy, matrix diff, & HTML/PDF export checks
│   ├── ui-ux-accessibility-tests.cs   # Theme, vector icons, TabIndex, live filter, & screenshots
│   └── test-runner.cs                 # Unified 5-suite test entrypoint (TestRunner)
├── Asset/                             # Legacy icon & image assets
├── Properties/                        # Assembly metadata, InternalsVisibleTo, & resources
├── App.config                         # Runtime configuration, PerMonitorV2 DPI, & env var docs
├── app.manifest                       # Windows PerMonitorV2 DPI awareness manifest
├── Program.cs                         # Application entry point
└── CV_Analyser.csproj                 # MSBuild project file
```

---

## Quick Start

### Prerequisites

- **Windows 10** or later
- **.NET Framework 4.8** Developer Pack / MSBuild
- **Visual Studio 2019+** (or Build Tools) with *.NET Desktop Development* workload
- **NuGet CLI** (to restore `iTextSharp`, `BouncyCastle.Cryptography`, and `Newtonsoft.Json`)

### Build & Run

```powershell
# Clone the repository
git clone https://github.com/beydah/CV-Analyser.git
cd CV-Analyser

# Restore NuGet packages
nuget restore CV_Analyser.sln

# Build Release
msbuild CV_Analyser.csproj /p:Configuration=Release /p:Platform=AnyCPU

# Run
.\bin\Release\CV_Analyser.exe
```

### Optional Gemini Configuration

API credentials can be supplied at runtime via environment variables or entered as a memory-only session key in **Settings** (`Ctrl+,`):

```powershell
$env:GEMINI_API_KEY = "your-api-key"
$env:GEMINI_MODEL   = "gemini-3.8-flash"   # Optional; defaults to gemini-3.8-flash
```

If no API key is configured, CV Analyser automatically falls back to deterministic offline evaluation without making network requests.

---

## Running Automated Tests

The PowerShell 5.1-compatible runner builds `CV_Analyser.csproj` in `Release` mode, compiles `tests\*.cs` into `obj\Tests\CV_Analyser_Tests.exe`, stages required NuGet assemblies, and executes all 5 test suites (`ResumeMatchingTest`, `SecurityAuthTests`, `AgenticRecruiterTests`, `MatrixOcrScorecardTests`, `UiUxAccessibilityTests`):

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1
```

Or using PowerShell 7+:

```powershell
pwsh ./scripts/run-tests.ps1
```

To also capture and verify WinForms UI screenshots (`analyser-light.png`, `analyser-matrix.png`, `settings-dialog.png`, `entry-light.png`), set `CV_ANALYSER_SCREENSHOT_DIR` before running the script (or pass `--screenshots-dir <path>` directly to `CV_Analyser_Tests.exe`):

```powershell
$env:CV_ANALYSER_SCREENSHOT_DIR = "$PWD\obj\TestScreenshots"
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1
```

---

## Dependencies

| Package | Version | Purpose |
| --- | --- | --- |
| [iTextSharp](https://www.nuget.org/packages/iTextSharp) | 5.5.13.7 | Layout-aware PDF text extraction & PDF scorecard export |
| [BouncyCastle.Cryptography](https://www.nuget.org/packages/BouncyCastle.Cryptography) | 2.7.0 | Cryptography support for iTextSharp |
| [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json) | 13.0.4 | JSON serialization, settings persistence, & Gemini payload parsing |

---

## Documentation & Policies

| Document | Description |
| --- | --- |
| [Contributing](CONTRIBUTING.md) | Coding standards and pull request workflow |
| [Security Policy](SECURITY.md) | Vulnerability reporting and security posture |
| [License](LICENSE) | MIT License terms |

## Contact

- **Developer**: [Beydah Sağlam](https://beydahsaglam.com)
- **Email**: [info.beydahsaglam@gmail.com](mailto:info.beydahsaglam@gmail.com)
- **LinkedIn**: [beydah](https://linkedin.com/in/beydah)
- **GitHub**: [beydah](https://github.com/beydah)
