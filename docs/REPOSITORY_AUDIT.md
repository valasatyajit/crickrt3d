# Repository audit — 15 December 2026

## Verified GitHub observations
- Repository: `valasatyajit/crickrt3d`; default branch: `main`.
- Actual Unity project folder: `Cricket-3D-Starter/`.
- Existing committed project-version file on `main` says `6000.7.0f1`, while Satu's actual installed Unity version is in the **6.3** series.
- Starter manifest currently declares only `com.unity.modules.physics` and `com.unity.modules.inputlegacy`.
- The uploaded GLBs are located in `Assets/Models/`, including Bat, Balls, Stumps, Bails, Pitch, Outfield, Boundary, Stadium.
- `Assets/Editor/CricketAutoSetup.cs` relies on GLB importer assets being Unity GameObjects.
- `Assets/Scripts/CricketGameManager.cs` references `MeterSystem` and `BallController`, but these class files were not present in the repository tree during this review.
- Physics Engine V1 package was discussed in chat but its 9 scripts are not in the repository tree.
- `CricketStarter.cs` auto-creates primitive demo scenery in scenes without prototype script, which can surprise the team: check desired behavior before release.
- Currently no `.meta` files or saved `.unity` scene are tracked. Unity can regenerate metadata, but references must be committed consistently after importing.

## Integration risks and next decisions
1. **Blocking — compile:** Restore/create `MeterSystem` and `BallController` or isolate the older GameManager prototype script, then confirm Console is clean.
2. **Blocking — package:** Install and validate glTFast for Unity 6.3; inspect import errors before building a scene.
3. **Version alignment:** **This documentation PR does not change `ProjectVersion.txt`.** Satu should confirm the exact installed Unity 6.3 patch version, then update the project setting in a separate, reviewed change. Do not guess the patch version.
4. **Scenes:** Test automated editor scene creation on a disposable scene; it has not been verified in the Unity Editor.
5. **Physics:** Add/verify scripts in a separate PR with explicit compilation & gameplay test results.
6. **Git hygiene:** Add Unity `.gitignore`, commit imported `.meta` and relevant project settings, and use Git LFS if assets start exceeding convenient Git history sizes.
7. **Safety:** Preserve `main` until Satu verifies a usable build. No model files are changed in this PR.

## Test checklist (Satu)
- [ ] Confirm exact `6000.3.x` editor build.
- [ ] Fresh clone and open `Cricket-3D-Starter` in Unity Hub.
- [ ] Capture Console errors and resolve missing symbols.
- [ ] Confirm glTFast import with one ball and the stadium model.
- [ ] Check GLB scale, materials, collision boundaries, camera and LODs.
- [ ] Run `Tools > Cricket 3D > Build Prototype`, save generated scene.
- [ ] Test ball movement and collision in Play Mode.
- [ ] Commit required generated `.meta` and `ProjectSettings` changes.
