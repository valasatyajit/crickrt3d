# New stadium GLB replacement — upload required

**Status:** New Stadium LOD0/LOD1/LOD2 GLB binaries are now synchronized from main to this development branch, alongside new metadata and LOD transitions.

Rahul supplied validated new stadium assets:
- `Cricket_Stadium_Section.glb` — 2,404,700 bytes, 11,304 triangles (LOD0).
- `Cricket_Stadium_Section_LOD1.glb` — 1,320,072 bytes, 3,084 triangles.
- `Cricket_Stadium_Section_LOD2.glb` — 304,388 bytes, 302 triangles.

The new metadata is committed at `Assets/Models/Stadium/Cricket_Stadium_Section_Metadata.json` (capital **M**). Don't create another lowercase `_metadata.json` file on macOS.

## Completed automatically on the development branch
The three GLB objects have been copied by GitHub blob SHA from `main` to `chore/unity-6-3-repo-audit`; no manual ZIP extraction or upload is required. Satu pulls the branch and verifies imports/assembly in Unity.

## Validation
- Each uploaded file was checked to be a structurally readable glTF 2.0 binary container with exact self-reported byte length.
- Byte lengths of committed GLBs match supplied new metadata.
- Geometry and texture appearance need Unity testing; passing the container checks is not proof of visuals/performance.
- Stadium is 12 x 30-degree sections around origin, radius 85–110.5m, 22m max height; Y-up, 1 unit = 1 metre.
- Current `CricketAutoSetup.cs` LOD thresholds were updated to 0.25 / 0.08 / 0.01 for stadium only.
- Legacy preview images, old validation reports and `SHA256SUMS.txt` describe the old stadium until Rahul refreshes them; do not treat those as proof of the new models.
- All 3 GLBs are now committed. **Do not merge until Satu verifies Unity Console and scene assembly.**
