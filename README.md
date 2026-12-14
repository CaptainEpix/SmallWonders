# Small Wonders

A mixed-reality life simulation for PICO headsets. A family of tiny people has moved into your home: you see them through passthrough on a table or a bed. You watch their independent lives, earn their trust and find out how a small civilization grows out of ordinary household objects.

The inhabitants aren't pets, subjects or employees. They choose what to do, organize their own communal work and form opinions about the giant who shares their room. You're a neighbour in their world, not its manager.

## End goal

The finished prototype should show that a few tiny people can live recognizable, independent lives in your real space, and that you'll want to come back to them. It's built around these ideas:

- **Autonomy.** Inhabitants pick their own actions from their needs, personalities and circumstances. There are no orders, assigned jobs or quests.
- **Individuality.** Personality shows in visible behaviour, not just in hidden numbers.
- **Physicality.** You interact through your hands: offering gifts, moving objects, presenting an open hand, and picking inhabitants up and carrying them. You can never cause them real harm.
- **Reciprocity.** Inhabitants have opinions about you. They start encounters, set boundaries and can refuse you.
- **Communication.** At first they speak an original, invented language and use gestures. You build mutual understanding through repeated encounters rather than unlocking it.
- **Household ingenuity.** They scavenge, repurpose oversized everyday objects and discover a handful of constructions.
- **Continuity.** Time passes while you're away. Experiences shape future choices, and generations succeed one another without tragedy or collapse.
- **No win or lose condition.** Their ambitions come from the inhabitants themselves.

Everything runs locally on the headset, with no network dependency and no runtime AI services.

## Current state

The PICO client runs a working early build of the settlement:

- **Autonomous simulation.** Four inhabitants with distinct temperaments live in one shared settlement. They eat, rest, explore, socialize, play, gather and carry materials, maintain things, go on expeditions and build together. Everything they do is their own decision.
- **Mixed-reality placement.** The settlement sits on a real surface seen through passthrough. Its position, rotation and scale are set by manual calibration (the default is a footprint of about 1.4 × 1.0 m, with inhabitants about 9 cm tall). The app doesn't detect surfaces or anchor them yet.
- **Deterministic core.** The simulation is engine-independent C# that steps in fixed 250 ms ticks. Given the same seed and commands, it produces the same state on the headset as off it. On every launch, the app replays its built-in checks against known results before it starts the live settlement.
- **Placeholder presentation.** Inhabitants and objects are primitive shapes, with optional name labels and a footprint frame.
- **Observation only.** You can watch the settlement but not interact with it yet. Hand interaction, communication, learning, relationships, saving and offline time aren't implemented.

The client has been verified in the PICO emulator, but not yet on a physical headset.

## Technology

| | |
|---|---|
| Engine | Unity 6000.6.12f1, Universal Render Pipeline |
| PICO SDK | PICO XR 6.3.2 and SpatialAdapter 6.3.0, pinned to SDK commit `a4010e7` |
| XR | XR Management 4.6.1, XR Interaction Toolkit 3.6.1, XR Hands 1.7.3 |
| Android | ARM64, IL2CPP, OpenGL ES 3, API 29 minimum and API 36 target |
| Package ID | `com.spaceprogram.smallwonders` |

## Project layout

| Path | Contents |
|---|---|
| `Assets/SmallWonders/Core` | Engine-independent behavioural simulation |
| `Assets/SmallWonders/Content` | Authored action and affordance data |
| `Assets/SmallWonders/Spatial` | PICO runtime: simulation host, settlement presenter, habitat calibration, XR settings |
| `Assets/SmallWonders/Spatial/Editor` | Android build configuration (`SettlementBuild`) |
| `Assets/SmallWonders/Scenes/PicoSettlement.unity` | The PICO scene |
| `Headless` | .NET runner for the same core source: behaviour checks and replay verification |
| `Docs/Design` | Game design and behavioural simulation design documents |

## Building for PICO

1. Open the project in Unity 6000.6.12f1 with Android build support installed.
2. Build with `SmallWonders.Spatial.Editor.SettlementBuild.BuildAndroid`. The method configures the PICO XR loader, passthrough and the Android player settings, then builds `PicoSettlement.unity` to the path passed as `-buildOutput` (it must end in `.apk`).
3. Install the APK on a PICO device or the PICO emulator and launch `com.spaceprogram.smallwonders`.

> The project depends on a locally patched copy of the SpatialAdapter package for Unity 6.6 compatibility. Because that copy contains vendor binaries, it isn't committed. A fresh clone resolves the upstream package from `Packages/manifest.json` instead, so it may need the same compatibility fixes before it compiles.

Inside the app, the settlement's placement, scale, speed (1–16×) and overlays come from a calibration file in the app's external files directory. The app reads that file while it runs, and changing it doesn't reset the simulation.

To run the simulation checks without Unity, using only the .NET SDK:

```powershell
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- all
```
