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

## Gate B accepted · December 20, 2026

Production on main uses B2 identity and learning with corrected B2.1 OpenIdle. See the [final report](Docs/Gate-B.md), [retained player instructions](Docs/B2.1-results.md), [Unity operations](Docs/Unity-operations.md) and [Milestone C proposal](Docs/Milestone-C.md). C1 began on December 21 with [SW-C01a](Docs/Milestone-C.md#c1-progress), a read-only diagnostic food-need cue, followed on December 22 by SW-C01b, the first player command: pointing at a habitat object for an intended resident, recorded but not yet perceived or answered. On December 23, SW-C01c added resident perception: Core decides, deterministically and with a reason, whether that resident noticed the point, which still implies no understanding or response. On December 24, SW-C01d added interpretation: a resident who noticed a point reads it from their own activity, needs, drives, knowledge and memories, and may find it ambiguous or unclear. They never receive the player's meaning, and nothing acts on the reading yet. On December 25, SW-C01e added willingness: a resident who thinks a use is suggested is privately inclined, disinclined or undecided, for their own reasons and under no obligation. Nobody shows or acts on it yet. On December 26, SW-C01f stopped treating leisure as being busy, and added a communicated response: the resident may show a small sign (acknowledgment, interest, uncertainty, declining or disengaging) or deliberately show nothing, which need not match what they privately feel. It is a sign only; nobody acts on it. Daily slices continue only as assigned. The original B2 launchers and build instructions below are historical. Preserve qualified build directories.

### January 1 · SW-V04

[Watch their faces](Docs/D12-playtest.md). Residents now look at one another and at what they are doing, blink, show restrained expressions and answer a point with their bodies. [What was recovered, how attention works, results and limits](Docs/D12-qualification.md). Owner review and physical headset checks remain open.

### December 31 · SW-V03

[Watch the household move](Docs/D11-playtest.md). The Windows and PICO players share fitted strides, smoother turns and seated contact. [Matched D10 comparison, replay results and limits](Docs/D11-qualification.md). Owner review and physical headset checks remain open.

### December 30 · SW-V02

[Compare the residents in the Windows Laboratory](Docs/D10-playtest.md). Each ID has a stable appearance in both players. The [engineering record](Docs/D10-qualification.md) covers private staging, reference geometry, provisional visual studies and acceptance limits.

### December 29 · SW-V01

[Observe the adult Velunu in the Windows Laboratory](Docs/D09-playtest.md). Both players use the same autonomous household. The [engineering record and private art import](Docs/D09-qualification.md) explain why an unstaged clone displays the diagnostic figures. Owner review is pending.

### December 28 · SW-C02a

[Try native pointing in the PICO emulator](Docs/D08-playtest.md) or use the retained [Windows playtest](Docs/D07-playtest.md). The native Laboratory shares the D07 communication pipeline. [Engineering results and limits](Docs/D08-qualification.md). Human playtesting remains open.

### December 27 · SW-C01g

[Start the owner playtest](Docs/D07-playtest.md) before consulting the [technical results](Docs/D07-qualification.md). The Windows Laboratory adds two clean observation starting points. Private willingness now distinguishes ordinary follow-ups from plans backed by current needs or sponsorship, provisionally. No sign directs behavior. Human acceptance remains pending.

### Engineering agents

Read [Unity operations](Docs/Unity-operations.md) and its [standing policy](Docs/Small_Wonders_Unity_Engineering_Operational_Addendum.md) before work. Use project-scoped tools, verify the correct Editor and keep one writer. Protect unsaved changes and verify actual console, artifact and replay results. Keep research policy selection and instrumentation outside players. Never let presentation drive simulation. Use existing authorized assets first. Verify rights, AI restrictions and zero cost before any approved acquisition, dry-run and stage privately, preserve provenance and defer uncertain terms. Require explicit approval for expenditure or new terms. Gate B is accepted. Wait for a separate C assignment.

## B2 reference

The [B2 handoff](Docs/B2-results.md) covers the settlement, verification and open issues. Run the local builds with `./Open-Laboratory.ps1` or `./Open-SpatialSettlement.ps1`. Both accept `-ReferenceB11` for comparison.

- **Autonomous simulation.** Four inhabitants with distinct temperaments live in one shared settlement. They eat, rest, explore, socialize, play, gather and carry materials, go on expeditions and build together. They also practise crafts, decorate, tidy their beds, relax in company or sit quietly alone. Everything they do is their own decision.
- **Mixed-reality placement.** The settlement sits on a real surface seen through passthrough. Its position, rotation and scale are set by manual calibration (the default is a footprint of about 1.4 × 1.0 m, with inhabitants about 9 cm tall). The app doesn't detect surfaces or anchor them yet.
- **Deterministic core.** The simulation is engine-independent C# that steps in fixed 250 ms ticks. Given the same seed and commands, it produces the same state on the headset as off it. On every launch, the app replays its built-in checks against known results before it starts the live settlement.
- **Readable, early visuals.** Inhabitants are simple jointed figures whose poses follow what they're really doing: walking, sleeping, eating, carrying, crafting or building. Their home is made from oversized household objects, such as matchbox beds, thread-spool stools and cardboard shelters. Materials and animation aren't final. Name labels, a footprint frame and diagnostics are available as overlays and are off by default.
- **Observation only.** You can watch the settlement but not interact with it yet. Practice, observations and conversations shape individual skills, preferences, expectations and bonds within a session. Inspect an inhabitant in the desktop lab to see these changes. Player interaction, production saves and offline time remain deferred.

The client has been verified in the PICO emulator, but not yet on a physical headset.

## Technology

| | |
|---|---|
| Engine | Unity 6000.6.12f1, Universal Render Pipeline |
| PICO SDK | PICO XR 6.3.2 and SpatialAdapter 6.3.0, pinned to SDK commit `a4010e7` |
| XR | XR Management 4.6.1, XR Interaction Toolkit 3.6.1, XR Hands 1.7.3 |
| Android | ARM64, IL2CPP, OpenGL ES 3, API 29 minimum and API 36 target |
| Package ID | `com.spaceprogram.smallwonders.b2` (version 0.3.0) |

## Project layout

| Path | Contents |
|---|---|
| `Assets/SmallWonders/Core` | Engine-independent behavioural simulation |
| `Assets/SmallWonders/Content` | Authored action and affordance data |
| `Assets/SmallWonders/Presentation` | Household objects, jointed figures and poses, drawn from simulation state |
| `Assets/SmallWonders/Spatial` | PICO runtime: simulation host, settlement presenter, habitat calibration, XR settings |
| `Assets/SmallWonders/Spatial/Editor` | Android build configuration and build methods |
| `Assets/SmallWonders/Scenes/PicoSettlement.unity` | The PICO scene |
| `Headless` | .NET runner for the same core source: behaviour checks and replay verification |
| `Docs/Design` | Game design and behavioural simulation design documents |

## Building for PICO

1. Open the project in Unity 6000.6.12f1 with Android build support installed.
2. Close the Editor and build with the Unity CLI. The build method configures the PICO XR loader, passthrough and the Android player settings, then builds `PicoSettlement.unity`. Keep `B2` in the output path, because the method rejects paths without it.

   ```powershell
   unity build . --target Android --execute-method SmallWonders.Spatial.Editor.B2Build.BuildAndroid --output Builds/PicoB2/SmallWonders-B2.apk --android-export-type apk
   ```
3. Install the APK on a PICO device or the PICO emulator and launch `com.spaceprogram.smallwonders.b2`. If it asks for hand-tracking permission, you can decline: the app doesn't use hand input yet.

> The project depends on a locally patched copy of the SpatialAdapter package for Unity 6.6 compatibility. Because that copy contains vendor binaries, it isn't committed. A fresh clone resolves the upstream package from `Packages/manifest.json` instead, so it may need the same compatibility fixes before it compiles.

Inside the app, the settlement's placement, scale, speed (1–16×) and overlays come from a calibration file in the app's external files directory. The app reads that file while it runs, and changing it doesn't reset the simulation.

To run the simulation checks without Unity, using only the .NET SDK:

```powershell
dotnet run --project Headless\SmallWonders.Headless.csproj -c Release -- all
dotnet run --project Headless -c Release -- b2
```

See [Unity engineering operations](Docs/Unity-operations.md) for the canonical Editor, agent configuration and asset policy.
