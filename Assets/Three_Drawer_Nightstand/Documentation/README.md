# Three Drawer Nightstand — import and use

One static bedroom prop with three closed drawer fronts, walnut finish, satin metal pulls and dark floor glides. Dimensions are an artistic assumption from a photograph: 45 cm wide × 40 cm deep × 60 cm high, not measured manufacturer specifications. Pivot is centered on the floor. Intended for room-scale game scenes and medium-distance furniture views.

## Files
`source/Three_Drawer_Nightstand.blend` contains the editable 1190-quad mesh. `export/` contains the fixed triangulated Blender, FBX, OBJ and MTL files (2380 triangles, 13 components). Four shared 2048×2048 PNG maps are in `textures/`: BaseColor, Metallic, Roughness and OpenGL Normal. Three material slots distinguish walnut, satin aluminum and dark glides; all use the same atlas. There are no drawer interiors, rig, animations or LOD variants.

## Blender 5.0.1
Open the source for editing or export blend for the exact engine triangulation. Both include packed textures. External maps remain beside the product for other applications. Studio images are marketing references; their floor, camera and lights are not part of the mesh export.

## FBX and OBJ
Keep `export` and `textures` as sibling folders. FBX includes texture payloads; reconnect the supplied PNGs if an importer ignores embedding. OBJ imports require the matching MTL. BaseColor uses sRGB; Metallic, Roughness and Normal use linear / Non-Color data. Connect Normal through a tangent-space normal map node, never directly as a color. Some OBJ importers initially label data maps sRGB; correct those importer settings. OBJ's declared PBR extensions are not uniformly supported, so inspect roughness, metallic and normal connections. Model coordinates in Blender use meters, +Z up and -Y front. FBX/OBJ convert axes according to importer settings; verify 45×40×60 cm after import.

## Unity
Use the dedicated URP package and its saved prefab. Install the stated URP dependency in your project, import the package, then drag the prefab into an empty scene. The packed metallic/smoothness map stores Metallic in R and Smoothness=1−Roughness in A; G/B are zero. This map is not an Unreal ORM map. A single box collider approximates the closed cabinet envelope and does not follow each handle or glide. Do not replace your project's render pipeline settings without reviewing them; the included example pipeline is optional.

## Unreal
See `UNREAL_IMPORT.md` for the exact verified engine version and native project workflow. The separate DirectX normal map flips the green channel. AO is a material constant of 1, not a supplied AO bake. Use the supplied Static Mesh in an empty level; no Blueprint or runtime plugin is necessary.

## Creation disclosure
Geometry, UV layout, procedural wood textures and assembly scripts were generated with OpenAI Codex through Blender Python from a user-supplied visual reference. No claim of hand modeling, photogrammetry or significant human artistic editing is made. The reference itself is not redistributed. Publisher must confirm rights to the reference and review the asset and each marketplace's AI disclosure requirements before submission. Automated checks and previews do not guarantee store approval.
