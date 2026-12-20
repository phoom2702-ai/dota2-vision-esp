# Offsets

`config/offsets.json` holds the entity-list signature, hero struct offsets, and
the current game build. When Valve ships a patch the offsets drift and the ESP
shows nothing — run `scripts/update-offsets.ps1` to pull the community mirror.

| Key | Meaning |
| --- | --- |
| `signatures.localPlayer` | AOB for the local player controller ptr |
| `signatures.entityList` | AOB for the entity system root |
| `heroTeamOffset` | Team id (2 = dire, 3 = radiant) |
| `heroHealthOffset` | Current HP int32 |
| `heroPosOffset` | World position (`Vec3`) |
| `entityStride` | Bytes between entity slots in the list |

If a patch breaks signatures, open an issue with your `offsets.json` diff.