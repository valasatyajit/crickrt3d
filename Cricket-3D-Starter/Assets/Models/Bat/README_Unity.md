# Cricket Bat — Unity import

## Files

- `Cricket_Bat.glb` — LOD0, 2,304 triangles
- `Cricket_Bat_LOD1.glb` — LOD1, 1,200 triangles
- `Cricket_Bat_LOD2.glb` — LOD2, 384 triangles
- `Cricket_Bat_Metadata.json` — dimensions, per-mesh counts, materials, checksums and validation

Each GLB is self-contained and includes the same four original PNG textures. There are two meshes and two materials per LOD. The files contain no colliders, rigidbodies or animation.

## Setup

1. Install **Unity glTFast** via Package Manager using package name `com.unity.cloud.gltfast`. Keep Unity's PNG/Image Conversion support enabled.
2. Copy the three GLBs into the project's `Assets` folder and let glTFast import them. They do not require external texture files.
3. Create an empty root and add an `LODGroup`. Add one instance of each imported GLB below it, with local position and rotation zero and scale one. Assign **both mesh renderers** from each instance to its matching LOD level. Set screen-size transitions and culling appropriate to the game camera; no Unity LODGroup or transition settings are embedded in the GLBs.
4. For mobile, consider sharing the matching willow and rubber materials across all three imported instances. The embedded textures are identical, but independent imports may otherwise create duplicate texture and material resources. Check texture compression and shader variants in the intended player build.
5. Save the configured root as a prefab. Import and test on the target device before release.

## Coordinate reference

Dimensions are in metres: 0.850 m long, 0.108 m maximum width, 0.067 m maximum depth, and a 0.040 m near-edge band at the maximum-depth section. The measured edge is rounded at its outermost point; the metadata explains the sampling position for each LOD.

The shared origin is the midpoint of the grip; the handle points +Y and the striking face +Z. Unity glTFast 4+ preserves +Y and +Z while converting glTF handedness; other importers may use different conventions. All glTF node transforms are identity.

Khronos glTF Validator reported zero errors and warnings for each file. Geometry and a reference WebGL render were also checked. **Unity Editor import and target-device performance were not tested.**
