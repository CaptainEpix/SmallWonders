# Pointing in the PICO Laboratory

Use this page first. The [desktop instructions](D07-playtest.md) and the D07 player are unchanged. On this PC the checkout moved, so the Windows executable is now `C:\Magic Wand\Projects\Small Wonders\Builds\C01g-B21-Desktop\SmallWonders.exe`.

## On this development PC

In PowerShell, use the project environment and the installed OS 6 emulator. If already running, skip start. Check that the selected serial belongs to the intended AVD. If Windows has reserved a port, use a free supported emulator port and its reported serial in every command. Leave Windows reservations alone.

```powershell
Set-Location 'C:\Magic Wand\Projects\Small Wonders'
. 'C:\GameDev\SpaceProjectPICO\SpaceProgram\Enter-SpaceProgram.ps1'
$em = "$env:PICO_HOME/6.3/emulator"
$env:AEMU_TEST_SERVER_UI_CONTROL = '1'
pico-cli emulator start --avd SpaceProgramCupToss_OS6 --location "$em" --format json
$id = 'emulator-5554'
pico-cli emulator status --adb-device $id --format json
$pkg = 'com.spaceprogram.smallwonders.c02a'
& "$em/system-images/platform-tools/adb.exe" -s $id install -r '.\Builds\PicoB21-C02a\SmallWonders-5.apk'
pico-cli app launch $pkg --device $id
```

Wait for startup checks and the household. If asked about hand tracking, read PICO's notice and choose Allow only if you agree. The owner has enabled it for this installation. No webcam or raw camera feed is needed for these simulations. If you decline, use the controller profile below. Keep the initial bedroom viewpoint for the example. The app uses a floor-relative camera. Moving the emulator camera can change both its position and rotation.

## Reproducible emulator trial

Use one running PICO emulator. These tools operate its active input server. Run the following setup with the app open, then completely close and relaunch the app to reset at tick 2. A normal foreground switch resumes the existing session. Confirm the initial camera position and that no dialog is open before sending input.

```powershell
pico-cli emulator input mode eye_hand
.\Tools\Set-C02aObservation.ps1 -Paused -AdvanceTo 2
```

On the qualified installation the last profile already starts at tick 2. If the app just launched with that profile, skip the extra restart. After startup, run the following. Watch the previews, then the scene as it advances. The first script uses PICO's simulated right hand for 3.6 seconds. It moves in viewport coordinates, so a changed view can miss. There are no commands or expected reactions in the script.

```powershell
.\Tools\Invoke-C02aHand.ps1
.\Tools\Set-C02aObservation.ps1 -Paused -AdvanceTo 11
```

For another trial reset to tick 2 and try `-ResidentX .459`, `.479` or `.420` on the hand script. Change `-ResidentY`, `-ObjectX` and `-ObjectY` to aim elsewhere. Host delivery alone cannot confirm a successful interaction. Use the on-screen preview before consulting the trace.

For the controller alternative switch to `pico-cli emulator input mode controller_right`. Add `-Controller` to **every** observation command, reset as above and replace the hand script with `.\Tools\Invoke-C02aPoint.ps1`. This uses two stationary simulated trigger holds. To return to hand input select eye_hand and apply an observation profile without -Controller.

## Try it

For manual input with tracked joints, look through the centre of your open right palm at a resident. Use the cyan cursor and preview name. Hold still, pinch thumb and index for about half a second, then reopen over the same resident. A yellow ring marks the selection. Move the open hand smoothly to an object. Check the preview, pinch and reopen again within 12 seconds. Rest the hand or let tracking end. For the controller use its ray and trigger instead of the palm and pinch. Watch the household. If interrupted, reopen and start with the resident again.

Record what you thought happened before using inspection. Were you pointing where you thought you were? Could you identify the source of each sign when residents were close? Note the time, any missed gestures and whether a quiet interval felt plausible. The [desktop questionnaire](D07-playtest.md) also applies.

## Control the study

Run one command at a time in the same PowerShell. Each replaces the previous observation profile and clears any unfinished gesture. The simulation continues from its current tick. Wait a second between profile changes.

```powershell
.\Tools\Set-C02aObservation.ps1 -Paused
.\Tools\Set-C02aObservation.ps1 -Paused -Inspect
.\Tools\Set-C02aObservation.ps1
.\Tools\Set-C02aObservation.ps1 -Speed 2
```

While paused you can submit a point. It waits for the next tick. Use `-Paused -AdvanceTo 11` to run forward to a specific absolute tick (maximum 6000). It cannot rewind. To reset, close the app completely and launch again. A fresh process starts seed 42 and keeps the last observation profile. For the repeatable setup, set `-Paused -AdvanceTo 2` before restarting. To return to ordinary time, run the script without switches.

## Save a session

Wait at least four seconds after the last point has processed, pause and wait another four seconds. Copy files before restarting. Pick a new destination each time.

```powershell
$session = "Evidence/Raw/Pico-$(Get-Date -Format yyyyMMdd-HHmmss)"
pico-cli files pull "/sdcard/Android/data/$pkg/files/B21" $session --device $id --format json
```

The physical headset and hand ergonomics await a separate trial. Keep runtime.json, events.jsonl, state.txt and live-replay.json together. Check replayAvailable and matching ticks. If a point is waiting, resume briefly and export again. Use fewer than 129 submissions for a complete replay.
