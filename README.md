# MW4 Single Player Trainer

Independent Windows Forms/.NET 8 desktop project for offline loadout and trainer-profile preparation.

## Current functionality

- Reads a 33-entry public Multiplayer/DMZ launch weapon catalogue.
- Searches and filters weapon names by category.
- Shows catalogue metadata and Apex variant names where present.
- Selects attachment **slot types** for a local loadout preset.
- Exports a loadout as JSON.
- Saves and loads trainer profiles (loadout + selected profile options) as JSON.
- Detects the process name `sp26-cod.exe`.
- Includes a read-only executable SHA-256 checker and an in-app compatibility report exporter (path, file metadata, SHA-256, comparison result, and process-detection snapshot).
- Validates catalogue structure, required fields, and duplicate IDs/names/slots in CI.

## Important scope limitation

This repository currently provides a local preset editor and process detector, **not an in-game trainer adapter**. Weapon spawning, applying attachments, ammo/grenade changes, player stats, AI changes, time control, memory writes, and injection are not implemented. Checkboxes labelled "PRESET ONLY" only save preferences; they do not change gameplay.

The catalogue is explicitly Multiplayer/DMZ launch data. Campaign mission availability and internal game asset identifiers have not been independently verified. Local catalogue IDs are project keys, not spawn IDs.

## Download a ready-to-run Windows build

1. Open the repository's [Actions page](https://github.com/EXXWEXXLOOOL/Ahahahaha/actions).
2. Open the newest successful **Build MW4 Trainer** run.
3. Under **Artifacts**, download `MW4Trainer-win-x64`.
4. Extract the ZIP and run `MW4Trainer.exe`.

The workflow publishes a self-contained Windows x64 build; a separate .NET runtime installation should not be required.

The app's **Build check / report** button lets you select `sp26-cod.exe`, computes its SHA-256 without modifying it, compares it with the documented public Toolkit fingerprint and the previously observed user-provided fingerprint, then saves a JSON diagnostic report. A hash match alone does not establish that an in-game adapter is compatible.

## Build from source

Requirements: Windows 10/11 and .NET 8 SDK.

```powershell
dotnet restore .\MW4Trainer\MW4Trainer.csproj
dotnet build .\MW4Trainer\MW4Trainer.csproj -c Release
dotnet run --project .\MW4Trainer\MW4Trainer.csproj
```

To validate the catalogue independently:

```powershell
.\tools\Validate-Catalog.ps1
```

The validator checks JSON structure and duplicate/empty catalogue fields. It does **not** prove that an item exists in the campaign or can be spawned in-game.

## User-provided executable fingerprint

Path:
`C:\Games\Call of Duty Modern Warfare 4\sp26\sp26-cod.exe`

Observed SHA-256:
`69BCA6D6E9DD874D0E9B194A300F1DDF9FFC264B1081F78E0E4E7D7FF4C0408E`

The public Campaign Toolkit page documents a different supported Steam executable hash:
`b658c6b3096841240a12ccd820f65a6517fe3be63b5489ed9ee55628d4eb3475`

The observed hash was reported in that Toolkit's public discussion with a "Game build mismatch" response. This is evidence that the published Toolkit does not support this executable fingerprint; it does not identify a compatible adapter for this build.

Run `tools\Check-Build.ps1` to verify the hash locally. The script only reads the executable and computes SHA-256.

## Data provenance

Weapon names, categories, and attachment slot types are attributed to the official Multiplayer/DMZ launch overview:
https://www.callofduty.com/blog/2026/10/call-of-duty-modern-warfare-4-launch-multiplayer-operators-weapons-equipment-create-a-class

Campaign availability must be verified separately.

## Compatibility and safe testing

Do not reuse offsets, hooks, signatures, or DLLs from a different executable fingerprint. Do not load campaign modifications in Multiplayer, DMZ, Warzone, or COD HQ. Back up local saves before testing any future offline-only adapter.
