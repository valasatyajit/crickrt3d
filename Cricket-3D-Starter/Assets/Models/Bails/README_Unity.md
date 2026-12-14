# Cricket bail — Unity integration

Each GLB contains **one independent wooden bail**, not a complete wicket. It has a cylindrical barrel, two coaxial narrower spigots of unequal length and one polished-wood PBR material. No stumps, animation, Rigidbody, collider or physics configuration are included.

## Package

| File | Contents | Triangles |
|---|---|---:|
| `Cricket_Bail.glb` | Higher-detail bail, LOD0 | 400 |
| `Cricket_Bail_LOD1.glb` | Simplified bail, LOD1 | 144 |
| `Cricket_Bail_Metadata.json` | Dimensions, pivot, stump-fit example and hashes | — |
| `Validation_Report.json` | glTF, geometry, visual and analytical-fit results | — |
| `README_Unity.md` | This guide | — |
| `SHA256SUMS.txt` | Checksums of the package files | — |

Each GLB embeds its own base-colour, normal and metallic-roughness PNGs, all **256 × 256**. The LODs contain identical image content, though importing both can duplicate Unity resources. The wood is derived from the same procedural texture family used for the previously delivered stump.

## Dimensions, axis and pivot

Measurements are nominal; actual float32 bounds appear in the metadata.

- Total length: **0.1095 m**; barrel from shoulder to shoulder: **0.054 m**.
- Longer spigot: **0.035 m**; shorter spigot: **0.0205 m**. The requested approximate component lengths add to 0.1096 m, so the short spigot is 0.1 mm shorter than the requested 0.0206 m to keep the total at 0.1095 m.
- Barrel diameter: **0.018 m**; spigot diameter: **0.011 m**. These diameters were not specified in the request and are modelling choices. LOD0 has small edge bevels; LOD1 simplifies them.
- glTF coordinates are metric, right-handed, +Y up. The shared centreline is local **X**, with the long spigot at −X and the short spigot at +X.
- The pivot is **(0, 0, 0)** at the midpoint of the full bounding box. The tips are at x = −0.05475 and +0.05475 m; the shoulders are at x = −0.01975 and +0.03425 m.
- Because the ends have unequal lengths, the uniform-density solid centroid is about **3.28 mm toward the short (+X) end**, not at the bounding-box midpoint. Unity's Rigidbody centre of mass depends on the colliders and physics settings you author. Importers may reflect or otherwise convert axes; verify the signed direction and dimensions after import.

## Example placement on the previous stump asset

The following is a **static visual placement example** for the previously delivered `Cricket_Stump` models, whose groove axis is local X. Stumps are not included here. These coordinates are in source glTF space, in metres, with stump bottoms at y = 0 and all grooves aligned along X:

| Instance | Position (x, y, z) | Rotation around Y |
|---|---|---:|
| Left stump | (−0.0963, 0, 0) | 0° |
| Middle stump | (0, 0, 0) | 0° |
| Right stump | (+0.0963, 0, 0) | 0° |
| Left bail | (−0.05525, 0.71283, 0) | 0° |
| Right bail | (+0.05525, 0.71283, 0) | 180° |

This puts the long spigots on the outer stumps and the short spigots towards one another on the middle stump, leaving a 1 mm gap between their tips. With the 36 mm stump diameter, the three-stump assembly is 228.6 mm wide. The example bail height leaves a small visual clearance for all four bail/stump LOD combinations in the analytical check; the meshes are faceted, so the minimum seating height varies slightly with LOD. The fit check does **not** simulate Unity physics. Recheck the actual placement and signed rotations after your importer converts coordinates.

## Import and LOD setup

1. Install a compatible GLB importer, such as [glTFast](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/installation.html), and import both files. Check unit scale, local X direction, midpoint pivot, material appearance and normal-map orientation in your render pipeline.
2. Create a **bail prefab** with an identity-transform root. Add an `LODGroup` and place the two imported visual renderers under the root at the same origin, rotation and scale. Assign LOD0 and LOD1 respectively; choose transition distances after target-device profiling.
3. Instantiate two separate bail prefabs. Give each its **own** `Rigidbody` and suitable game-authored collider arrangement so either can fall and rotate independently. Do not combine the bail mesh with a stump or put both bails under a single Rigidbody. Keep physics on the stable prefab root rather than switching it with visual LODs.
4. Configure mass, centre of mass, contact offsets, collision layers, solver settings, interpolation, sleeping and collision-detection mode for your game. In runtime builds, include the necessary glTF shader variants and PNG support for your importer.

## Collision caveats

The grooves and bail shapes are visible meshes only; they do not generate collision automatically. A **single convex hull around the bail bridges its recessed shoulders**, and a **convex hull around a stump fills its concave groove**. If the contact must closely track the visible parts, author and test an appropriate compound of convex collider shapes, or use another game-specific contact approach. Primitive or capsule approximations can be cheaper but may not match the shoulder transitions or the groove. Verify that contacts do not float or interpenetrate at your project scale.

## Validation scope

Both GLBs passed Khronos glTF Validator with zero errors and zero warnings. An independent binary/geometry check verified dimensions, midpoint, topology, normals, UVs, embedded images and triangle counts. Three.js reference renders and a conservative mathematical fit check used the previous stump assets. **Unity Editor import, physics and mobile-device performance have not been tested.**
