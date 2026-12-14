# Cricket pitch — Unity integration

`Cricket_Pitch.glb` is a flat, Y-up, metric visual asset with a dry soil surface and crease markings. It contains **no stumps, bails, balls, players, stadium, colliders, physics or animation**. The visual surface and every marking vertex are at local **Y = 0**.

## Files

- `Cricket_Pitch.glb` — the binary model, with embedded PBR textures.
- `Cricket_Pitch_Metadata.json` — exact reference coordinates, dimensions, mesh details and validation summary.
- `Validation_Report.json` — independent binary/geometry measurements and renderer checks.
- `README_Unity.md` — this guide.
- `SHA256SUMS.txt` — package checksums.

## Nominal pitch versus full surface

The **nominal pitch** is **20.1168 m long × 3.048 m wide**, centred at the origin. Its reference bounds are X = **−1.524 to +1.524 m** and Z = **−10.0584 to +10.0584 m**. The pitch sides are reference boundaries, not painted side lines.

The **GLB's full flat prepared surface** is deliberately larger: **3.86 × 22.7568 m**, with bounds X = **−1.93 to +1.93 m** and Z = **−11.3784 to +11.3784 m**. The extra apron is 0.406 m on each side and 1.32 m beyond each bowling crease. It keeps the full 3.66 m popping lines and 2.44 m return creases on a surface; it does not change the nominal pitch dimensions. Plan any surrounding ground mesh around these larger GLB bounds to avoid coplanar overlap.

## Crease reference coordinates

All values below are metres in the source glTF coordinate system. The bowling and popping coordinates describe the **back edge** of the white paint; return coordinates describe its **inside edge**. Paint is 0.03 m wide. Wicket objects are not included.

| Reference | Negative-Z end | Positive-Z end |
|---|---:|---:|
| Wicket centre `(x, y, z)` | `(0, 0, −10.0584)` | `(0, 0, +10.0584)` |
| Bowling crease back edge Z | −10.0584 | +10.0584 |
| Popping crease back edge Z | −8.8384 | +8.8384 |
| Return crease inside edges X | ±1.32 | ±1.32 |
| Return marking Z extent | −11.2784 to −8.8384 | +8.8384 to +11.2784 |

Each bowling crease runs from X = −1.32 to +1.32 m (**2.64 m**). Each popping crease runs from X = −1.83 to +1.83 m (**3.66 m**). The bowling-to-popping offset is **1.22 m**, and each return marking is **2.44 m** long from the popping reference edge. The finite markings are symmetric at the two ends.

The horizontal paint extends from each back edge **toward the centre of the pitch**; return paint extends outward from X = ±1.32 m. The soil and chalk are adjacent cells of one planar surface, not overlapping raised decals, so their material boundary cannot create a geometric step.

## Import and physics

1. Install a GLB importer compatible with your Unity and render-pipeline versions, such as [glTFast](https://docs.unity3d.com/Packages/com.unity.cloud.gltfast@6.0/manual/installation.html). Import `Cricket_Pitch.glb` and check the visual material, normal-map orientation and repeat wrapping.
2. Keep the pitch root at world position `(0, 0, 0)`, identity rotation and unit scale if you want to use the listed coordinates directly. If an importer changes axes or handedness, verify the resulting wicket and crease coordinates in your scene.
3. Add your own collision and physics. For example, a thin `BoxCollider` covering the full prepared footprint, with its **top face at world Y = 0**, gives a single level contact plane. Choose its thickness, layers, friction, bounce, wear response and other settings for your game. Do not offset the visible paint upward to create collision.
4. Position two independent wicket/stump assemblies at the wicket centres if needed. They are separate assets. Avoid overlapping this full plane with another ground plane at the same Y unless your project handles the resulting visual z-fighting.

The material uses two slots: rough soil and matte chalk. The embedded textures are at most **1024 × 1024**, and the world-aligned UVs repeat every 2.4 m. Texture anisotropic filtering and compression should be selected and profiled for the target mobile device. A reference Three.js renderer used two draw calls; Unity batching and performance may differ.

## Validation scope

The GLB passed Khronos glTF Validator with **zero errors and zero warnings**. Independent checks measured the wicket spacing, pitch reference bounds, crease edges and symmetry; all 448 triangles lie at Y = 0, with no overlapping paint/soil cells. Reference renders were visually inspected. **Unity Editor import, ball physics and mobile-device testing have not been performed.**

Regulation references: [MCC Law 6 — The Pitch](https://lawsofcricket.lords.org/laws-of-cricket/setting-up-the-game/the-pitch) and [MCC Law 7 — The Creases](https://lawsofcricket.lords.org/laws-of-cricket/setting-up-the-game/the-creases).
