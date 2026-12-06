Collection of extension/utility methods for Unity.

Requires Unity 6000.6 or newer. The only dependency is `com.unity.mathematics`.

## Installation

Package Manager → *+* → *Add package from git URL*:

```
https://github.com/MomSesImSpcl/Utilities.git?path=/Packages/com.momsesimspcl.utilities
```

Reference the `MomSesImSpcl.Utilities` assembly from your asmdef. Editor helpers are in `MomSesImSpcl.Utilities.Editor`; `MomSesImSpcl.Utilities.Odin.Editor` holds an Odin drawer and compiles only when Odin Inspector is installed.

Optional integrations compile only when their plugin is installed, with nothing to set up:

| Assembly | Plugin |
|---|---|
| `MomSesImSpcl.Utilities.Netcode` | Netcode for GameObjects (`com.unity.netcode.gameobjects`) 2.0.0 or newer |

Upgrading from v4: see [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md).
