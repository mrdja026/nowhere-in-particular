# Cedar gloves · proposed driver animation decision

The owner requested visible animated hands able to operate the cockpit. The hands specialist `/root/hands1` proposed and implemented this test-only treatment. Lead owns runtime integration, seat controls, action timing and QA. No production rig or final character design is approved.

## Reference and asset register

Accessed 2026-12-27. The references below informed material choice, cuff detail and model suitability. No image, mesh, brand, texture or licensed design was copied, converted or redistributed.

| ID | Source and creator | Licence and use | Decision |
|---|---|---|---|
| GH1 | [Leather gloves, January 2019, el cajon yacht club](https://commons.wikimedia.org/wiki/File:Leather_gloves_January_1,_2019.jpg) | CC BY 2.0, reference only | The descriptions compare soft unlined drivers and wear across different hides. Aim for a snug silhouette with an oiled cuff and contrasting welt. |
| GH2 | [Generic Leather Glove, POLYTRICITY](https://sketchfab.com/3d-models/generic-leather-glove-20cd135432134121ac6e9c73164460c2) | Sketchfab lists CC Attribution. Version unverified, reference listing only | 60k triangles per glove and requires rigging. |
| GH3 | [Work Glove, adamaf](https://sketchfab.com/3d-models/work-glove-obj-437e50e2a7b441ba87d54392c39c0baf) | Sketchfab lists CC Attribution. Version unverified, reference listing only | 222.8k triangles and a bulkier work-glove treatment. |
| GH4 | Original project geometry by hands1 in [glove.py](../tools/art/glove.py) | Project original, no third-party attribution. Incorporated in [Glove.bytes](../Test/Assets/Resources/Glove.bytes) | Blender 5.3.1 developed three smooth, topology-matched poses, individual rolled thumb seams, four fingers, three dorsal tucks, turned cuff, thread, snap, ribbed wool and folded jacket. Existing original Field grain in HDRP. |

Blender inspection views show the [driver angle](../tools/art/glove0.png), [outer grip](../tools/art/glove1.png) and [index press](../tools/art/glove2.png). The proxy rim in those views is for fit testing only. First studio renders exposed additive pose weights and a malformed index silhouette. Correcting the preview weights separated the grip and press. A second pass moved the thumb and little finger to reduce rim clipping. Surface wear is simplified, especially compared with the aged work gloves in GH1.

## Proposed implementation

A fully skinned character offers natural extension to walking but needs anatomical fitting, skin weights and animation beyond the seated action. Instead the test uses one custom hand mirrored on the left side, three authored shapes, an analytic elbow bend and a dynamically advanced shoulder for distant switches. The legible poses are grip, release and index press. The resting hands follow the wheel's transform. Only active finger transitions update vertex buffers. Each glove has 5,156 vertices and 9,912 triangles. Sleeve and upper arm add 7,304 and 1,608 triangles per arm. The loader and gestures live in [IslandHands.cs](../Test/Assets/Lab/IslandHands.cs).

### Measured path comparison

Rebuild geometry from the repository root with Blender in background factory startup and `--python tools/art/glove.py`. Run `python tools/art/glove_check.py` with NumPy and SciPy. This offline analytic check reads the exported geometry, checks unit normals, finite coordinates and index bounds, and samples a 177 mm wheel radius and 17 mm grip radius. Both paths use identical exported poses, turning angles from −70° through +70° at 35° intervals, eight nominal cockpit targets and 61 progress samples. The script also asserts the nearest posed glove vertex comes within 3 mm of each target.

| Candidate | Vertex samples deeper than 3 mm into rim | Maximum overlap | Overlap at target |
|---|---:|---:|---:|
| Direct interpolation | 44,660 | 16.831 mm | 0 mm |
| Staged withdrawal and curved approach | 160 | 3.429 mm | 0 mm |

The staged path is selected. Initial trial curves worsened penetration as fingers pulled through the rim before opening. Delaying withdrawal until the fingers separate and rolling the thumb back resolved the major interference. The remaining 160 samples are four vertices at the grip per trial. This approximates leather compression.

The script measures a rim proxy and representative targets in a numerical replay of the algorithm. Unity screenshots and gameplay measurements are separate lead checks. These calculations do not establish clearance against spokes, controls, the moving door, the other arm or the camera at every lens setting. The hand points to the lever contact. It does not fully wrap and pull a lever through travel. Very long reaches can advance the shoulder farther than a fixed torso permits.

