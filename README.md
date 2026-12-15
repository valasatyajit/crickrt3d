# Cricket 3D — Unity 6.3 project

**Team:** Rahul (project lead/assets/testing), Satu (Unity integration/builds), ChatGPT (technical plans/scripts/reviews).

## Project location
The actual Unity project is inside `Cricket-3D-Starter/` (not at repository root).
Open that subfolder in Unity Hub using **Unity 6.3 LTS (6000.3.x)**. Built-in Render Pipeline is the current starter configuration; no URP migration has been made.

## Current status (14 Dec 2026)
- Uploaded: organized cricket GLB assets, automatic prototype scene setup, prototype test scripts.
- NOT verified: clean compilation in Unity 6.3, glTFast GLB import, scene generation, physics behavior, Android build.
- Physics Engine V1 scripts are included in the draft integration PR, pending Unity compilation and Play tests.
- `CricketGameManager.cs` originally lacked `MeterSystem` and `BallController`; the draft integration PR adds both but still requires compilation testing.
- `CricketAutoSetup.cs` expects imported GLBs to be GameObjects. Install a Unity 6.3-compatible **glTFast** package before running the editor menu.
- Do not run `Tools > Cricket 3D > Build Prototype` until the Console has **zero C# compilation errors**.

## Collaboration
1. Rahul checks tasks and adds models or design assets using a dedicated branch/PR.
2. ChatGPT reviews and proposes code or documentation changes in branches/PRs; never assume code is tested merely because it was uploaded.
3. Satu fetches/pulls approved changes, imports assets, runs Unity tests, and shares Console logs or screenshots.
4. After successful Unity import, Satu commits generated `.meta` files, `Packages/packages-lock.json` when generated, and appropriate `ProjectSettings` files.
5. Never commit `Library/`, `Temp/`, `Logs/`, `Obj/`, build output or local IDE caches.

## Near-term acceptance checklist
- [ ] Exact Unity Editor version confirmed on Satu's Mac.
- [ ] Project opens with 0 compilation errors.
- [ ] Compile the newly added `MeterSystem` and `BallController` classes.
- [ ] Upload the THREE updated Stadium GLBs on the draft branch before merging; verify correct scale/materials.
- [ ] Automated cricket scene builds and saves.
- [ ] Ball bowls/bounces in a repeatable Play test.
- [ ] First Android APK runs on a test device.

See `docs/REPOSITORY_AUDIT.md` and `docs/ROADMAP.md` for tracked development planning.
