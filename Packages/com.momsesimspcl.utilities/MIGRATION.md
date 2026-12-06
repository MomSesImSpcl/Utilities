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

## Numeric, vector, quaternion and color extensions *(group A PR)*

`[MethodImpl(AggressiveInlining)]` was removed from these files: it was applied without measurements.

### Renamed

| v4 | v5 | Note |
|---|---|---|
| `BoolExtensions.AsSignedInt` | `ToSign` | Same result: `true` 1, `false` -1. |
| `RectExtensions.Extends` | `Extents` | Matches `Bounds.extents`. |
| `Vector2Extensions.Angle`, `Vector3Extensions.Angle` | `ScreenHeadingTo` | Heading of `target - origin` with Y pointing down; not the angle between two directions like `Vector2.Angle`. |
| `Vector2Extensions.Direction`, `Vector3Extensions.Direction` | `OffsetTo` | Returns `target - origin`, not normalized. |
| `Greater`, `Smaller` (Vector2, Vector3) | `AnyGreaterThan`, `AnyLessThan` | True when any component compares true. |
| `GetBiggest`, `GetSmallest` (Vector2, Vector3) | `ComponentMax`, `ComponentMin` | Seeded from the first element (v4 seeded with 0); throw `InvalidOperationException` on empty input; new `ReadOnlySpan<T>` overloads that don't allocate. |
| `Float3Extensions.ToQuaternion` | `EulerDegreesToQuaternion` | Unity's Z, X, Y order. |
| `NumericEnumerator` | `IntEnumerator`, `LongEnumerator` | `Current` is `int` for `int` and `Range`, `long` for `long`. |

### Removed

| Removed | Use instead |
|---|---|
| `FloatExtensions.Clamp` | `Mathf.Clamp` |
| `Float3Extensions.Normalize` | `math.normalize`, or `math.normalizesafe` for zero vectors. |
| `Vector2Extensions.Diagonal` | `Vector2.magnitude` |
| `Distance` (Vector2, Vector3) | `Vector2.Distance`, `Vector3.Distance` |
| `Multiply(Vector2)`, `Multiply(Vector3)` | `Vector2.Scale`, `Vector3.Scale` |
| `PlaneExtensions.ProjectPointOnPlane` (type removed) | `Plane.ClosestPointOnPlane`. v4 had the sign of `distance` wrong. |
| `ColorExtensions.BlendColors(Color, Color, float)` | `Color.LerpUnclamped(a, b, t)`; v4 returned a hex string without alpha. |
| `ColorExtensions.ByteToFloat` | `Color32` and its implicit conversion to `Color`. |
| `ColorExtensions.ToHex` | `"#" + ColorUtility.ToHtmlStringRGB(color)`; v4 didn't clamp HDR values. |
| `QuaternionExtensions.WithXYZ` | `Quaternion.Euler(x, y, z)`; the receiver was ignored. |
| `foreach` over `byte`, `sbyte`, `short`, `ushort`, `uint` (types `ByteExtensions`, `SByteExtensions`, `ShortExtensions`, `UShortExtensions`, `UIntExtensions` removed) | Cast to `int`, or a `for` loop. |

### Changed signatures

| v4 | v5 |
|---|---|
| `Vector2.Clamp(xMin, xMax, yMin, yMax)` | `Clamp(Vector2 min, Vector2 max)` |
| `Vector2.GetPointAround(Vector3 direction, radius, angle, visualize)` | `GetPointAround(radius, angleDegrees)`: a 2D circle, angle counter-clockwise from +X. v4 built a 3D offset and dropped Z, which shrank the radius. |
| `Vector3.GetPointAround(direction, radius, angle, visualize)` | `GetPointAround(normal, radius, angleDegrees)`: the editor visualization is gone (call `Draw.Angle` yourself); a zero normal throws `ArgumentException` instead of logging. |
| `TrimTrailingZero(string format)`, `TrimTrailingZero(CultureInfo, string format)` | `TrimTrailingZero(IFormatProvider provider = null)`. Prints every significant fractional digit; integer zeros stay (`100` was `"1"`), the culture's separator is used (de-DE gave `"5,"`), and `float` no longer prints binary noise. |
| `IntExtensions.AsEnum<T>() where T : Enum` | `where T : unmanaged, Enum`. 1-, 2- and 8-byte enums now get the right value (v4 read past the `int` for `long` enums). |
| `Vector3.HasReachedTarget(..., float _PercentageOffset)` | Parameter renamed `_Fraction`. |
| `float.Oscillate(speed, amplitude, invert, noise, sineFrequency)` | `Oscillate(float time, in OscillationSettings settings)`, using the X axis of the settings. |
| `Vector2.Oscillate(speed, xAmp, yAmp, ...)`, `Vector2.Oscillate(startTime, speed, ...)` | `Oscillate(float time, in OscillationSettings settings)` |
| `Vector3.Oscillate(speed, xAmp, yAmp, ...)`, `Vector3.Oscillate(startTime, speed, ...)` | `Oscillate(float time, in OscillationSettings settings)`. Z now oscillates too; set `Amplitude.z` to 0 to keep it still. |
| `float3.Oscillate(realtimeSinceStartup, startTime, speed, fadeIn, ...)` | `Oscillate(float time, in OscillationSettings settings)` |

`time` is the seconds since the oscillation started; nothing reads `Time.realtimeSinceStartup` any more. `OscillationSettings` is serializable, so it can be set in the Inspector; start from `OscillationSettings.Default` (a `default` instance never moves).

### Changed behaviour

- `foreach (var i in n)` over `int` and `long` yields `0` to `n - 1`. v4 yielded `1` to `n`, and an end of `long.MaxValue` never stopped.
- `foreach (var i in a..b)` yields `a` to `b - 1`; the end is exclusive, like C# ranges. v4 included `b`.
- `foreach` over a `Range` with an index counted from the end (`^`), including an open end (`a..`), throws `ArgumentException`; v4 ignored the `^`. Use the new `Range.Iterate(int length)`: `(^3..).Iterate(10)` yields 7, 8 and 9.

### Fixed

- `Vector3Extensions.Max` returned `x`; it now returns the largest component.
- `QuaternionExtensions.WithZ` set the Y angle.
- `QuaternionExtensions.WithXY`/`WithXZ`/`WithYZ` set the angles one after another, so Unity's re-decomposition changed the result for X past 90°. They now build one `Quaternion.Euler`.
- `QuaternionExtensions.Plus`/`Minus`/`Set` read `eulerAngles` once; `Plus`/`Minus` on `Axis.Y` and `Axis.Z` are exact `AngleAxis` rotations.
- `Vector3Extensions.Get3DLookAtRotation` returned NaN when the direction was parallel to `Vector3.right` and the up vector.
- `float.Oscillate` negated the value itself when inverted, and shrank the amplitude by the value's size. It now adds an offset within `±Amplitude.x`.
- `float3.Oscillate` returned NaN without a fade-in (division by a zero duration), and its noise was biased because `snoise` is already `-1` to `1`.
