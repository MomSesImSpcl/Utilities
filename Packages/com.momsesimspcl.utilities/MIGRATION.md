# Migrating from v4 to v5

v5 turns the library into the UPM package `com.momsesimspcl.utilities` with no third-party dependencies. This file lists every removed, replaced or renamed API. It grows with each v5 pull request; sections marked *(PR 1)* come from the restructure.

## Installation *(PR 1)*

| v4 | v5 |
|---|---|
| `.unitypackage` export into `Assets/Plugins/MomSesImSpcl` | Package Manager → *Add package from git URL*: `https://github.com/MomSesImSpcl/Utilities.git?path=/Packages/com.momsesimspcl.utilities` |
| Unity 6000.0+ | Unity 6000.6+ |
| Assembly `MomSesImSpcl` (asmdef GUID `682192562fa5113408a38b895f98338f`, kept) | `MomSesImSpcl.Utilities` |
| Assembly `MomSesImSpclEditor` | `MomSesImSpcl.Utilities.Editor` |
| — | `MomSesImSpcl.Utilities.Odin` and `MomSesImSpcl.Utilities.Odin.Editor`: compiled only when `ODIN_INSPECTOR` is defined |
| Hand-set scripting defines `TMP`, `ANIMATION`, `DOTWEEN`, `FMOD`, `UNITASK`, `ZLINQ`, `NETCODE`, `REWIRED`, `ACTK_IS_HERE`, `STEAMWORKS_NET`, `VR_BUILD` | None. Code that needs an optional Unity package compiles when the package is installed (`versionDefines`): `com.unity.ugui` (FPS, Letterbox, TMP and Selectable extensions), `com.unity.modules.ui` (CameraHelper), `com.unity.modules.animation` (AnimatorExtensions), `com.unity.modules.particlesystem` (ColorOverLifetimeExtensions). |
| Required packages: Mathematics, Collections, Burst, Netcode, TextMeshPro | Required: `com.unity.mathematics` only. |

## Namespaces *(PR 1)*

Every runtime type is now in `MomSesImSpcl.Utilities`; editor types are in `MomSesImSpcl.Utilities.Editor`.

| v4 | v5 |
|---|---|
| `MomSesImSpcl`, `MomSesImSpcl.Attributes`, `MomSesImSpcl.Components`, `MomSesImSpcl.Data`, `MomSesImSpcl.Extensions`, `MomSesImSpcl.Interfaces`, `MomSesImSpcl.Utilities.Comparers`, `MomSesImSpcl.Utilities.Logging` | `MomSesImSpcl.Utilities` |
| `MomSesImSpcl.Editor`, `MomSesImSpcl.Editor.CustomEditors`, `MomSesImSpcl.Editor.PropertyDrawers` | `MomSesImSpcl.Utilities.Editor` |

`MomSesImSpcl.Utilities.Math` and `MomSesImSpcl.Utilities.Console` share their names with `System.Math` and `System.Console`; with both `using System;` and `using MomSesImSpcl.Utilities;` qualify the one you mean.

## Removed types *(PR 1)*

### Third-party bound

| Removed | Dependency |
|---|---|
| `BankExtensions`, `EventInstanceExtensions`, `EventReferenceExtensions`, `ParameterDescriptionExtensions`, `BankReference`, `EventReferenceGuid`, `FMODParameter`, `ParameterLabel`, `SerializedGUID`, `SerializedParameterId`, `EventReferenceComparer`, `FMODHelper` | FMOD |
| `InputActionEventDataExtensions`, `CustomRewiredStandaloneInputModule`, `CustomRewiredStandaloneInputModuleEditor` | Rewired |
| `TweenExtensions`, `CameraShake`, `LightFlicker` | DOTween |
| `UniTaskExtensions` | UniTask |
| `ValueEnumerableExtensions` | ZLinq |
| `ObscuredIntExtensions`, ObscuredXxx support in `AsEnumDrawer` | Anti-Cheat Toolkit |
| `RpcTargetExtensions` | Netcode for GameObjects |
| `PlatformDetector.Platform.SteamDeck` and its detection | Steamworks.NET |
| `RuntimeCodeExecutor`, `ICodeGenerator`, the bundled Roslyn, `System.Collections.Immutable`, `System.Reflection.Metadata` and `System.Runtime.CompilerServices.Unsafe` DLLs | Roslyn |
| `RegexTester`, `Title`, `Rotator`, `Test`, `SerializedSingletonMonoBehaviour<T>` | Odin Inspector |

### Replaced by built-ins

