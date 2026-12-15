# Repository audit — 15 December 2026

## Verified GitHub observations
- Repository: `valasatyajit/crickrt3d`; default branch: `main`.
- Actual Unity project folder: `Cricket-3D-Starter/`.
- The default branch `main` originally declared `6000.7.0f1`. This draft PR changes `ProjectVersion.txt` to the valid Unity 6.3 baseline `6000.3.0f1`; Satu must verify his installed Unity 6.3 patch version before merging.
- This PR updates the manifest with glTFast `6.20.0` and Unity UI `2.0.0` alongside physics/inputlegacy.
- The uploaded GLBs are located in `Assets/Models/`, including Bat, Balls, Stumps, Bails, Pitch, Outfield, Boundary, Stadium.
- `Assets/Editor/CricketAutoSetup.cs` relies on GLB importer assets being Unity GameObjects.
- `Assets/Scripts/CricketGameManager.cs` originally referenced missing `MeterSystem` and `BallController`; this PR adds both classes and defensive reference checks, pending Unity compilation.
- Physics Engine V1 (8 runtime C# files + Editor setup script) has now been committed to this draft branch, pending compilation and testing.
- `CricketStarter.cs` auto-creates primitive demo scenery in scenes without prototype script, which can surprise the team: check desired behavior before release.
- Currently no `.meta` files or saved `.unity` scene are tracked. Unity can regenerate metadata, but references must be committed consistently after importing.

## Integration risks and next decisions
1. **Compile check:** Missing class files now added; Satu must confirm Unity Console has zero errors.
2. **Package check:** glTFast is now listed in the manifest; Satu must verify package resolution and GLB import.
3. **Version alignment:** This PR uses known released baseline `6000.3.0f1`. Satu must check installed exact 6000.3.x and update `ProjectVersion.txt` to match if necessary.
4. **Scenes:** Test automated editor scene creation on a disposable scene; it has not been verified in the Unity Editor.
5. **Physics:** V1 script files are now staged in this PR; require compilation and gameplay test results.
6. **Git hygiene:** Add Unity `.gitignore`, commit imported `.meta` and relevant project settings, and use Git LFS if assets start exceeding convenient Git history sizes.
7. **Safety:** Preserve `main` until Satu verifies a usable build. New Stadium *metadata* updated, but the three new GLB binary uploads are still pending and MUST be completed before merging, otherwise metadata and geometry will mismatch.

## Test checklist (Satu)
- [ ] Confirm exact `6000.3.x` editor build and sync ProjectVersion.
- [ ] Fresh clone and open `Cricket-3D-Starter` in Unity Hub.
- [ ] Capture Console errors and resolve missing symbols.
- [ ] Replace all THREE Stadium GLBs using the prepared upload ZIP, then confirm glTFast import with one ball and the stadium model.
- [ ] Check GLB scale, materials, collision boundaries, camera and LODs.
- [ ] Run `Tools > Cricket 3D > Build Prototype`, save generated scene.
- [ ] Test ball movement and collision in Play Mode.
- [ ] Commit required generated `.meta` and `ProjectSettings` changes.
