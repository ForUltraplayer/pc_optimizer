# PC Optimizer 0.2.3 — Windows 11 x64

[한국어](README.md)

A diagnostic app that brings existing Windows, vendor, and package tools together on one screen. No LLM is required. Diagnostics are read-only; cleanup runs only from a separate screen, after you review the targets and confirm.

0.2.3 **fixes closing the window while an action is running, the disk check at the next boot, and the file cleanup preview**. Troubleshooting commands that change the system or need a restart now ask for confirmation before they run. A scheduled boot disk check cannot be canceled from the app, and the check during an actual restart has not been verified.

0.2.2 added 19 official download shortcuts for utilities. It covers the 15 tools in the body of the source article and the 6 alternatives it mentions, and reuses the existing HWiNFO and CrystalDiskInfo cards, for 34 external tool cards in total. Each card shows what the tool is for, how to use it, what is free, and the conditions for business use.

It also includes the in-card progress, run confirmation, and result display improved in 0.2.1, plus the existing advanced features: direct control of MPO, HAGS, and Game Mode from the former Advanced tab, NVIDIA per-game ReBAR and RTX Video Super Resolution, and AMD video upscaling. Original values are restored from the completion card or the action history. It also includes restarting into the Advanced Startup screen, where you can choose BIOS/UEFI or Safe Mode.

