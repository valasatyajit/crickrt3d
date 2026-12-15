# Fictional modular cricket stadium section — Unity setup

A single 30° wedge, supplied as three GLB levels of detail. Twelve copies make one circular bowl. All files are in metres, with +Y up and their pivot at the stadium centre. This is an original, fictional design with no real stadium branding.

## Files

| File | Triangles per section | Budget | Render vertices |
|---|---:|---:|---:|
| `Cricket_Stadium_Section.glb` | 13,950 | 15,000 | 27,900 |
| `Cricket_Stadium_Section_LOD1.glb` | 4,538 | 6,000 | 9,076 |
| `Cricket_Stadium_Section_LOD2.glb` | 1,492 | 1,500 | 2,984 |

Each GLB has four named meshes/primitives and therefore four renderer material assignments, using **three distinct opaque materials**. The structure combines terraces, stairs, tunnels and supports; both seating tiers share one mesh and seat atlas; the railings and canopy/trusses are separate meshes. LOD0 has simplified individual two-plane chairs; LOD1 and LOD2 use textured seat strips. LOD2 intentionally simplifies interior steps and seat rows, but retains the full boundary-stair profile so neighbouring LODs meet.

Three 512 × 512 PNG maps are embedded in **each** GLB: concrete base colour, blue/neutral seat atlas base colour, and a tangent-space seat normal atlas. Concrete repeats in both directions; the seat atlas repeats in U and clamps in V. The seat planes are opaque and double-sided, not alpha cards. No loose textures are required.

`Cricket_Stadium_Section_Metadata.json` gives dimensions, mesh and material details; `Validation_Report.json` gives the test results. `Editor/CricketStadiumAssembler.cs` is an optional, **not Unity-tested** Editor helper. The preview showing the separate outfield and pitch is for context only: those assets are **not** included in the stadium GLBs or this ZIP.

## Import into Unity 6.7

1. In Package Manager, install a Unity-compatible version of **Unity glTFast** (`com.unity.cloud.gltfast`) using *Add package by name*. Set up your project's render pipeline before importing; check the glTFast version and shader support for your project.
2. Copy the three GLBs into e.g. `Assets/Cricket/Stadium/Models/`. glTFast imports them as Unity prefab assets. Select each asset and check the Inspector for import errors. The PNGs are already embedded.
3. Check the generated PBR materials in your pipeline. Keep the seat material double-sided and opaque, its normal map interpreted as a normal/linear texture, and the specified texture wrap modes. glTFast performs glTF-to-Unity coordinate conversion; **do not add an extra negative scale or axis flip**.
4. Importing three separate GLBs can produce duplicate copies of the same embedded materials and textures. If memory or batching matters, consider remapping to shared compatible materials/textures after verifying the normal map, UV wrap and colours in your pipeline.

## Assemble twelve sections manually

The section geometry is already 85–110 m from its pivot. **Do not move each copy outward to radius 85 m.** Rotate all copies about their common central pivot:

1. Create an empty `Stadium` at world position `(0, 0, 0)`, rotation `(0, 0, 0)` and scale `(1, 1, 1)`.
2. Create a child empty `Section_00` with local position `(0, 0, 0)`, local rotation `(0, 0, 0)` and scale `(1, 1, 1)`.
3. Put one imported instance of each GLB under `Section_00`, retaining the prefab roots' imported local transforms. The source GLB nodes are identity transforms. Keep any conversion hierarchy created by your importer intact.
4. Add an **LOD Group** to `Section_00`. Assign **all four renderers** from LOD0 to its first level, all four from LOD1 to its second, and all four from LOD2 to its third. Do not leave all three sets displayed simultaneously. A starting point is transition screen-relative heights of **0.55, 0.16 and 0.01**, with culling below the last threshold. Recalculate the group's bounds and adjust the thresholds to your camera and hardware. The GLBs alone do not contain a configured Unity LOD Group.
5. Duplicate `Section_00` eleven times. Keep every section's **local position `(0,0,0)` and scale `(1,1,1)`**. Set successive local Y rotations to:

   `0°, 30°, 60°, 90°, 120°, 150°, 180°, 210°, 240°, 270°, 300°, 330°`.

