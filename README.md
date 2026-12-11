# Small Wonders — B1 laboratory

Separate Unity **6000.6.12f1** project. Cup Toss remains the platform reference in `../CupToss`. This is an autonomous desktop laboratory, not the full desktop game or an XR build. Development stops at B1 for owner review.

## Run

From this folder in PowerShell:

```powershell
.\Open-Laboratory.ps1
```

The helper runs `Builds\Desktop\SmallWonders.exe` at 1280×720 when available. Keep the executable with its adjacent data and DLL files. Every launch starts a disposable seed-42 scenario; there is **no production save/load** yet. Alt+F4 closes it.

For the Editor:

```powershell
.\Open-Laboratory.ps1 -Editor
```

Open `Assets/SmallWonders/Scenes/Laboratory.unity` and press Play. No PICO emulator, webcam or XR package is required.

## Controls

| Control | Effect |
|---|---|
| Inhabitant button | Select that inhabitant for inspection |
| Pause / resume | Freeze/resume activity ticks |
| Step | Pause and advance exactly one 250 ms tick |
| 1× / 4× / 16× | Accelerate activity, with no biological aging |
| Observe / inspect | Hide/show numerical inspector and developer injections |
| Seed + Reset from seed | Replace the disposable scenario; replay initial conditions |
| Agent / World / Trace | Inspect decisions, communal ledger/claims, or bounded events |
| Interrupt selected | Developer-only action cancellation / safe carried-item return |
| Force food shortage / Brief threat | Clearly marked adversarial developer fixtures |
| Export diagnostics | Write canonical text, latest 512 events and a replay trace to `%USERPROFILE%\AppData\LocalLow\SpaceProgram\Small Wonders Laboratory\LabExports` |

The observation view retains observable action labels and lab time controls. Giant interaction and the full C1 clean-play experience are deferred. No job assignment or forced acceptance exists. Inhabitants autonomously eat, rest, investigate, socialize, play, maintain, transport, build and make expeditions. Watch before intervening; the cap may be admired or repurposed into a communal dish/table.

Both sidebars scroll. At 720p, scroll the left sidebar to reach Export and the Agent/World/Trace tabs.

## Reproduce checks

The already-installed .NET SDK links the **same Core source** as Unity, with no NuGet test dependencies. Run from this project folder:

```powershell
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- b0
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- all
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- bench
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- trace
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- replay Evidence\replay-seed42.json
python Tools\ReportMetrics.py
```

`all` runs B01–B07 and writes JSON/CSV. A single ID such as `B05` runs only that group. `bench` records wall time, process CPU, allocation and diagnostic-state size for four/eight agents. `trace` produces representative autonomous events and a version-checked replay. Replay JSON also works with a lab export while its command history is complete (maximum 128 commands). Core/content mismatch fails explicitly. Exports are diagnostic replays, not production saves.

With the project open and stopped in Unity, use the official CLI, always pinned to this project:

```powershell
. ..\Enter-SpaceProgram.ps1
$project = (Get-Location).Path
unity command test run --project-path $project --mode editor --filter SmallWonders.Tests --async-tests true
unity command test status --project-path $project -- --detail full
unity command test run --project-path $project --mode playmode --filter LaboratoryAdapterControlsAndLayout --async-tests true
unity command test status --project-path $project -- --detail full
```

Poll status until completed before starting the next run. When the project is **closed**, Unity batch alternatives are:

```powershell
unity test $project --mode EditMode --output Evidence\editmode.xml --timeout 600
unity test $project --mode PlayMode --output Evidence\playmode.xml --timeout 600
```

The recorded results used the live Editor route. Do not close someone else's Editor or launch batch tests against a locked project.

To rebuild from the stopped Editor:

```powershell
unity command build run --project-path $project -- --target StandaloneWindows64 --output-path Builds/Desktop/SmallWonders.exe --options '["Development","DetailedBuildReport"]' --scenes '["Assets/SmallWonders/Scenes/Laboratory.unity"]' --confirm true
unity command build status --project-path $project
```

## Evidence and review

Read [implementation status](Docs/IMPLEMENTATION_STATUS.md), [technical choices and tuning](Docs/DECISIONS.md), [B0 checkpoint](Docs/B0_CHECKPOINT.md), and [measured soak charts](Evidence/soak-charts.html). Original design documents and the historical feasibility report are preserved in `Docs/Design`.

Owner review should consider whether the independent activity is interesting and the individuals are distinguishable. Numerical tests do not establish appeal. Purpose/leisure balance, the small content repertoire and placeholder readability are known review issues. B2 and all C/D/E work require the next authorization.
