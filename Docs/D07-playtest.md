# Small Wonders · First observation

Allow about ten minutes. Start with this page only. Keep a few lines of notes. The point is to find out what you see before anyone explains it.

## Launch on the development PC

Open `C:\GameDev\SpaceProjectPICO\SpaceProgram\SmallWonders\Builds\C01g-B21-Desktop\SmallWonders.exe`. Leave its data folder beside it. Each launch runs two local checks. Use a wide window, ideally 1600 × 900. The standalone player starts in clean observation. Close the window to exit. No progress is saved.

If using the Editor, open the SmallWonders project with Unity 6000.6.12f1, open `Assets/SmallWonders/Scenes/Laboratory.unity`, press Play, focus Game and click **Observe / inspect** once to hide the right panel. Use **Restart household** in the left panel.

## First visit

* Let the household run at **1×** for a minute. Use the mouse wheel over the left panel to reach controls. **Change observation view** cycles through three angles or distances.
* Left-click **Point at an object**. Left-click a resident or their name, then left-click the center of a household object. Check the selected name and target. Try another resident and another object. The button toggles pointing off again.
* **Pause / resume** freezes or runs time. **Step** pauses and moves one tick. While paused, a point waits for the next tick. **1×**, **4×** and **16×** change speed. Return to 1× for observations.
* Repeat one gesture. Try pointing for neighbors close together. Write what you think each meant, if anything, and how certain you are. Note the seed and tick at the bottom. Keep the right panel hidden.

## Repeatable second visit

Scroll down the left panel in clean mode and click **Pointing study**. This resets to seed 42 at tick 2, paused, with pointing enabled. It clears previous gestures. Export first if you want to keep them.

1. Select Pip on the left. Left-click the right-hand pale round stool by the beds in the starting view. Use the same stool for Tern, Moss, then Wren, selecting each name first. Stay paused through all four. If you miss, click **Pointing study** to begin again.
2. Press **Step** once. Look around, then step to tick 11. Note what you see and which resident it seems to belong to. Resume at 1×. Run the study again with one person at a time if useful.
3. Try a repeat for the same person, stepping once between clicks. Try another view. **Restart household** always returns to the running seed 42 household at 1×.

## Record before inspecting

For each encounter jot down *tick · person · object · what I saw · what I thought it meant · confidence*. Mark a miss or anything you could not tell. Rate each question from 1 to 5 and add one example. Skip anything you did not see.

1. How easy was it to aim at the person and object you intended? Did the clicks work reliably?
2. How clear was it whether someone noticed?
3. How easy was it to tell different reactions apart? Which looked alike?
4. Did individuals feel different from one another?
5. If nothing followed, did that seem natural or did the interaction feel broken?
6. How did timing feel, from too immediate through comfortable to too delayed? Did anything vanish too soon?
7. Did repeating a gesture make sense?
8. How easy was it to tell neighbors’ reactions apart?
9. Did you feel you were communicating with independent inhabitants or giving orders?

## Preserve and compare

Pause after your last input has processed. Click **Export diagnostics** in the left panel. In File Explorer paste `%USERPROFILE%\AppData\LocalLow\SpaceProgram\Small Wonders Laboratory\B21\LabExports`. Keep the matching seed and tick files together. They contain state, recent events and, while the full command history is retained, replay JSON. Copy them to a fresh folder before exporting the same seed and tick again. Keep them closed until your notes are complete.

Now use **Observe / inspect** to reveal the right panel. Select a name, scroll the resident inspector to the player points, or use **World** for the latest group. **Trace** shows the export message. Compare what you wrote to the records. Avoid the scenario injection buttons during this comparison. The same toggle returns to clean observation. Please return the notes, any surprising ticks and the files you chose to keep.
