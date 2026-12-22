<h1 align="center">PC Optimizer</h1>

<p align="center">
  <strong>Windows 11 diagnostics and guided maintenance app connecting built-in Windows, vendor, and package tools</strong>
</p>

<p align="center">
  <a href="https://github.com/ForUltraplayer/pc_optimizer/releases/latest"><img src="https://img.shields.io/github/v/release/ForUltraplayer/pc_optimizer?label=Release&color=22c55e" alt="Latest Release"></a>
  <img src="https://img.shields.io/badge/Platform-Windows%2011%20x64-0078D4" alt="Windows 11 x64">
  <img src="https://img.shields.io/badge/Built%20with-C%23%20%C2%B7%20.NET%2010-512BD4" alt="C# · .NET 10">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-GPL--3.0-blue" alt="GPL-3.0 License"></a>
</p>

<p align="center">
  <a href="README.md">한국어</a> · English<br>
  <a href="#highlights">Highlights</a> ·
  <a href="#installation">Installation</a> ·
  <a href="#quick-start">Quick Start</a> ·
  <a href="#reference">Reference</a> ·
  <a href="#building-from-source">Build</a> ·
  <a href="#license">License</a>
</p>

---

PC Optimizer brings existing Windows, hardware vendor, and package-manager tools together on one screen—with no LLM required.

Diagnostics are read-only, and cleanup or system changes run only after **target review → separate run confirmation**.

> [!WARNING]
> **Permissions & safety notices**:
> - **Administrator elevation (UAC)**: The app always runs as administrator. Elevating from a standard account to a different administrator account scans only the system scope and skips that user's startup items, temp files, and app caches (sign in as an administrator account to scan everything).
> - **Irreversible operations**: File and cache cleanup cannot be undone. A scheduled next-boot disk check cannot be canceled from the app, and its execution during an actual restart has not been verified.
> - **Direct GPU controls**: NVIDIA video controls use a private driver interface, and AMD uses official ADLX (unverified on real hardware because the dev PC has no AMD GPU). GPU writes and restores were verified with test doubles; real-device evaluation is still needed ([verification and limits](docs/reviews/2026-09-28-gpu-beta.md), Korean).

## Highlights

- **Read-only integrated diagnostics**: Inspects hardware, settings, storage, and app caches (including community winapp2 rules), explaining why items could not be checked and showing the observed scope across **Recommended actions**, **All results**, and per-card **Details**.
- **Two-step confirmed cleanup & safe exit**: Handles user/Windows temp files, Explorer cache, Adobe default media/waveform caches (>90 days old), protected-location npm/pip/NuGet HTTP tools, and power plans only after target review and explicit confirmation. Closing the window during an action requests a stop and waits for termination and recovery confirmation.
- **In-card action UI & advanced controls**: Preserves scroll position and shows progress, confirmation, and errors inline. Includes MPO, HAGS, Game Mode, NVIDIA per-game ReBAR (game profiles only; no BIOS changes) and RTX Video Super Resolution, AMD video upscaling, NHz 15-second refresh-rate trial, Advanced Startup (BIOS/UEFI, Safe Mode) reboot, and confirmed troubleshooting commands.
- **34 official utility download cards**: Includes HWiNFO, CrystalDiskInfo, and 32 more tools with purpose, usage, free-tier scope, and business-use conditions.
- **Anonymized PC spec sheet**: Lists CPU, motherboard, GPU, RAM, SSD, HDD, and monitors with identifying data stripped by default (optional toggle), supporting clipboard copy, TXT (UTF-8 without BOM), and PNG (96 DPI) export.
- **Opt-in online update lookup**: Checks NVIDIA and Windows Update only when selected, with zero automatic installation (skipped drivers show **before online comparison**).

## Installation

