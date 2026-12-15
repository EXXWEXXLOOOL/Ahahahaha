# MW4 Single Player Trainer

Independent Windows Forms/.NET 8 project for an offline campaign trainer UI.

## Current state

- Reads a public launch weapon catalogue (33 Multiplayer/DMZ launch weapons).
- Searches and filters weapon names by category.
- Builds local JSON loadout templates with attachment-slot selections.
- Detects the campaign process name `sp26-cod.exe`.
- Includes a local executable fingerprint diagnostic script.

**Not implemented:** weapon spawning, in-game attachment application, process-memory modification, game injection, time control, AI control, or other gameplay effects. The displayed attachment slots are slot types, not individual attachment items. The public launch catalogue does not prove that these items exist in every campaign mission.

## Build

Requirements: Windows 10/11 and .NET 8 SDK.

```powershell
dotnet build .\MW4Trainer\MW4Trainer.csproj -c Release
dotnet run --project .\MW4Trainer\MW4Trainer.csproj
```

## Your executable build

User-provided path:
`C:\Games\Call of Duty Modern Warfare 4\sp26\sp26-cod.exe`

Observed SHA-256:
`69BCA6D6E9DD874D0E9B194A300F1DDF9FFC264B1081F78E0E4E7D7FF4C0408E`

The public MW4 Campaign Toolkit page documents a different supported Steam executable hash:
`b658c6b3096841240a12ccd820f65a6517fe3be63b5489ed9ee55628d4eb3475`

The exact observed hash from this user was also posted in the Toolkit's public discussion with a report of "Game build mismatch"; the toolkit's loader reports it rejects a different hash and does not load its DLL. This does not establish a safe or compatible adapter for this executable.

Run `tools\Check-Build.ps1` to verify the hash locally. The script only reads the file and computes SHA-256.

## Data provenance

Weapon names/categories and attachment slot types are based on Activision's official Multiplayer/DMZ launch overview:
https://www.callofduty.com/blog/2026/10/call-of-duty-modern-warfare-4-launch-multiplayer-operators-weapons-equipment-create-a-class

Campaign mission availability must be verified separately. Local JSON weapon IDs are project keys only, not game asset IDs.

## Safety and compatibility

Do not reuse offsets, hooks, signatures, or DLLs from a different executable fingerprint. Do not load campaign modifications in Multiplayer, DMZ, Warzone, or COD HQ. Keep backups of local saves before testing any future offline-only adapter.
