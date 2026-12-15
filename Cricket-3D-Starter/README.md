# Cricket 3D — Unity 6.3 LTS Starter

Open **this exact folder** (`Cricket-3D-Starter/`) with Unity Hub using Unity **6.3 LTS** (6000.3.x). Do not open repository root as the project.

## Quick setup on Satu's Mac
1. Pull the draft integration branch after Rahul commits the three new Stadium GLBs.
2. Ensure installed Unity Editor matches `ProjectSettings/ProjectVersion.txt`; current PR baseline is `6000.3.0f1` and should be adjusted if Satu has a different 6000.3.x patch.
3. Open this folder in Unity Hub. Package Manager resolves **glTFast 6.20.0** and **uGUI 2.0.0** from `Packages/manifest.json`.
4. Wait for reimport. Fix **all red Console compilation errors** first.
5. From Unity Editor menu use **Tools > Cricket 3D > Build Prototype**. Confirm that pitch, field, new 12-module stadium, wickets, ball, and camera appear.
6. Save the scene. Press Play and use **Bowl / Reset**.
7. For physics test scene use **Tools > Cricket 3D > Build Physics Test**, then Play and try pace/spin buttons.
8. Commit generated Unity `.meta` files, relevant `ProjectSettings`, saved scene and `Packages/packages-lock.json` to Git. Do not commit `Library`, `Temp`, or `Logs`.

## Current scope / limitations
- Current rendering is **Built-in** (not URP).
- Stadium GLB new geometry import and physics have **not** been tested on the Mac yet.
- Physics/bowling code is an educational prototype, **not** a finished cricket game.
- The integrated legacy `CricketGameManager` needs scene references in the Inspector before use; without references, the code now warns instead of proceeding.
- The three updated Stadium GLB files must be uploaded to the draft integration branch before merging. Metadata and checksums were updated ahead of those binary files.

See repository root `docs/STADIUM_UPDATE.md`, `docs/REPOSITORY_AUDIT.md`, and `docs/ROADMAP.md` for details.
