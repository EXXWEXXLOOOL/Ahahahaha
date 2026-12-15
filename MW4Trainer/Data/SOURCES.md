# MW4 reference data and compatibility notes

## Official weapon reference

The names, weapon categories, attachment-slot taxonomy, and Apex attachment display names in `ArsenalCatalog.json` are transcribed from the official Call of Duty launch weapon overview:

- https://www.callofduty.com/blog/2026/10/call-of-duty-modern-warfare-4-launch-multiplayer-operators-weapons-equipment-create-a-class
- https://www.callofduty.com/patchnotes/2026/10/call-of-duty-modern-warfare-4-launch-patch-notes

Important: the official launch overview describes Multiplayer and DMZ weapon progression. It does not establish that every listed weapon is available in every Campaign mission. The catalog deliberately labels campaign availability as unverified.

The `id` values in the JSON are local stable keys for this project's UI only. They are not engine asset names, weapon hashes, spawn IDs, or memory identifiers.

## Public campaign-tool research

A separate Nexus Mods project, MW4 Campaign Toolkit by YALOKGAR1, describes campaign-only player, movement, weapon handling, weapon selection, compatible attachment editing, and local save backup features:

- https://www.nexusmods.com/callofdutymodernwarfare4/mods/67

Its published compatibility statement is restricted to Windows x64, Steam campaign, and the exact executable SHA-256:

`b658c6b3096841240a12ccd820f65a6517fe3be63b5489ed9ee55628d4eb3475`

The author states that other storefronts and later game updates are unsupported. The project also states that its weapon and attachment choices depend on resources loaded by the current mission.

This repository does not copy, redistribute, modify, or reuse that project's code or assets. Its feature list is used only as public research context. Its permissions page requires author permission for modifications, conversions, asset use, and AI-assisted derivatives.

## Compatibility procedure

Before implementing any game-specific adapter:

1. Obtain the exact executable path and calculate its SHA-256 locally.
2. Compare the fingerprint with any published compatibility declaration.
3. Treat a mismatch as unsupported; do not reuse offsets, hooks, or signatures from another build.
4. Verify each feature in an offline campaign mission and keep a clean save backup.
5. Do not load campaign modifications in Multiplayer, DMZ, Warzone, or COD HQ.
