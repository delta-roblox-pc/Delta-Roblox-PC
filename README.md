# Delta-Roblox

Clean offline **C# (.NET 8)** **Luau** module indexer, block-balance syntax analyzer, and workspace JSON profile validator for **Delta** desktop workspaces—organizing multi-tab `.luau`/`.lua` utility collections, slate dark editor themes, and portable SHA-256 lock manifests.

<p align="center">
<img width="1280" height="720" alt="images1" src="https://github.com/user-attachments/assets/f01084bc-7d4d-4a88-bdca-80ae7ee21e24" />
<img width="1280" height="720" alt="images2" src="https://github.com/user-attachments/assets/c97d9380-fe39-4fea-8456-2bd99d6ca6a0" />

## Luau Module & Workspace Profile Validator (C#)

- **Block & Deprecated-API Checker (`src/LuauValidator.cs`)** — scans local `.luau`/`.lua` utility modules for unmatched `function`/`if`/`for` `end` blocks and legacy patterns before opening them inside Roblox Studio or desktop editors.
- **Portable Workspace Manifest (`configs/workspace_profile.json`)** — stores theme settings, tab widths, sync folders (`modules`, `themes`, `backups`, `presets`), and module entry points with strict UTF-8 JSON validation.
<img width="1280" height="720" alt="images3" src="https://github.com/user-attachments/assets/ec037266-33dd-494f-9073-a7dd0d26d369" />

```bash
dotnet run --project DeltaWorkspace.csproj -- --profile configs/workspace_profile.json
```

<p align="center">
<img width="1280" height="720" alt="images4" src="https://github.com/user-attachments/assets/8951cad5-c1d4-491b-885f-62384829b6d1" />

