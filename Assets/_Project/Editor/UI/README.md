# Item icon authoring

Use **Last Ember → UI → Create P0 Item Icon Render Catalog** to create the initial catalog with the existing `wood` and
`stone` IDs and their registered KayKit source models. The catalog stores typed model and generated texture references;
add future entries by stable gameplay ID in the Inspector.

Select the catalog and run **Last Ember → UI → Render Selected Item Icon Catalog** to regenerate its icons. The shared
renderer uses a 25° elevation / 35° azimuth orthographic camera, 15% transparent margins, the same key/fill/ambient
lighting, and a 512 px render downsampled to a 256×256 RGBA PNG. Output names are the stable IDs in
`Assets/_Project/UI/Icons/Items`; generation refuses an invalid catalog and asks before replacing existing images.
The saved PNGs are normal Unity texture assets and can be assigned by owning UI or item-definition assets; no runtime
asset path lookup is used.

`ItemIconReview.uxml` previews the generated wood and stone textures at their target 40 px display size. The source
models are from the existing CC0 KayKit Resource Bits pack documented in GDD §21.