| Removed | Use instead |
|---|---|
| `Randomizer` | `Unity.Mathematics.Random`. Extensions for full-range `long`/`ulong`/`decimal`, `char` and `string` follow in the random-helpers PR. |
| `PrimeNumberUseCase` and the prime seed table | A seed of your choice for `Unity.Mathematics.Random`. |
| `CustomPool<T>`, `ConcurrentCustomPool<T>`, `CustomPoolBase<C,T>`, `ObjectPools`, `PoolWrapperBase<T>`, `ConcurrentPoolWrapperBase<T>`, `StringBuilderPoolWrapper`, `ConcurrentStringBuilderPoolWrapper` | `UnityEngine.Pool.ObjectPool<T>` / `GenericPool<T>` / `ListPool<T>`; for strings `string.Concat` or a `StringBuilder` you own. |
| `MomSesImSpcl.Utilities.Pooling.ArrayPool<T>` (`Get`, `GetConcurrent`, `Return`, `ReturnConcurrent`, `LogArrayBuckets`) | `System.Buffers.ArrayPool<T>.Shared` (`Rent` returns an array of *at least* the requested length). |
| `ArrayExtensions.ReturnToArrayPool`, `ArrayExtensions.ReturnToConcurrentArrayPool`, `ArrayPoolExtensions.Rent` | `ArrayPool<T>.Shared.Return` / `Rent`. |

### Project-specific or unused

| Removed | Note |
|---|---|
| `SingletonMonoBehaviour<T>`, `InitializationMethod` | `CameraHelper` no longer derives from it; it keeps its static `Camera` and `OnAspectRatioChanged` for now. |
| `CustomEventTrigger`, `CustomEventTriggerEditor`, `IFlag` | Use `UnityEngine.EventSystems.EventTrigger`. |
| `SwingingLineRenderer`, `IEventNotifier` | Demo component. |
| `IInit<P>` | Unused. |
| `ConcurrentObservableCollection<T>` | Not thread-safe as written (`ToArray` recursed forever). Wrap a `List<T>` in a lock and raise your own event. |
| `Edge`, `Element`, `LifeCycle` enums | Unused. |
| `NullChecker` | Editor debug helper. |
| `Updater`, `Version.txt` | The update check is gone; the Package Manager shows new versions. |
| `CustomScriptTemplates` | Moves to its own plugin. |
| Shaders `Front Face Only`, `Sprite Shadow`, `StencilReader`, `StencilWriter`; texture `White Pixel` | For sprite masking use `SpriteMask` + `SpriteRenderer.maskInteraction`; for a white texture `Texture2D.whiteTexture`. |
| `DOTween Ease Effects.txt`, `NetworkCallbacksOrder.txt`, `Scripting Define Symbols.txt` | Notes for removed dependencies. |

## Moved *(PR 1)*

| v4 | v5 |
|---|---|
| `SelectableEntry<V>`, `SelectableEntries<V>`, `ReadonlySelectableEntry<V>`, `ReadonlySelectableEntries<V>` | Assembly `MomSesImSpcl.Utilities.Odin` (same namespace, `MomSesImSpcl.Utilities`). |
| `ProgressBar`, `ChildLabelDrawer`, `SerializedTupleDrawer<T>`, `ReadonlySelectableEntryDrawer` | Assembly `MomSesImSpcl.Utilities.Odin.Editor`. |
| `ChildLabelAttribute`, `TupleLabelsAttribute` | Now compiled without Odin too. |
| `RuntimeInitializeOnLoadOrder.txt` | `Documentation~/RuntimeInitializeOnLoadOrder.md` (to be fact-checked). |

## Removed members *(PR 1)*

