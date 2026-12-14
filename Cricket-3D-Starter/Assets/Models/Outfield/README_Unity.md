# Cricket Outfield — Unity integration

## Included

- `Cricket_Outfield.glb` — flat oval outfield with embedded textures; the central pitch is **not** included.
- `Cricket_Outfield_Metadata.json` — dimensions, measured boundary vertices, integration coordinates and technical details.
- `Validation_Report.json` — independent geometry, glTF and software-render test results.
- `Preview_Outfield_And_Pitch.png` — illustration of the outfield assembled with the separately delivered pitch. The grey background and lighting are from the preview renderer, not the asset.
- `SHA256SUMS.txt` — file integrity checksums.

## Dimensions and placement

- The field spans **140 m in X** and **150 m in Z**, centered at `(0, 0, 0)`. It is a single-sided flat surface at Y = 0; the outer edge is a 296-vertex approximation of an ellipse.
- The rectangular opening is nominally **3.86 m in X by 22.7568 m in Z**, with corners at X = ±1.93 m, Z = ±11.3784 m, Y = 0. It is sized for the **full apron** of the previously delivered `Cricket_Pitch.glb`, not merely the nominal 3.048 × 20.1168 m pitch.
- The matching pitch is a separate file. Import both GLBs using the **same importer and settings**, and place their roots at the same position, with the same rotation and unit scale; for example, position `(0,0,0)`, rotation `(0,0,0)`, scale `(1,1,1)` on both. Apply identical parent transforms if the assembly is moved.
- The exported meshes meet at Y = 0: all 60 pitch boundary segments match the outfield opening's segments exactly in source coordinates. Their interior surfaces do not overlap. The pitch's wicket-centre references are `(0,0,±10.0584)` m; no equipment is included here.
- The **opening remains empty without the separate pitch**. A different pitch with a different footprint will require its own integration work. Verify importer axis conversion, visual seam and scale in your own project.

## Import

1. In Unity Package Manager, install an appropriate glTF 2.0 importer; one option is Unity glTFast, package name `com.unity.cloud.gltfast`.
2. Copy `Cricket_Outfield.glb` and your separately delivered `Cricket_Pitch.glb` into your project's `Assets` folder. All outfield textures are embedded; no sidecar textures are required.
3. Drag both imported scenes/prefabs into the scene and use the matching root transforms above. Check that the outfield renderer bounds measure 140 × 0 × 150 Unity units, the pitch fills the opening, and normals face upward. Unity importers convert glTF's handedness; use the same conversion for both assets.
4. Use the imported glTF-compatible PBR material, or a replacement that multiplies **vertex color `COLOR_0`** with the base-color texture. The alternating mowing bands are vertex colors and will be lost if a replacement shader ignores them. Preserve normal mapping, repeat UV addressing and the metallic-roughness interpretation.
5. Inspect the imported textures, mipmaps, material and lighting in the actual render pipeline. For mobile builds, choose appropriate platform texture compression and anisotropic filtering after checking visual quality and memory on target devices. If loading glTF at runtime, include the shader variants needed in the player build.

This file has **844 triangles, 600 vertices, one mesh, one primitive and one opaque material**. Textures are 1024² (base color) and 512² (normal and metallic-roughness), with a 2.8 m repeat. They are PNG-encoded in the GLB; GPU memory depends on the target texture format and mipmaps. The geometry uses textured grass, not grass-blade meshes. No boundary rope, stadium, players or equipment is included.

## Physics and testing

No colliders, rigid bodies, physics, animations or scene lights are included. If the game needs rolling, bounce or collision, create and tune those components separately and test the transition between the two surfaces. Two coplanar visual meshes with a shared edge are not a guarantee of seamless physics.

The asset passed the Khronos glTF Validator, independent decoded-mesh and pitch-join checks, and seven Three.js software-WebGL views. **It has not been imported into Unity, run on a mobile device, or tested for gameplay/physics.**

## References

- Unity glTFast installation: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/installation.html
- Unity glTFast Editor import: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/ImportEditor.html
- Runtime shader variants and readable mesh data: https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/ProjectSetup.html
