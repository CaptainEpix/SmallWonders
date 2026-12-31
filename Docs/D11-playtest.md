# Watch the household move · December 31

In the private **Magic Wand / Small Wonders / D11 - Locomotion** folder, start with **01 - Household at 1x.mp4**. This is one uninterrupted 45-second Laboratory view. Look for the first turn, where people stop, and who is still while someone else is moving.

**02 - D10 and D11 - Pip and Moss.mp4** follows Pip for the first twelve seconds and Moss for the next twelve. D10 is on the left. Both use seed 42 with the same ticks, lenses and follow offsets. The camera follows the presented root on each side, so a difference in interpolation moves the ground differently. Watch the foot against a nearby floor detail. **03** slows Pip's first journey to half speed. **04** holds both wide cameras fixed. The movies are silent native renders at 30 samples per second, independent of recording throughput. They show movement, not a frame-rate benchmark.

## Windows

Extract **Small Wonders - D11 Windows.zip** into a new folder. Keep the accompanying files together. Run **SmallWonders.exe**. On the development PC the equivalent PowerShell command is

```powershell
Set-Location 'C:\Magic Wand\Projects\Small Wonders'
& '.\Builds\V03-B21-Win64-Review\SmallWonders.exe' -screen-fullscreen 0 -screen-width 1600 -screen-height 900
```

* Start at **1×**. Select a resident by name and choose **Follow selected resident**. Use **Change observation view** to return to the room. **Restart household** repeats the ordinary scenario.
* Try **Pause / resume** during a straight stretch, through a turn and just before a stop. **Step** advances one simulation tick. **4×** and **16×** are for finding activity, with increasingly sparse motion samples.
* **Compare appearances** keeps the [D10 inspection controls](D10-playtest.md). The isolated stage previews the original in-place clips. Return to the household for the fitted moving gait and activity poses. **Velunu / primitive** toggles the diagnostic figures.
* For [pointing](D07-playtest.md), use the wide view. Select a resident, then a referent with point mode on. The resident may give a sign or stay silent. Their choices remain independent.

## What to look for

Can you follow a supporting foot as the body moves over it? Does Pip read as purposefully brisk or hurried? Watch Moss's knees and hands at the stool. Look especially at the last half step, very short trips and corners. Occlusion, intersecting furniture, close passes and approximate grips remain possible. Compare stillness from across the room with the close view.

PICO emulator evidence and hardware limits are described in the [engineering record](D11-qualification.md). These materials are private development evidence. Owner review remains open.