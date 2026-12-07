<h1 align="center">CV Analyser</h1>

<p align="center">
  <strong>Layout-aware PDF resume parsing, deterministic ranking, and 4-stage Agentic Gemini 3.8 screening for recruiters</strong>
</p>

<p align="center">
  <a href="https://github.com/beydah/CV-Analyser/actions"><img src="https://github.com/beydah/CV-Analyser/actions/workflows/dotnet-desktop.yml/badge.svg" alt="Build Status" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-green.svg" alt="License" /></a>
  <img src="https://img.shields.io/badge/.NET_Framework-4.8-purple.svg" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/Platform-Windows-0078D6.svg" alt="Windows" />
</p>

---

## Overview

CV Analyser is a Windows desktop application (.NET Framework 4.8 / WinForms) designed for recruiters and HR teams to batch-process PDF resumes, rank candidates against structured criteria, run grounded AI evaluations, and export top-ranked CVs safely.

### Key Capabilities

| Capability | Description |
| --- | --- |
| **2-Column PDF Parser** | Geometric layout extraction (`C_Pdf_Layout`) detects multi-baseline column gutters to prevent cross-column phrase merging, rejoins line-wrapped hyphenated words, and normalizes English/Turkish text (`İ`/`ı`, `FormKC`). |
| **4-Stage Agentic Gemini 3.8 Pipeline** | Orchestrates screening through `C_Recruiter_Agent` and `C_Gemini_Client` using `gemini-3.8-flash` (`x-goog-api-key` header, `responseMimeType: "application/json"`), with an offline deterministic fallback when `GEMINI_API_KEY` is not configured. |
| **Prompt-Injection Shield** | `C_Prompt_Guard` strips indirect prompt-injection payloads embedded in untrusted PDF resumes and enforces `VerifyVerbatimQuote` grounding so fabricated or unverified quotes are discarded. |
| **PBKDF2 + CSPRNG OTP Security** | `C_Password_Hasher` protects credentials with salted PBKDF2-HMAC-SHA256 (`600,000` iterations, constant-time comparison). Account workflows enforce 5-attempt lockout, CSPRNG OTP codes with expiration, and single-use replay prevention. |
| **Path & URL Guardrails** | `C_Path_Guard` blocks `..` directory traversal, Windows reserved device names (`CON`, etc.), non-PDF files, and unsafe URI schemes (`file://`, `http://`), allowing only validated paths and `https://` URLs. |
| **Batch Export & Top Spotlight** | Surfaces the highest-scoring candidates and exports ranked PDFs into a validated output folder. |

---

## 4-Stage Agentic Gemini 3.8 Pipeline

When processing candidate resumes, the recruiter agent executes a bounded four-stage workflow:

1. **Layout-Aware Extraction & Sanitization** — Extracts column-ordered text blocks via `C_Pdf_Layout` and scrubs adversarial instructions with `C_Prompt_Guard`.
2. **Deterministic Baseline Scoring** — Computes exact token/phrase coverage and Turkish-safe keyword matches (`C_Resume`), serving as the standalone offline fallback when no API key is set.
3. **Structured Gemini 3.8 Evaluation** — Calls the `gemini-3.8-flash` REST endpoint over HTTPS using the `x-goog-api-key` header (never query-string `?key=`) and `responseMimeType: "application/json"` for schema-constrained candidate assessment.
4. **Verbatim Quote Grounding** — Verifies every returned evidence quote against the source resume text via `VerifyVerbatimQuote` and drops ungrounded quotes before surfacing results to the UI.

---

## Project Structure

```text
CV-Analyser/
├── .github/workflows/          # CI build & automated test workflow
│   └── dotnet-desktop.yml
├── backend/                    # Business logic, security, & data layer
│   ├── auth/                   # Password hashing & account/OTP storage
│   ├── core/                   # App helpers, path/URL guards, validation
│   └── resume/                 # 2-column PDF parser, matcher, & Gemini agent
├── frontend/                   # WinForms UI layer (Atomic Design)
│   ├── atoms/                  # Shared UI helpers
│   └── pages/                  # Entry, Account, Password, & Analyser forms
├── scripts/
│   └── run-tests.ps1           # Release build + test compilation & execution
├── tests/                      # Automated unit & integration test suites
│   ├── resume-matching.cs      # PDF layout, bilingual matching, & WinForms checks
│   ├── security-auth-tests.cs  # PBKDF2, path guard, lockout, & CSPRNG OTP checks
│   ├── agentic-recruiter-tests.cs # Prompt-injection shield & Gemini client checks
│   └── test-runner.cs          # Unified test entrypoint (TestRunner)
├── Asset/                      # Icons and UI images
├── Properties/                 # Assembly metadata & resources
├── App.config                  # Runtime configuration & Gemini env var docs
├── Program.cs                  # Application entry point
└── CV_Analyser.csproj          # MSBuild project file
```

---

## Quick Start

### Prerequisites

- **Windows 10** or later
- **.NET Framework 4.8** Developer Pack / MSBuild
- **Visual Studio 2019+** (or Build Tools) with *.NET Desktop Development* workload
- **NuGet CLI** (to restore `iTextSharp`, `Newtonsoft.Json`, and `BouncyCastle`)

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

API credentials are read from environment variables at runtime rather than stored in `App.config`:

```powershell
$env:GEMINI_API_KEY = "your-api-key"
$env:GEMINI_MODEL   = "gemini-3.8-flash"   # Optional; defaults to gemini-3.8-flash
```

If `GEMINI_API_KEY` is omitted, CV Analyser automatically falls back to deterministic offline ranking without network calls.

---

## Running Automated Tests

The repository includes a PowerShell 5.1-compatible test runner script that compiles the application in `Release` mode, builds `obj\Tests\CV_Analyser_Tests.exe` from `tests\*.cs`, stages required runtime assemblies, and runs all test suites:

```powershell
pwsh ./scripts/run-tests.ps1
```

Or on Windows PowerShell 5.1:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1
```

---

## Dependencies

| Package | Version | Purpose |
| --- | --- | --- |
| [iTextSharp](https://www.nuget.org/packages/iTextSharp) | 5.5.13.3 | Layout-aware PDF text extraction |
| [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json) | 13.0.4 | JSON serialization & Gemini payload parsing |
| [BouncyCastle](https://www.nuget.org/packages/BouncyCastle) | 1.8.9 | Cryptography support |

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
