# Gaze

**Owner:** Group 2 (Screens and Navigation) · Tasks: [semester1-tasks.md](../../../Docs/semester1-tasks.md), section 5

Select things by looking at them. This folder has the pointer (`GazePointer`), the thing you look at (`GazeTarget`), a scene action (`GazeTrigger`) and the chapter menu (`ChapterCard`, `ChapterMenu`, scene `01_Menu`).

## My plan

- Person 1: Christy (fade and load, `AppState`, welcome screen, credits). Her work is in `SceneFlow/`.
- Person 2: Rita (this folder).
- Session 2: select by looking: `GazePointer` and `GazeTarget`. **Done, not yet tested in the headset.**
- Session 3: `GazeTrigger` and the chapter menu (`01_Menu`). **Done in Play mode; touching a card is still to do.**

## What it does

The visitor selects an object by looking at it: a small dot shows where they look, a ring fills up over 2 seconds, and then the object's event fires. The chapter menu uses this to open a chapter. It also highlights the next chapter and opens it by itself after 10 seconds.

## The scripts

| Script | What it does |
|---|---|
| `GazePointer` | On the camera. Shoots a ray from the eyes, counts how long we look at a `GazeTarget`, fills the ring, and selects the target after 2 s. |
| `GazeTarget` | On any object you can select by looking. Has the `OnSelected` event. |
| `GazeTrigger` | A scene action: completes once when the object is looked at for 2 s. Same names as Group 4's actions: `OnCompleted`, `ShowHint()`, `ForceComplete()`. |
| `ChapterCard` | One chapter card of the menu: its chapter number, its first scene and its highlight. `Open()` opens the chapter. |
| `ChapterMenu` | On the menu. Highlights the next chapter and opens it after 10 s if nobody chooses. After chapter 4 it goes to the credits. |

## How to use it

### Select an object by looking

1. **The pointer (once per scene).** Under the camera rig's `CenterEyeAnchor`, add the `GazeReticle` canvas (World Space, Pos `0, 0, 1`, Scale `0.001`) with two Images: `Ring` (Knob sprite, Image Type **Filled**, Radial 360, Fill Amount `0`) and `Dot` below it. See `Gaze_Test.unity` for a working example.
2. Add the **Gaze Pointer** component to `CenterEyeAnchor` and drag `Ring` into its **Ring** field.
3. **Each selectable object:** make sure it has a **Collider** (cubes and planes have one already), then add the **Gaze Target** component.
4. In **Gaze Target → On Selected ()**, click **+** and choose what happens, like a button's On Click.
5. Optional: change **Select Time** (seconds, default 2) or **Max Distance** (metres, default 10) on Gaze Pointer.

### Use a scene action (GazeTrigger)

1. Add **Gaze Trigger** to the object (Gaze Target is added by itself).
2. In **On Completed ()**, connect what should happen, for example the Scene Director's `InteractionDone()`.
3. Optional: drag a small "eye" object into **Hint**. It is hidden at the start and shown by `ShowHint()`.
4. The Scene Director can call `ShowHint()` when the Timeline waits, and `ForceComplete()` after 20 seconds.

### Make or change the chapter menu (`01_Menu`)

1. Under a `Menu` object, make 4 cards (thin cubes with a Box Collider and a text). Each card needs **Gaze Target** and **Chapter Card**.
2. On each **Chapter Card**: set **Chapter Number** (1 to 4) and **First Scene** (the exact scene name).
3. On each card's **Gaze Target → On Selected ()**: drag the card in and choose **ChapterCard → Open ()**.
4. Give each card a `Highlight` child (a slightly bigger cube behind it, without a collider) and drag it into **Highlight**.
5. Add **Chapter Menu** to `Menu` and drag the 4 cards into **Cards**, in order.
6. The menu scene also needs the camera rig with the `GazeReticle` (copy it from `Gaze_Test.unity`).

## Test checklist (Group 2)

Test scenes: `Gaze_Test.unity` and `Scenes/Main/01_Menu.unity`. Press Play and keep the Unity window focused (the Meta rig pauses when it loses focus).

- [x] A quick glance at an object doesn't select it. Looking for 2 seconds does (`Selected: ...` in the Console).
- [x] Looking away resets the ring.
- [x] `GazeTrigger` completes once, and again looking does nothing. `Force Complete` works.
- [x] In `01_Menu` only the next chapter has a highlight, and it opens by itself after 10 s.
- [x] Looking at a card for 2 s opens that chapter and stops the 10-second timer.
- [ ] Touching a card with a finger opens it (not done yet).
- [ ] All of the above in the headset (not done yet).
- [ ] Each card opens the right chapter scene (the chapter scenes don't exist yet).

## Known problems

- **Not tested in the headset yet**: only in Play mode in the Editor.
- **Touch on the menu cards is not done yet.** Only gaze works.
- **The cards' First Scene is empty**, because the chapter scenes are not made yet. Choosing a card shows a warning in the Console and loads nothing.
- **Stand-ins for Christy's work.** `ChapterCard` and `ChapterMenu` load scenes with `SceneManager.LoadScene` (no fade), and don't set `AppState.CurrentChapter`. Each place is marked `// TODO`. Replace them with `SceneFlow.GoTo(...)` and `AppState.CurrentChapter = ...` once her work is merged.
- **The ring fills like a pie**, because it uses Unity's built-in round `Knob` sprite. A real ring image can replace it later; only the Source Image needs changing.
- **The pointer is 1 m in front of the eyes**, so an object closer than 1 m covers the dot.
- **The reticle must be in every scene.** The camera is inside Group 1's `[VR Rig]` prefab, so the reticle should become a prefab that Group 1 adds to the rig. Not decided yet.
- **Only objects with a Collider can be selected.** UI buttons have no Collider.
- **The chapter years** on the cards (1828 to 1851, 1851 to 1875, 1875 to 1898, 1898 to today) come from the scene list in the development plan. They are waiting for the instructor to confirm them.
- **`ChapterCard.lastOpened`** is remembered only while the app runs. After a restart, the menu starts again at chapter 1.