Download `PcOptimizer-v0.2.3-win-x64.zip` ([direct download](https://github.com/ForUltraplayer/pc_optimizer/releases/download/v0.2.3/PcOptimizer-v0.2.3-win-x64.zip)) and `PcOptimizer-v0.2.3-win-x64.zip.sha256` from the [0.2.3 release](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.2.3) or [latest releases](https://github.com/ForUltraplayer/pc_optimizer/releases/latest) ([previous beta](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.0.2-beta.1)).

1. Extract the ZIP and run **`PcOptimizer.exe`** only (no installation; self-contained single executable bundling .NET).
2. Click **Yes** at the administrator UAC prompt.
3. To remove it, delete the extracted folder (settings and logs live in `%LocalAppData%\PcOptimizer`).

The ZIP root contains only `PcOptimizer.exe`, `실행방법.txt`, `LICENSES/` (license notices), and `rules/` (`winapp2.ini`, `supplement.ini`, `rule-metadata.json`, and `sources.json` for attribution—not read at runtime).

## Quick Start

1. **Start scan**: Queries hardware, settings, storage, and app caches. Use **View setting candidates / View driver results** to jump directly to results; export lives under **Scan options** at the bottom.
2. **Check online updates (optional)**: Queries NVIDIA and Windows Update without installing anything.
3. **Choose an improvement · result · undo**: Runs only after target review → separate run confirmation. Compares logical sizes right before and after cleanup (kept on the main screen across rescans; not a measurement of actual disk space freed). Original values can be restored from the completion card or action history.
4. **Trial an NHz refresh-rate candidate**: Re-checks target and refresh rate before testing. Reverts if not confirmed within 15 seconds (manual recovery may be needed if a driver or app hangs).
5. **Share My PC specs**: Keep anonymized mode or toggle identifying info on, then copy text or save TXT / PNG.

## Reference

<details>
<summary><strong>Recent release highlights (0.2.1 – 0.2.3)</strong></summary>

- **0.2.3**: Fixed closing the window during an action, next-boot disk check, and file cleanup preview. Troubleshooting commands that alter the system or require a restart now show a confirmation dialog first.
- **0.2.2**: Added 19 official download shortcuts (15 from the body of the source article and 6 alternatives, reusing existing HWiNFO and CrystalDiskInfo cards for 34 total).
- **0.2.1**: Improved in-card progress, confirmation, and result UI and retained MPO, HAGS, Game Mode, NVIDIA per-game ReBAR / RTX Video Super Resolution, AMD video upscaling, and Advanced Startup reboot features.

</details>

<details>
<summary><strong>Cleanup boundaries, exclusions &amp; Adobe cache rules</strong></summary>

- **Protected-location tools only**: Automatic cleanup only invokes tools installed in protected directories (`%ProgramFiles%`, `%ProgramFiles(x86)%`, `%ProgramW6432%`). For tools in user folders (nvm, per-user Python, etc.), the elevated app refuses to run them and displays the official command to run in your own terminal.
- **pip requirement**: Must be usable in isolated mode from a protected-location Python found on `PATH`.
- **Excluded items**: Cache cleanup is disabled when elevated as a different admin account. Caches moved outside the current user profile, protected/synced paths, links/placeholders, and incompletely read targets are skipped. Do not run during package installs or builds (future installs must re-download).
- **Never automated**: Squirrel version folders, NuGet global packages, driver installation, and security setting changes.
- **Observed-size accounting**: Observed cache sizes are not counted as space recovered or as improvement candidates.
- **Adobe default cache cleanup (`preview.4`)**: Targets only `.cfa`/`.pek` files in `Roaming\Adobe\Common\Media Cache Files` and `.pek` files in `Peak Files` whose creation **and** modification times are both older than 90 days (also accessible from the Adobe result card). Refuses while the app is running or on query failure; excludes newly created files, in-use files, protected targets, cache databases, source media, projects, render outputs, and moved cache folders. Audio conforming and waveforms may rebuild afterward; 90 days does not prove a file is unused, so keep related apps closed during cleanup.

</details>

<details>
<summary><strong>Advanced GPU controls, verification &amp; unverified areas</strong></summary>

- **GPU control scope**: ReBAR applies only to **game profiles** exposing a supported setting and never modifies BIOS. Nothing executes on unknown formats, failed queries, or `SystemOnly` elevation scope. See [verification and limits](docs/reviews/2026-09-28-gpu-beta.md) (Korean).
- **Review & spec docs (Korean)**: [shared review ledger](docs/reviews/REVIEW_LEDGER.md), [current verification and limits](docs/reviews/2026-09-27-validation.md), [automatic action contracts and official command sources](docs/superpowers/specs/2026-09-27-first-release-actions.md).
- **Remaining unverified areas**: real standard-user UI/UAC flows, monitor DPI changes, PCs without a separate .NET installation, full matrix of tool versions, and disk check execution during an actual reboot.

</details>

<details>
<summary><strong>Test categories &amp; packaging details</strong></summary>

- `Category=Smoke`: real PC queries plus owned temp cache/link fixtures (requires WMI, link-creation rights, and npm/dotnet).
- `Category=Online`: live NVIDIA and WUA lookups (no installation).
- `Category=Flaky`: intermittently failing tests with unconfirmed root cause; included locally and skipped only in CI ([list and reasons](docs/ci-test-exclusions.md), Korean).
- `Category=ToolSmoke`: pip fixture cleanup check using Python pointed to by `PCOPTIMIZER_TEST_PYTHON` (not part of default checks).
- `PCOPTIMIZER_UI_ARTIFACTS`: optional directory for saving rendering-test PNGs.
- **Packaging**: `tools/package.ps1` reads `<Version>` from `src/PcOptimizer.App/PcOptimizer.App.csproj`, publishes single-file self-contained `win-x64` output under `dist/publish` (gitignored), and produces `dist/PcOptimizer-v<Version>-win-x64.zip`.
- **Icon regeneration**: `powershell -NoProfile -ExecutionPolicy Bypass -File tools/make-icon.ps1 -Output src/PcOptimizer.App/Assets/app.ico` (no external assets; swap this file only for a custom icon).

</details>

## Building from Source

Requires .NET SDK 10.0.404 (pinned in `global.json`). When upgrading the SDK, also refresh lock files with `dotnet restore --force-evaluate`.

```powershell
# Release build
dotnet build -c Release

# Default test suite
dotnet test tests/PcOptimizer.Tests -c Release --no-build --filter "Category!=Smoke&Category!=Online&Category!=ToolSmoke"

# Build release ZIP (output: dist/PcOptimizer-v<Version>-win-x64.zip)
powershell -NoProfile -ExecutionPolicy Bypass -File tools/package.ps1
```

## License

- **License**: [GNU GPL-3.0](LICENSE)
- **Third-party notices**: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) (.NET 10 runtime & WPF, `System.Management` & `System.CodeDom`, CommunityToolkit.Mvvm, WPF-UI, NVIDIA NVAPI / DLSSTweaks declarations, custom dynamic binding for public AMD ADLX API — no driver or SDK binaries bundled)
- **Rules data (`winapp2.ini`)**: CC-BY-SA-4.0 — attribution and modification notes live in [`rules/LICENSE-winapp2.md`](rules/LICENSE-winapp2.md) (`LICENSES/winapp2-CC-BY-SA-4.0.md` in the release ZIP). The readable copies in `rules/` are for provenance only; the app reads only the policy embedded in its assembly.
