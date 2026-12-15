# MW4 Single Player Trainer

A Windows Forms/.NET 8 starter project for an offline, single-player trainer UI.

## Current state

This repository was empty when inspected. The first commit adds a UI scaffold only:
- Player, weapon, equipment, AI, world-time, and extras sections
- Basic process-presence indicator (candidate executable names only)
- No process-memory writes, injection, anti-cheat bypass, or gameplay effects are implemented

The feature rows intentionally show **NOT AVAILABLE**. They are not functional cheats.

## Build

Requirements: Windows 10/11 and .NET 8 SDK.

```powershell
dotnet build .\MW4Trainer\MW4Trainer.csproj -c Release
dotnet run --project .\MW4Trainer\MW4Trainer.csproj
```

## Next step: verified campaign adapter

Before implementing any game-changing feature, identify the exact PC campaign executable/build and validate a supported, reproducible interface. Do not guess offsets or signatures. Keep any future integration restricted to offline campaign mode and avoid multiplayer, anti-cheat, DRM, or license circumvention.

## Feature roadmap

- Player: health, stamina, movement parameters
- Weapon: ammunition, reload, recoil, fire rate
- Equipment: grenades and equipment counts
- AI: enemy perception and behavior
- World: pause and time scale
- Extras: FOV, free camera, profiles

All roadmap items are planned, not currently implemented.
