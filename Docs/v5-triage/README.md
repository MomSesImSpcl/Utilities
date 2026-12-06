# Utilities v5.0 triage

Review list for rebuilding this repo as the UPM package `com.momsesimspcl.utilities` (namespace `MomSesImSpcl.Utilities`), v5.0.

Target: Unity 6000.6.11f1, C# 9, .NET Standard 2.1. The package must work in any Unity project, for any user, with no third-party dependencies (Odin, FMOD, Rewired, DOTween, UniTask, ZLinq, Anti-Cheat Toolkit, Netcode, Steamworks). Code must follow the [Unity-Performance](https://github.com/MomSesImSpcl/Unity-Performance) rules.

Nothing in the source is changed by this PR. Every finding comes from reading the code: nothing was compiled or run. Points marked **verify** depend on Unity or .NET behaviour that still has to be confirmed in the editor.

## Verdicts

| Verdict | Meaning |
|---|---|
| keep | Fine as is (still gets a test). |
| modernize | Keep, with the named improvement (bug, allocation, boxing, API shape, docs). |
| replace | A Unity or .NET built-in already does it; the built-in is named. |
| drop | Third-party bound, project-specific, dead, or a wrapper that adds nothing. |
| decide | Needs the owner's choice; the choice is described. |

`BUG:` marks a real defect, with the input that triggers it.

## Files

| File | Scope | Rows | BUG marks |
|---|---|---|---|
| [A-numeric-vector.md](A-numeric-vector.md) | Numeric, vector, quaternion, color extensions | 128 | 23 |
| [B-collections-strings.md](B-collections-strings.md) | Collection, string, reflection, enum, misc extensions | 124 | 31 |
| [C-unity-objects.md](C-unity-objects.md) | Transform, GameObject, Camera, Material, UI extensions; third-party extensions | 61 | 15 |
| [D-data.md](D-data.md) | `Data/` types: serialized dictionary, shuffle bags, observable collections | 85 | 23 |
| [E-utilities.md](E-utilities.md) | `Utilities/`: pooling, random, math, logging, PlayerLoop | 126 | 38 |
| [F-components-editor-misc.md](F-components-editor-misc.md) | Components, attributes, drawers, editor, shaders, script templates, asmdefs | 64 | 23 |

Rows group overloads. Each file ends with its own summary and top improvements.

## Cross-cutting decisions

These come up in several files. Decide them first; the per-file verdicts follow them.

| # | Topic | Choice |
|---|---|---|
| 1 | Unity package dependencies | Depend on `com.unity.mathematics` / `com.unity.collections` / `com.unity.burst` (keep the `float3` etc. helpers), or stay engine-only and drop them. A middle way: `versionDefines` so those helpers compile only when the package is installed. |
| 2 | Random number source | One seeded, injectable generator with one inclusive/exclusive contract, replacing `Randomizer` and the per-call `new System.Random()`. Backing: `System.Random`, `UnityEngine.Random` (global state) or `Unity.Mathematics.Random` (ties to #1). |
| 3 | Pools | Replace the custom pools and wrappers with `UnityEngine.Pool` and `System.Buffers.ArrayPool<T>.Shared` (recommended in E: the custom ones have double-return and thread-safety bugs, and `ObjectPools.StringBuilderPool` is never assigned), or keep a custom one for a named reason. |
| 4 | Reflection helpers | Keep as public API (then cached, IL2CPP stripping documented) or drop. The unsafe `GetPointer` family is recommended for drop. |
| 5 | Rich-text and debug formatters | `Bold`/`Italic`/`Color` string helpers, `PrettyJson`/`PrintPretty`: public, internal, or drop. |
| 6 | Components in scope | CameraShake, Letterbox, LightFlicker, SwingingLineRenderer, AngleFinder: general helpers or project/demo code. Dropping the singletons breaks CameraHelper, CameraShake and Letterbox. |
| 7 | CustomScriptTemplates | Separate package, or drop. As written it cannot work as a UPM package (it writes into its own folder). |
| 8 | Shaders | Keep (pipeline-guarded with `PackageRequirements`) or drop; the stencil pair has a built-in replacement (`SpriteMask`). |
| 9 | Mathfx licence | Parts come from the Unify community wiki. Check its licence before publishing under MIT, or rewrite / replace with built-ins. |
| 10 | Odin-only data types | Selectable entries, SerializedTuple, TupleLabels: rewrite with plain PropertyDrawers or drop. |
| 11 | Smaller API choices | `Corner` enum vs Unity's `TextAnchor`; `Axis`/`Operation` enum operations; the `Oscillate` family. |

## After the decisions

1. Restructure PR: UPM layout (`package.json`, `Runtime/`, `Editor/`, `Tests/`), all drops applied, Roslyn DLLs and the update check removed, asmdefs without third-party references.
2. One PR per helper group (same extended type or concern) applying the modernize/replace verdicts, each with EditMode tests run locally.
3. A `MIGRATION.md` for v4 users, built from the drop and replace verdicts.
