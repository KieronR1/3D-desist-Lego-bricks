# How to open and test the Group 1 project

1. Clone the repo with GitHub Desktop (or pull the latest `main`).
2. Unity Hub → **Add → Add project from disk** → select this folder (`Group1_CW1_UnityProject_PortalPuzzle`).
   If Hub asks which Unity version to use, pick the group's agreed version.
3. First open takes a few minutes: Unity creates `Library/`, `ProjectSettings/` and `Packages/`.
   Red errors about `UnityEngine.InputSystem` are expected at this point.
4. Menu **Group 1 → 1. Install Input System**. If Unity asks to enable the new input backends, click **Yes** and let it restart.
5. Menu **Group 1 → 2. Build Test Level**. This creates `Assets/Scenes/Group1_TestLevel.unity` with a room,
   the player (FirstPersonController), Sam's props and Josh's Lego figure.
6. Press **Play**. WASD to move, Shift to sprint, Space to jump, Esc to free the mouse, click to lock it again.
7. Commit `ProjectSettings/`, `Packages/`, the new scene and all the new `.meta` files, then push.
   After that, everyone pulls and the project opens with no setup.

The test level is a starting point to check everything loads. Build the real puzzle level from it.
The older scenes (`Task 5`, `Lego Figures`) reference assets that were never uploaded, so they will show missing objects.