| Type | Removed | Use instead |
|---|---|---|
| `BoolExtensions` | `Reverse` | `!b` |
| `ByteExtensions` | `AsFloat` | Implicit conversion. |
| `DoubleExtensions` (type removed) | `HasSign` | `d < 0` |
| `FloatExtensions` | `Approximately` | `Mathf.Approximately` |
| `FloatExtensions` | `AsBool`, `AsInt`, `AsUInt` | `f != 0f`, `(int)f` / `Mathf.RoundToInt`, `(uint)f` |
| `FloatExtensions`, `IntExtensions`, `LongExtensions`, `SByteExtensions`, `ShortExtensions` | `HasSign` | `x < 0` |
| `IntExtensions` | `AsBool`, `AsFloat` | `i != 0`, implicit conversion. |
| `Float3Extensions` | `AsVector3`, `WithXYZ` (both overloads) | Implicit `float3` → `Vector3`; `new float3(...)`. |
| `Vector2Extensions` | `Divide(float)`, `Multiply(float)`, `Plus(Vector2)`, `Minus(Vector2)`, `Set(Vector2)`, `ToVector3`, `ToQuaternion`, `WithXY` (both overloads) | Operators, implicit conversion, `Quaternion.Euler`, `new Vector2(...)`. |
| `Vector3Extensions` | `Divide(float)`, `Multiply(float)`, `Plus(Vector3)`, `Minus(Vector3)`, `Set(Vector3)`, `ToVector2`, `ToQuaternion`, `WithXYZ` (both overloads) | Operators, implicit conversion, `Quaternion.Euler`, `new Vector3(...)`. |
| `QuaternionExtensions` | `Multiply(Axis, float)`, `Divide(Axis, float)` | Euler-angle arithmetic wraps at 360°; build the rotation with `Quaternion.Euler` / `AngleAxis`. |
| `ColorExtensions` | `BlendColors(Color, string, float)` | `BlendColors(Color, Color, float)` |
| `ICollectionExtensions` | `LastIndex` | `Count - 1` |
| `IDictionaryExtensions` | `Flatten` (both overloads) | `dict.Values.SelectMany(...)` |
| `IEnumerableExtensions` | `FindIndexParallel` (returned 0 for "no match"), `ToSerializedDictionary` | A loop; `new SerializedDictionary<K,V>(enumerable.ToDictionary(...))`. |
| `IListExtensions` | `Populate` | `ICollectionExtensions.Populate` |
| `StringExtensions` | `RemoveString`, `ToURLString` | `string.Replace(value, string.Empty, comparison)`, `Uri.EscapeDataString`. |
| `UriExtensions` (type removed) | `ToHyperLink` | `uri.OriginalString.ToHyperlink(...)` |
| `GenericExtensions` | `AsBool`, `ToMemoryStream` | `!= null` (or the implicit `bool` of `UnityEngine.Object`); `new MemoryStream(encoding.GetBytes(...))`. |
| `ObjectExtensions` | `As<T>`, `To<T>` | `as T`, `(T)` |
| `ExceptionExtensions` | `CustomMessage` | Throw a new exception with the original as `innerException`. |
| `RectTransformExtensions`, `TransformExtensions` | `ToWorld(Func<...>)` | `transform.TransformPoint(...)` |
| `TransformExtensions` | `GetPointAtDistance`, `Rotation2D`, `LocalRotation2D` | `t.position + t.forward * d`; `Quaternion.Euler`. |
| `ArrayPoolSlice<T>` | Implicit conversions to `int` and `T[]` | `.Size`, `.Array` |
| `Float4Parameter` | Implicit conversions to `Vector2/3/4`, `Quaternion`, `bool` | The fields. |
| `SerializedKeyValuePair<K,V>` | Copy constructor | Structs copy by assignment. |
| `FPSCounter` | Implicit conversions to `float`, `int`, `uint`, `string` | `FloatFPS()`, `IntFPS()`, `ToString()` (the conversions copied the struct and lost the smoothing state). |
| `Math` | `CeilAbsolute` | `Mathf.Ceil(Mathf.Abs(x))` |
| `CombinedBindingFlags` | `PublicInstanceFlattened`, `PublicInstanceFlattenedIgnoreCase`, `NonPublicInstanceFlattened`, `NonPublicInstanceFlattenedIgnoreCase`, `AllInstanceFlattened`, `AllInstanceFlattenedIgnoreCase` | `FlattenHierarchy` only affects static members; use the non-flattened value. |
| `PlatformDetector` | `InputSource`, `GetInputSource`, `TVOSDeviceFamilyOverride` | Read the input actually in use from the Input System. tvOS now always maps to `DeviceFamily.Console`. |
| `PositionViewer` | Odin button `Center` | Returns with the `TransformViewer` rewrite. |

## Behaviour changes *(PR 1)*

- Odin-only inspector attributes (`ReadOnly`, `FoldoutGroup`, `HideLabel`, `InlineProperty`, `ShowIf`, …) were removed from shared types (AngleFinder, Letterbox, Position/RotationViewer, Float4Parameter, HDRColor, InterfaceReference, ReferenceType, SerializedKeyValuePair, SerializedTuple, WeightedShuffleBag). Plain `PropertyDrawer`s replace them in the group PRs. Until then `SerializedTuple` item labels from `[TupleLabels]` are not shown.
- `CameraExtensions.CalculateFrustumPoints` returns a new `Vector3[4]` instead of an array from the removed pool.
- `Filename.EscapeFilename` no longer throws `NullReferenceException` (the v4 pool it used was never created).