[0.2.3 download and changes](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.2.3) · [Windows x64 ZIP](https://github.com/ForUltraplayer/pc_optimizer/releases/download/v0.2.3/PcOptimizer-v0.2.3-win-x64.zip) · [Previous beta](https://github.com/ForUltraplayer/pc_optimizer/releases/tag/v0.0.2-beta.1)

ReBAR is controlled only for **game profiles** where a supported setting is observed, and BIOS settings are not changed. NVIDIA video control uses a private driver interface. AMD uses the official ADLX, but actual device application is unverified because this development PC has no AMD device. GPU writes and restores were verified with test doubles; applying and restoring on real devices needs further evaluation. Nothing runs for unknown formats, failed queries, or the SystemOnly scope (elevated as a different user). [Verification and limits](docs/reviews/2026-09-28-gpu-beta.md)

Acting from a card keeps the scroll position, and the reason an action could not run is shown on that card. Additional app file discovery results (community rules) are shown by default. File and cache cleanup runs only after a separate run confirmation and cannot be undone.

## Running

Download `PcOptimizer-v<version>-win-x64.zip` from GitHub Releases, extract it, and run only **`PcOptimizer.exe`** (no installation; a single executable that includes the .NET runtime). Click "Yes" at the administrator prompt. To remove it, delete the folder; settings and logs are in `%LocalAppData%\PcOptimizer`. The top level of the zip contains only `PcOptimizer.exe`, `실행방법.txt`, `LICENSES/` (license notices), and `rules/` (the original rule files `winapp2.ini`, `supplement.ini`, `rule-metadata.json` and their sources `sources.json`, not read at run time).

1. **Start scan**: queries hardware, settings, storage, and app caches. Shows why something could not be checked and the observed scope.
2. **Check online updates**: queries NVIDIA and Windows Update only in the scan you choose. Nothing is installed.
3. **Choose an improvement · result · undo**: choose one of user and Windows temporary files, Explorer cache, Adobe default media and waveform caches, installed npm/pip/NuGet HTTP tools, or power plans. Actions run only after **target review → separate run confirmation**. The result and the rescan status appear in the same window. If you try to close the app while an action is running, it requests a stop, and you can close the app once the action has actually ended and any recovery result is confirmed.
4. **Trial of an NHz refresh-rate candidate**: re-checks the target and refresh rate before the trial. If you do not keep it within 15 seconds, it tries to revert; if the app or driver hangs, you may need to recover manually.

**Adobe default media cache cleanup** in preview.4 targets only `.cfa` and `.pek` files in the current user's default `Roaming\Adobe\Common\Media Cache Files`, and **default waveform cache cleanup** targets only `.pek` files in `Peak Files`, in both cases only files whose creation and modification are both more than 90 days old. Default media cache review can also be opened from the Adobe result card. It refuses while the app is running or when a query fails, and never deletes files created after the preview, files in use, or protected targets. Cache databases, source media, projects, render output, and moved cache locations are not included. Audio conformation and waveforms may take time to rebuild afterwards. The 90-day rule does not prove a file is unused; do not open the related apps during cleanup.

Review expected effect, current state, what to do, and cautions under **Recommended actions** on the first screen. Healthy, informational, and could-not-check results and community observations are under **All results**; raw measurements and sources are under **Details** on each card. Export is under **Scan options** at the bottom of the window. The app always runs as administrator (UAC prompt). If you elevate from a standard account to a different administrator account, only the system scope is scanned and this account's items (startup programs, temporary files, app caches) are not scanned or cleaned; signing in with an administrator account and running it scans everything. Observed cache sizes are not added to space recovered or to the number of improvement candidates.

**View setting candidates / View driver results** jump straight to those results. Drivers whose online lookup was skipped are shown as **before online comparison**. After cache cleanup, the logical sizes right before and after the run and the result are compared, and the latest cleanup result stays on the main screen even after closing the window and rescanning. This is not a measurement of actual disk space recovered.

**My PC specs** lists the CPU, motherboard, GPU, RAM, SSD, HDD, and monitors in one column. By default it is anonymized, without identifying information such as the PC name, user name, and serial numbers; turn on the include-identifying-information toggle only when needed. You can copy the text, save TXT (UTF-8 without BOM), or save PNG (96 DPI).

Automatic cleanup runs only tools installed in protected locations such as Program Files (`%ProgramFiles%`, `%ProgramFiles(x86)%`, `%ProgramW6432%`). Tools installed in user folders (nvm, per-user Python, and so on) are not run by the administrator app; instead it shows the official command to run yourself in a terminal. Cache cleanup does not open when the app was elevated as a different administrator account. Caches moved outside the current user profile, protected or synced paths, links/placeholders, and incompletely read targets are not cleaned automatically. The tool must be installed, and it is not installed automatically. For pip, the pip module must be usable in isolated mode of a protected-location Python found on PATH. Cache cleanup cannot be undone, and later installs will need to download again. Do not run it during package installs or builds.

Squirrel version folders, NuGet global packages, driver installation, and security setting changes are not automatic actions.

## Development and verification

Uses .NET SDK 10.0.404 (pinned in `global.json`). When you raise the SDK, also refresh the lock files with `dotnet restore --force-evaluate`.

```powershell
dotnet build -c Release
dotnet test tests/PcOptimizer.Tests -c Release --no-build --filter "Category!=Smoke&Category!=Online&Category!=ToolSmoke"
```

- `Category=Smoke`: queries the real PC and checks owned temporary cache/link fixtures. Requires WMI and link-creation permission, and npm/dotnet installed.
- `Category=Online`: real NVIDIA and WUA searches, no installation.
- `Category=Flaky`: intermittently failing tests whose cause is not yet confirmed. They run with the command above and are excluded only in CI ([list and reasons](docs/ci-test-exclusions.md), in Korean).
- `Category=ToolSmoke`: pip fixture cleanup verification with a Python executable set explicitly in `PCOPTIMIZER_TEST_PYTHON`. Not used in the product's default checks.
- `PCOPTIMIZER_UI_ARTIFACTS`: optionally sets a folder for saving rendering-test PNGs.

## Release

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/package.ps1
```

When `dist/PcOptimizer-v<Version>-win-x64.zip` is created, attach it to a GitHub Release. Users extract the zip and run `PcOptimizer.exe`. The version is read from `<Version>` in `src/PcOptimizer.App/PcOptimizer.App.csproj`. The App project has single-file, self-contained (win-x64) publish properties, and the intermediate publish folder is `dist/publish` (`dist/` is not committed to git).

The icon is `src/PcOptimizer.App/Assets/app.ico`. It can be regenerated without external assets with `powershell -NoProfile -ExecutionPolicy Bypass -File tools/make-icon.ps1 -Output src/PcOptimizer.App/Assets/app.ico` (same result); to switch to a designer icon, replace only this file. Third-party notices are in `THIRD-PARTY-NOTICES.md`.

Read the [shared review ledger](docs/reviews/REVIEW_LEDGER.md), [current verification and limits](docs/reviews/2026-09-27-validation.md), and [automatic action contracts and official command sources](docs/superpowers/specs/2026-09-27-first-release-actions.md) before continuing work. These documents are in Korean.

Real standard-user UI/UAC flows, monitor DPI changes, PCs without a separate .NET install, and every tool version combination remain unverified. The readable copies under rules are for checking sources; the app uses only the policy embedded in its assembly. Winapp2 attribution and CC BY-SA terms follow `rules/LICENSE-winapp2.md` (`LICENSES/winapp2-CC-BY-SA-4.0.md` in the release zip).