6. Place the separately supplied outfield and pitch at the same origin and scale. The separate boundary rope also shares that origin. They remain independent assets. The stadium does not include a field, pitch, rope, or a surface filling the gap between the outfield and the stands.

### Optional Editor helper

Copy `Editor/CricketStadiumAssembler.cs` under an `Assets/.../Editor/` folder. After Unity compiles it and the three GLBs have imported, choose **Tools → Cricket Stadium → Assemble 12 Sections**, assign the three imported prefab assets in LOD order, and click the button. It creates a new 12-section parent at the origin and configures LOD Groups; it does not change the field or add colliders. Inspect and save the scene. The helper has **not** been executed in Unity here; use the manual procedure if needed.

## Dimensions and fit

- Source GLB convention: `x = r sin(θ)`, `z = r cos(θ)`, `θ = −15° … +15°` around +Z; origin `(0, 0, 0)` is the pivot.
- Nominal inner seating radius **85 m**, outer radius **110 m**, maximum mesh height **21.12 m**. The measured LOD0 section's axis-aligned bounds are approximately **56.940 × 21.120 × 27.896 m**; they are bounds of a wedge, not its radial dimensions.
- Lower tier: 12 seating rows, 0.9 m radial row depth and 0.38 m rise per row. Upper tier: 12 rows, 0.9 m depth and 0.46 m rise. LOD0 represents approximately 2,150 simplified chairs per module. Lower and upper aisle steps are divided into two and three rises per seating row respectively at LOD0/LOD1.
- Two radial, roofed portal passages per module have a nominal 2.25 m ceiling and run from about radius 85 to 110 m. These are visual architectural passages; no collision or navigation data is supplied.
- With the previously supplied **150 m Z × 140 m X outfield** at the same origin, independently measured minimum XZ-plan separation is approximately **9.995 m (LOD0), 9.974 m (LOD1), and 9.721 m (LOD2)**. The LOD2 minimum is smaller because its curved rails and walls use coarser straight facets. This is a real intentional gap, not missing field geometry; add a separate non-overlapping apron only if your project needs one.
- At all 12 joins, the actual left and right seam segment positions match across all nine same/mixed-LOD pairs to within about **0.0000035 m** in the independent float-coordinate calculation. The seats, interior terraces and faceting differ by LOD, so visual popping or a lighting change can still occur. The measurement is not a substitute for checking the imported result in Unity.

## Performance and limitations

A full bowl before culling has 167,400 / 54,456 / 17,904 triangles at uniform LOD0 / LOD1 / LOD2, excluding field and other objects. The browser reference rendered 4 draw calls for one LOD0 section and 48 for a full LOD0 bowl; Unity's actual draw calls vary with batching, shadows, passes, visibility and pipeline. Profile on target devices, enable appropriate culling and texture compression, and tune LOD thresholds. LOD2 is only eight triangles below its requested limit; avoid modifiers that increase its topology.

The asset contains **no spectators, pitch, playing field, scoreboard, floodlights, logos, baked lighting, physics, animation or colliders**. It uses deliberately open, single-sided architectural surfaces and simplified distant geometry; it is not a watertight building-information model or a certified real-world structure. Add collision, navigation, accessibility treatment and scene lighting separately if needed; test them in your project.

**Testing:** all three GLBs passed Khronos glTF validation and independent binary/geometry checks. Seventeen Three.js/Playwright views, including mixed-LOD joins and portal interiors, rendered without recorded browser errors. No Unity Editor import, Unity player build, mobile-device performance, gameplay, navigation or safety-code testing was performed.

Official setup references: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/installation.html and https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/ImportEditor.html
