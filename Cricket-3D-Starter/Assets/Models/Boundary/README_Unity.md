# Cricket boundary rope — Unity guide

## Files

- `Cricket_Boundary_Rope.glb` — independent rope mesh with embedded textures.
- `Cricket_Boundary_Rope_Metadata.json` — complete ellipse dimensions, centerline vertices, material and validation details.
- `Validation_Report.json` — independent mesh, join, texture and outfield-fit results.
- `Preview_Rope_Closeup.png` — the braided material at close range.
- `Preview_Rope_With_Separate_Field.png` — the rope shown on the earlier outfield and pitch. **The outfield and pitch are not included in the rope GLB or this ZIP.**
- `SHA256SUMS.txt` — integrity checksums.

## Dimensions and placement

The ideal rope **centerline** is an ellipse in local XZ: **130 m along X × 140 m along Z**, centered at the origin. Its centerline is at Y = 0.0325 m. The nominal rope diameter is 0.065 m, so its lowest point rests at Y = 0 and the pivot is `(0,0,0)` on that ground plane. The mesh bounding box includes the rope thickness and is approximately **130.065 × 0.065 × 140.065 m**.

The tube uses 248 longitudinal segments and an eight-sided cross-section with smooth normals. The polygonal centerline approximates the mathematical ellipse; its tested midpoint deviation is up to approximately 5.7 mm. Texture joins use duplicated UV vertices, but the positions, normals and tangents match exactly at each join and the texture coordinates match modulo repeat.

For the earlier outfield, import the rope and outfield with the same glTF importer. Give their roots the same position and rotation and unit scale. At identity transforms, the rope sits within that field, with approximately 4.95 m minimum clearance from the field's outside edge. The rope contains no ground geometry.

## Independent boundary detection

For the **centerline**, convert the point being tested into rope-local coordinates and evaluate:

```csharp
Vector3 p = ropeTransform.InverseTransformPoint(worldPoint);
float ellipseValue = (p.x * p.x) / (65f * 65f)
                   + (p.z * p.z) / (70f * 70f);
bool pointOnOrOutsideCenterline = ellipseValue >= 1f;
```

Values below 1 are inside the ideal centerline; values above 1 are outside. This is a point test, not a trigger or a complete cricket boundary rule. Account for ball radius, the relevant inside/outside edge, and the rules of your game separately. The metadata also gives the parametric ellipse and the normal-offset construction for the ideal inner and outer rope edges. Keep unit scale if the physical dimensions must remain 130 × 140 m.

## Import and mobile notes

1. Install a glTF 2.0 importer such as Unity glTFast (`com.unity.cloud.gltfast`) using Package Manager.
2. Copy the GLB into the project's `Assets` folder. It has one mesh, one primitive, one opaque PBR material, **3,968 triangles**, and embedded 512² base-color and tangent-space normal maps.
3. Place the imported root at the desired origin with unit scale. Confirm the Y = 0 contact and axis conversion in your own Unity scene.
4. Preserve repeat texture addressing and normal mapping in the imported material. Choose mobile texture compression, mipmaps and filtering only after checking the result on target hardware. Runtime glTF loading may need the appropriate shader variants included in the build.
5. The specified rope is only 6.5 cm wide across a 140 m oval, so it may become sub-pixel at distant overview cameras. Test anti-aliasing and filtering on the intended mobile resolution; the asset has not been widened to hide that issue.

No logos, ground, physics, colliders, triggers or animations are included. Boundary logic or collision, if desired, must be implemented separately.

## Validation status

Khronos glTF validation passed with no errors or warnings. Independent checks decoded the binary, verified the closed welded tube and UV joins, measured the ellipse and floor contact, and tested the footprint against the earlier outfield. Eight Three.js software-WebGL views were rendered. **Unity Editor import, mobile-device performance and gameplay boundary tests have not been performed.**

Unity glTFast: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/installation.html
