Collection of extension/utility methods for Unity.

Requires Unity 6000.6 or newer. The only dependency is `com.unity.mathematics`.

## Installation

Package Manager → *+* → *Add package from git URL*:

```
https://github.com/MomSesImSpcl/Utilities.git?path=/Packages/com.momsesimspcl.utilities
```

Reference the `MomSesImSpcl.Utilities` assembly from your asmdef. Editor helpers are in `MomSesImSpcl.Utilities.Editor`; `MomSesImSpcl.Utilities.Odin.Editor` holds an Odin drawer and compiles only when Odin Inspector is installed.

Optional integrations compile only when their plugin is installed:

| Assembly | Plugin |
|---|---|
| `MomSesImSpcl.Utilities.Netcode` | Netcode for GameObjects (`com.unity.netcode.gameobjects`) 2.0.0 or newer |
| `MomSesImSpcl.Utilities.FMOD` | FMOD for Unity as the package `com.fmod.fmod-for-unity` (2.04+) or `com.firelight.fmod-for-unity`, version 2.3.0 or newer. For a folder install in `Assets/Plugins/FMOD` (Asset Store 2.03), add `FMOD` to *Player Settings → Scripting Define Symbols*; remove it again if you remove FMOD. |

Odin Inspector sets `ODIN_INSPECTOR` itself, but the define stays after Odin is removed: remove it from *Scripting Define Symbols* together with Odin, or `MomSesImSpcl.Utilities.Odin.Editor` fails to compile. `[AsEnum]` also works on Anti-Cheat Toolkit's ObscuredXxx integer fields, with no setup. The other plugin helpers of v4 were dropped; MIGRATION.md (*Third-party integrations*) lists what to use instead.

Upgrading from v4: see [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md).
