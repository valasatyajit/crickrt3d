# Pink Cricket Ball — Unity setup

## Files

- `Cricket_Ball_Pink.glb` — LOD0, 1,680 triangles
- `Cricket_Ball_Pink_LOD1.glb` — LOD1, 728 triangles
- `Cricket_Ball_Pink_LOD2.glb` — LOD2, 224 triangles
- `Cricket_Ball_Pink_Metadata.json` — dimensions, orientation, topology, materials, checksums and validation

Each GLB contains one mesh, one metallic-roughness material and three embedded 512 × 512 PNG textures. Pink leather and six dark stitch rows use base-color, tangent-space normal and packed metallic-roughness maps. The material is non-emissive. No physics, collision, animation, lights or baked lighting are included.

## Unity import and LOD setup

1. Install **Unity glTFast** in Package Manager using `com.unity.cloud.gltfast`; keep Unity's PNG/Image Conversion support enabled.
2. Copy the three GLBs into the project's `Assets` folder. Their textures are embedded; no external image files are needed.
3. Create a common root with an `LODGroup`. Place one instance of each GLB under it at local position and rotation zero and scale one. Assign its single mesh renderer to the corresponding LOD. Choose screen-size transitions and culling in Unity; an LODGroup is not embedded.
4. The pink LODs contain identical textures. For mobile, consider assigning a shared pink material across all three to reduce duplicate resources. Check texture compression and required shader variants in the player build.
5. Verify the ball against the actual stadium lighting, exposure, background and target display. Reference floodlight-style renders were inspected, but they do not replace a Unity scene or device test.

## Size, seam and physics

- Nominal outer diameter: **0.072 m**; nominal outer radius: **0.036 m**. Float32 bounds differ from nominal by a few nanometres. The shallow raised seam is accommodated inside the nominal outer radius; triangle faces approximate the sphere.
- The pivot is the geometric centre `(0, 0, 0)`. Y is up and the central seam lies in the local **XY plane** (`Z = 0`) across all LODs. Unity glTFast 4+ preserves this plane during coordinate conversion; other importers can differ.
- The game owns physics. For a SphereCollider, use local centre `(0, 0, 0)` and radius `0.036` under a uniformly scaled root. Configure Rigidbody and gameplay parameters separately.
- Each corresponding LOD's geometry matches the previously delivered red and white balls, so all three variants share size, pivot and seam orientation.

All GLBs passed Khronos validation with zero errors and warnings. Decoded geometry, topology and reference WebGL renders were also checked. **Unity Editor import and mobile-device performance were not tested.**
