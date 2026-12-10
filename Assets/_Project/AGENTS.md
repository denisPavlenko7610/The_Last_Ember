# Game-owned assets

Follow the sibling `Planet_IO/Assets/_Project` layout and keep the required root folders from the ROADMAP. Add lower-level
folders as the corresponding work arrives.

- `Runtime` contains runtime code. `Editor` contains import, validation, generation and capture tools. `Tests` holds
  EditMode, PlayMode and fixtures.
- `Scenes` holds game and lab scenes. `Prefabs` holds game prefabs and wrappers around external models. `Content` holds
  authored gameplay definitions and catalogs; keep existing data assets in `Settings` unless a dedicated migration
  preserves their GUIDs and references. `Art`, `Audio`, `UI`, `Localization` and `Settings` hold their game-owned assets.
- Keep imported meshes and textures in their existing source folders. Author variants, materials and gameplay components
  on project-owned assets. Preserve source and wrapper GUIDs. Save procedural meshes as assets with their settings and
  seed.
- Register the exact third-party model or clip used, with source, version, license, modifications and any AI-use
  restrictions. Use the approved ArtLab composition for scale, palette and readability checks.