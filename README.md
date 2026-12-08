# MomSesImSpcl Utilities

Extension methods, data types, components and editor helpers for Unity, as the UPM package `com.momsesimspcl.utilities`. Everything is in the `MomSesImSpcl.Utilities` namespace (editor code in `MomSesImSpcl.Utilities.Editor`).

## Contents

All paths are under [`Packages/com.momsesimspcl.utilities`](Packages/com.momsesimspcl.utilities).

| Area | Where |
|---|---|
| Numeric, vector, quaternion and color extensions (`FloatExtensions`, `Vector3Extensions`, `ColorExtensions`, …) | `Runtime/Extensions` |
| Collection, string and reflection extensions (`IListExtensions`, `SpanExtensions`, `StringExtensions`, `TypeExtensions`, …) | `Runtime/Extensions` |
| Unity object and UI extensions (`TransformExtensions`, `CameraExtensions`, `GameObjectExtensions`, `RectTransformExtensions`, TMP and Selectable helpers) | `Runtime/Extensions` |
| Data types: `SelectableList`, `Optional`, `SerializedTuple`, `ShuffleBag`, `WeightedShuffleBag`, `ObservableDictionary`, `PooledArray`, `InterfaceReference`, … | `Runtime/Data` |
| Utilities: random helpers on `Unity.Mathematics.Random` (`SharedRandom`, `RandomExtensions`), `MathUtility`, `Easing`, `DebugDraw`, `PlayerLoopHelper`, `PlatformDetector`, logging (`UnityLogger`, `RichTextColor`) | `Runtime/Utilities` |
| Components: `Letterbox`, `CameraHelper`, `FPS`, `TransformViewer`, `EditorComponent`, `InspectorComment`, … | `Runtime/Components` |
| Attributes and editor helpers: `[AsEnum]`, `[ChildLabel]`, `[ElementName]`, `[TupleLabels]`, drawers for `Optional`, `SelectableList` and `InterfaceReference`, the editor `ProgressBar`, build-time stripping of `EditorComponent`s | `Runtime/Attributes`, `Editor` |

## Requirements and installation

Unity 6000.6 or newer. The only required dependency is `com.unity.mathematics`.

Package Manager → *+* → *Add package from git URL*:

```
https://github.com/MomSesImSpcl/Utilities.git?path=/Packages/com.momsesimspcl.utilities
```

To pin a release, add its tag:

```
https://github.com/MomSesImSpcl/Utilities.git?path=/Packages/com.momsesimspcl.utilities#v5.0
```

## Assemblies and optional integrations

Reference `MomSesImSpcl.Utilities` from your asmdef, and `MomSesImSpcl.Utilities.Editor` for the editor helpers. Code that needs an optional Unity package (uGUI/TextMeshPro, Animation, Particle System) compiles when that package is installed.

Optional integrations compile only when their plugin is installed:

| Assembly | Plugin |
|---|---|
| `MomSesImSpcl.Utilities.Netcode` | Netcode for GameObjects (`com.unity.netcode.gameobjects`) 2.11.0 or newer; older versions don't compile on Unity 6000.6 |
| `MomSesImSpcl.Utilities.FMOD` | FMOD for Unity as the package `com.fmod.fmod-for-unity.v204` (the 2.04 tarball from fmod.com), `com.fmod.fmod-for-unity` or `com.firelight.fmod-for-unity`, version 2.3.0 or newer. For a folder install in `Assets/Plugins/FMOD` (Asset Store 2.03), add `FMOD` to *Player Settings → Scripting Define Symbols*; remove it again if you remove FMOD. |
| `MomSesImSpcl.Utilities.Odin.Editor` | Odin Inspector (`ODIN_INSPECTOR`): a `[ChildLabel]` drawer for Odin. Odin sets the define itself, but it stays after Odin is removed: remove it from *Scripting Define Symbols* together with Odin, or this assembly fails to compile. |

`[AsEnum]` also works on Anti-Cheat Toolkit's ObscuredXxx integer fields, with no setup. The other plugin helpers of v4 were dropped; [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md) (*Third-party integrations*) lists what to use instead.

## Design rules

The code follows the [Unity-Performance](https://github.com/MomSesImSpcl/Unity-Performance) rules: zero GC allocations on hot paths, and Unity or .NET built-ins first, so a helper exists only where the platform has none.

With that plugin installed in Claude Code, its `find_helper` tool indexes this package like the rest of a Unity project, and its opt-in helper promotion (`unity-perf.json`) adds new project-agnostic helpers to this package through PRs.

## Tests

Open the repository root in Unity (it is a Unity project with the package embedded) and run *Window → General → Test Runner*:

- **EditMode:** `MomSesImSpcl.Utilities.Tests.Editor`, plus `MomSesImSpcl.Utilities.Tests.Performance` when `com.unity.test-framework.performance` is installed.
- **Integrations:** `MomSesImSpcl.Utilities.FMOD.Tests` (EditMode) and `MomSesImSpcl.Utilities.Netcode.Tests` (PlayMode) compile only when FMOD or Netcode for GameObjects is installed in the project.

To run them in another project, add `"testables": ["com.momsesimspcl.utilities"]` to its `Packages/manifest.json`.

## Contributing

One pull request per helper group (for example, numeric extensions or data types). List every rename, removal and behaviour change in [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md), and add tests for new logic.

## Upgrading from v4

See [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md) for every API change and the upgrade steps, and [CHANGELOG.md](Packages/com.momsesimspcl.utilities/CHANGELOG.md) for the changes per version.

## License

[MIT](LICENSE).
