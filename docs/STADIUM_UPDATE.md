# New stadium GLB replacement — upload required

**Status:** Metadata and LOD transition script updated in this PR; **3 new GLB binaries NOT YET UPLOADED**.

Rahul supplied validated new stadium assets:
- `Cricket_Stadium_Section.glb` — 2,404,700 bytes, 11,304 triangles (LOD0).
- `Cricket_Stadium_Section_LOD1.glb` — 1,320,072 bytes, 3,084 triangles.
- `Cricket_Stadium_Section_LOD2.glb` — 304,388 bytes, 302 triangles.

The new metadata is committed at `Assets/Models/Stadium/Cricket_Stadium_Section_Metadata.json` (capital **M**). Don't create another lowercase `_metadata.json` file on macOS.

## Required action by Rahul
1. Download `Cricket3D_New_Stadium_GitHub_Upload.zip` from the ChatGPT conversation and **extract it**. Do not upload the ZIP itself.
2. In GitHub choose branch **`chore/unity-6-3-repo-audit`**.
3. Go to `Cricket-3D-Starter/Assets/Models/Stadium/` and upload the three extracted .glb files, replacing the matching filenames.
4. Commit changes. Do not remove existing preview images, editor helpers, READMEs, and checksum reports without revising them.
5. Satu pulls the branch and confirms imports/assembly in Unity.

## Validation
- Each uploaded file was checked to be a structurally readable glTF 2.0 binary container with exact self-reported byte length.
- Byte lengths match the supplied new metadata.
- Geometry and texture appearance need Unity testing; passing the container checks is not proof of visuals/performance.
- Stadium is 12 x 30-degree sections around origin, radius 85–110.5m, 22m max height; Y-up, 1 unit = 1 metre.
- Current `CricketAutoSetup.cs` LOD thresholds were updated to 0.25 / 0.08 / 0.01 for stadium only.
- Legacy preview images, old validation reports and `SHA256SUMS.txt` describe the old stadium until Rahul refreshes them; do not treat those as proof of the new models.
- **Do not merge until all 3 GLBs are committed and Satu verifies Unity Console and scene assembly.**
