# Triage E: Utilities (44 files)

Scope: `Assets/Plugins/MomSesImSpcl/Scripts/Utilities/**`. Target: Unity 6000.6.11f1, C# 9, .NET Standard 2.1, package `com.momsesimspcl.utilities`.
Verdicts: keep / modernize / replace / drop / decide. "BUG:" = real defect with failing input. "verify:" = not confirmed, check before acting.

## Axis.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Axis (enum) | modernize | Make it `[Flags]` (X=1, Y=2, Z=4, XY=X\|Y, …) so callers test bits instead of switching over 7 cases. Breaking value change, acceptable for v5; used by Vector2/3 and Quaternion extensions. |

## Benchmark.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Benchmark (struct; GetTime, GetSeconds … GetTicks) | modernize | Keep the zero-alloc `using` scope timer on `Stopwatch.GetTimestamp`, but expose the elapsed value instead of only `Debug.Log`. `default(Benchmark)` measures from timestamp 0. Off hot paths only. |
| GetTimeAndMemory | modernize | `GC.GetTotalMemory(false)` is process-wide (all threads) and can go negative after a GC; the forced `GC.Collect` + `WaitForPendingFinalizers` in the ctor stalls the frame. verify: `GC.GetAllocatedBytesForCurrentThread` on Unity Mono/IL2CPP, else a `ProfilerRecorder`. |
| Run(Action / Func<Task>) | replace | Unity Performance Testing (`com.unity.test-framework.performance`, `Measure.Method`; decide: Unity package) gives warm-up, iterations and GC counts on the main thread. Bugs below. |
| Run: busy guard | replace | BUG: `finally` resets `benchmarkIsRunning` as soon as `Task.Run` returns, before the task finishes, so a second `Run` starts concurrently; the try/catch never sees task exceptions. |
| Run: cancellation | replace | BUG: `ThrowIfCancellationRequested` is caught inside the loop and the loop continues, so `CancelBenchmark` logs "Benchmark was canceled." once per remaining iteration (up to 1,000,000) instead of stopping. |
| Run: threading | replace | BUG: `_Func` runs on a thread-pool thread, so any Unity API call in it throws (main thread only), and timings include thread-pool scheduling. Allocates 2 × 8 MB (`long[1_000_000]` × 2) per run at default settings. |
| static state | modernize | `benchmarkIsRunning` / `cancelBenchmark` survive Enter Play Mode without domain reload; a run alive at play-mode exit keeps running and the flag stays set. Needs a `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` reset that cancels. |

## CombinedBindingFlags.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CombinedBindingFlags (enum) | modernize | Use a static class of `const BindingFlags` so callers need no cast; keep only the combinations the package uses. |
| NonPublicInstanceFlattenedIgnoreCase | modernize | BUG: defined as `NonPublicInstance \| NonPublicInstanceIgnoreCase`, missing `FlattenHierarchy` (copy-paste error). |
| *InstanceFlattened* members | drop | `FlattenHierarchy` only affects static members, so every Instance…Flattened value behaves like its non-flattened twin. |
| AllInstDeclaredIgnoreCase | modernize | Name says Instance but the value also contains static members; rename `AllDeclaredIgnoreCase`. |

## Corner.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Corner (enum) | decide | Nine positions including centers are anchors, not corners; `UnityEngine.TextAnchor` has the same members in the same order. Owner: replace with `TextAnchor`, or keep and rename to `Anchor`. Only CornerExtensions uses it. |

## CustomRewiredStandaloneInputModule.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomRewiredStandaloneInputModule | drop | Rewired dependency. Also BUG: NRE in `SendMoveEventToSelectedObject` when `eventSystem.currentSelectedGameObject` is null or has no `Selectable`. |

## Dimension.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Dimension (enum) | keep | Small, used by CameraHelper; `Both = 0` gives a meaningful default. |

## Direction.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Direction (enum) | keep | Used across extensions; no 6-way engine equivalent (`MoveDirection` is 4-way + None). |

## Draw.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Draw (class) | modernize | Add `[Conditional("UNITY_EDITOR")]` (or a define) so release builds skip the loops; `Debug.DrawLine` does nothing there but the math still runs. Rename `DebugDraw`. |
| Circle | modernize | BUG: starts at 1° and ends at 360°, so the 0°→1° segment is never drawn (gap). 360 lines per call; make the segment count a parameter. |
| Sphere | modernize | 36 × 19 iterations × 4 `Quaternion.Euler` = 2,736 lines per call; the phi loop runs to 90° then draws to 100°, overshooting the pole. Draw 3 great circles like `Gizmos.DrawWireSphere`, or take a segment count. |
| Spheres(IEnumerable<Vector3>) | modernize | Interface enumeration boxes a `List<T>` struct enumerator (1 alloc per call); take `ReadOnlySpan<Vector3>` or `IReadOnlyList<Vector3>`. |
| Square(Vector2 …) | modernize | Vector2 corners draw only at z = 0; take Vector3 or a `Rect`. |
| Angle | keep | Fine debug helper (depends on the `GetPointAround` extension). |

## Edge.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Edge (enum) | drop | No usages in the library. |

## Element.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Element (enum) | drop | No usages (the IEnumerableExtensions match is an anonymous-type property named `Element`). |

## EventReferenceComparer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| EventReferenceComparer | drop | FMOD dependency. |

## Filename.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Filename (class) | decide | Reversible filename escaping is niche; owner decides if it belongs. If kept, rename `FilenameEscaper` and fix the bugs below. |
| static initializer | modernize | BUG: the type initializer calls `StringBuilderPoolWrapper.Append`, which uses the never-initialized `ObjectPools.StringBuilderPool` → NRE → `TypeInitializationException`; the whole class is unusable until someone assigns the pool. |
| EscapeFilename | modernize | BUG: the wrapper `$` is not itself escaped, so "a$41$b" escapes to itself and unescapes to "aAb" (not reversible). Same uninitialized-pool NRE. |
| UnescapeFilename | modernize | BUG: any `$…$` with non-hex text (e.g. "$name$.txt") throws `FormatException` from `Convert.ToInt32`. Builds a pooled pattern string per match. |
| InvalidFilenameCharacters | modernize | `Path.GetInvalidFileNameChars()` is platform-specific (verify: only '\0' and '/' on macOS/Linux under Unity's runtime), so a name escaped on macOS can still be invalid on Windows. Use a fixed cross-platform set. |

## FMODHelper.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| FMODHelper | drop | FMOD dependency, editor-only. |

## FPSCounter.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| FPSCounter (struct) | modernize | Split into `Update(float unscaledDeltaTime)` called once per frame plus a read-only `Fps` property; reads must not mutate. Use `Mathf.RoundToInt` instead of the Unity.Mathematics dependency. |
| implicit operators (float, int, uint, string) | drop | BUG: the operators take the struct by value, so the smoothing update is lost; on a counter that is only read through them every conversion returns 10× the real FPS (1 / (dt × 0.1)). |
| FloatFPS / IntFPS | modernize | BUG: every call advances the average, so reading twice per frame double-weights that frame; starts at deltaTime 0, so the first frames read up to ~10× too high. The per-frame EMA factor makes smoothing frame-rate dependent. |
| ToString | modernize | Allocates a string per call; a per-frame label should update only when the int changes (or use TMP's non-allocating `SetText` with a number; verify overload). |

## LifeCycle.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| LifeCycle (enum) | drop | No usages; incomplete (no Update/LateUpdate/FixedUpdate) and `OnValidate` is editor-only. |

## Math.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Math (class) | modernize | Rename (e.g. `MathUtility`): `Math` collides with `System.Math` under `using System;`. Remove blanket `AggressiveInlining` (only where a measurement shows it matters). Unity.Mathematics dependency: decide. |
| Approximately(Vector3, Vector3, float) | keep | Squared-distance check, no sqrt; name the parameter `_Tolerance`. |
| Approximately(float, float) | replace | `Mathf.Approximately` (same formula). This copy uses `float.Epsilon` where Mathf uses its own Epsilon (differs on ARM flush-to-zero; verify). |
| Approximately(double, double) | keep | No built-in double equivalent. |
| CeilAbsolute | drop | One-liner `Mathf.Ceil(Mathf.Abs(x))`. |
| CeilNormal | replace | `math.sign` (decide: Unity.Mathematics) or `Math.Sign` (int result, throws on NaN). `Mathf.Sign(0)` returns 1, so it is not a drop-in. |
| DecibelToLinear | modernize | BUG: returns `dB × 10^(dB/20)` instead of `10^(dB/20)`: 0 dB → 0 (should be 1), −6 dB → −3 (negative gain). |
| LinearToDecibel | modernize | Negative input → NaN; values just above 0 go far below the −144 dB used only for exactly 0. Clamp first: `20 × log10(max(x, 1e-7f))`. |
| GetBigger | replace | `Math.Max` / `Mathf.Max`. |
| GreatestCommonDivisor | keep | Fine; result sign follows the inputs and `int.MinValue` overflows, so document or take `Math.Abs`. |
| NearestPointLine | replace | `_LineStart + Vector3.Project(_Point - _LineStart, _LineEnd - _LineStart)`. BUG: start == end → `math.normalize(0)` returns NaN; the divide by dot(dir, dir) is always 1. |
| NearestPointClamped | modernize | Use t = Clamp01(Dot(p − a, ab) / ab.sqrMagnitude) with a zero-length guard; same NaN BUG for zero-length segments. |
| SignedToUnsignedAngle | replace | `Mathf.Repeat(angle, 360f)`. |
| UnsignedToSignedAngle (float, Vector3) | replace | BUG: inputs below −180 are not wrapped (−270 returns −270, expected 90). `Mathf.DeltaAngle(0f, angle)` returns [−180, 180]. |

## Mathfx.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| MathFx (class) | modernize | File `Mathfx.cs` vs class `MathFx`; rename both to `Easing`. Rebuild as float → float curves (`float BounceOut(float t)`) and let callers use `Vector3.LerpUnclamped(a, b, Ease(t))`, which removes the Vector2/Vector3 copies. |
| license of the formulas | decide | BErp, Bounce, CLerp, Hermite, SinErp, CosErp match the Unify Community wiki "Mathfx" script; verify its license (wiki content is CC BY-SA) before publishing in a public package. |
| BErp / Bounce / SinErp / CosErp | modernize | Keep as easing curves only; Bounce uses 6.28 instead of 2π. |
| CLerp | replace | `Mathf.LerpAngle`. |
| Hermite | replace | `Mathf.SmoothStep(from, to, t)` (clamps t; this copy does not). |
| Lerp | replace | `Mathf.LerpUnclamped`. |
| SmoothSin | modernize | BUG (verify intent): t = 0 returns `_End` (sin(π/2) = 1), and `Mathf.Lerp` clamps the negative half of the wave, so half the cycle sits flat at `_Start`. |
| SmoothClamp (all overloads) | modernize | BUG: returns the normalized 0..1 smoothstep value, not a value in [Min, Max] (SmoothClamp(5, 0, 10) = 0.5); Min == Max → NaN. |
| Damp (all overloads) | modernize | Frame-rate independent only if `_Speed` is deltaTime; rename `_DeltaTimeSeconds`. Only the float overload snaps; Quaternion uses Lerp, not Slerp; `math.lerp` pulls in Unity.Mathematics for nothing. |

## NullChecker.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| NullChecker | drop | Editor-only Expression/reflection debug helper, out of scope. BUGs: static method calls are always reported "null" (`Object` is null for static calls); BinaryExpression operands are evaluated twice (side effects); a ParameterExpression compiles an unbound lambda that always throws, so every parameter is reported null. |

## NumericEnumerator.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| NumericEnumerator (+ `GetEnumerator` extensions on int, byte …) | decide | `foreach (var i in 10)` is a style choice; a `for` loop is clearer and as fast. Owner decides; if kept, fix below. |
| number constructors | modernize | Yields 1..N inclusive, unlike a `for` loop's 0..N−1; surprising. Negative ends yield nothing. |
| Range constructor | modernize | BUG: from-end indices are ignored (`^1` treated as 1) and End is inclusive, contrary to C# `Range` (0..3 yields 4 values, C# convention is 3). |

## Operation.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Operation (enum) | keep | Used by Vector2/3 and Transform extensions; keep if those survive. |

## PlatformDetector.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PlatformDetector (class) | modernize | Rebuild on runtime APIs (`Application.platform`, `Application.isEditor`, `Application.isMobilePlatform`, `Application.isConsolePlatform`, `SystemInfo.deviceType`) instead of an `#if` chain. |
| GetCurrentPlatform | modernize | BUG: in the Editor the active build target's define (`UNITY_STANDALONE_WIN`, `UNITY_ANDROID` …) wins, so `Platform.Editor` is almost never returned. verify: Dedicated Server builds also define `UNITY_STANDALONE_*`, making the `UNITY_SERVER` branch unreachable; `UNITY_WSA` without `ENABLE_WINMD_SUPPORT` outside the Editor has no return (compile error); `RuntimePlatform.XboxOne` is obsolete in Unity 6. |
| SteamDeck branch | drop | Steamworks.NET dependency. If wanted, detect without it (verify: Steam sets env var `SteamDeck=1`). |
| GetCurrentDeviceFamily | modernize | BUG (verify): the WebGL branch imports `IsMobileDevice` from `__Internal`, but no .jslib in the library defines it → WebGL link error. verify: `Application.isMobilePlatform` reports mobile browsers on WebGL in Unity 6. |
| GetInputSource / InputSource | drop | Device family does not tell the input in use (desktop + gamepad, touch laptops); the Input System's last-used device does. `#if VR_BUILD` leaves unreachable code. |
| TVOSDeviceFamilyOverride | drop | Globally writable static (rule violation); survives Enter Play Mode without domain reload. |

## PlayerLoopHelper.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PlayerLoopHelper (class) | keep | Real gap: Unity has no add/remove helper for `PlayerLoop`. |
| AddStaticLoop | modernize | No duplicate check (adding twice runs twice); searches only top-level phases and always appends at the end of the phase; return `bool` (TryAdd) instead of `Debug.LogError`. |
| play-mode lifecycle | modernize | verify: custom systems stay in the player loop after exiting Play Mode (and keep running in Edit Mode); with domain reload off every Play adds another copy. Remove on `Application.quitting` / `EditorApplication.playModeStateChanged`, or reset in SubsystemRegistration. |
| RemoveStaticLoop | modernize | Manual shift loop → `Array.Copy`; same TryRemove pattern. |
| PrintCurrentPlayerLoops | modernize | `_OnlyUnityLoops` actually means "top level only"; string `+=` is O(n²) (editor-only, minor). Use a StringBuilder with indentation. |

## PrimeNumberUseCase.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PrimeNumberUseCase (enum) | drop | Folklore categories; 6 of the 40 "prime" seeds in Randomizer are not prime (19349663 = 41 × …, 600029, 2653589, 16807 = 7⁵, 324161900 is even, 600001). Goes with `Randomizer.GetSeed`. |

## Randomizer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Randomizer (class) | modernize | Replace static shared state with an instance RNG struct (explicit seed, one algorithm, documented inclusive-min / exclusive-max), or wrap `Unity.Mathematics.Random` (decide: Unity package). `UnityEngine.Random` is main-thread global state; `System.Random` is not thread-safe. |
| shared static `System.Random` | modernize | BUG: used from several threads it corrupts its state (verify on Unity's Mono: can return 0 forever). |
| Func properties (Bool, Byte … String) | drop | `Bool` / `Char` are method-group conversions, so each read allocates a new delegate in C# 9; no value over method groups. |
| GetByte / GetSByte / GetShort / GetUShort | modernize | Max is inclusive here but exclusive in GetInt/GetUInt/GetLong/GetULong; pick one contract. |
| GetInt / GetUInt / GetLong / GetULong | modernize | BUG: Min == Max → `MaxValue % 0` → `DivideByZeroException`. BUG: defaults never return MaxValue (exclusive), unlike GetByte. The rejection sampling itself is unbiased. |
| GetFloat | modernize | BUG: defaults (float.MinValue, float.MaxValue) overflow `_Max - _Min` to +Infinity, so `Randomizer.Float()` always returns +Infinity. Separate xorshift32 seeded from `DateTime.Ticks` sticks at 0 forever if the low 32 bits are 0; `seed × 2⁻³²` can round to 1.0, so Max is sometimes returned. |
| GetDouble | modernize | BUG: when `_Max - _Min` overflows (e.g. −1e308..1e308) it returns raw random bit patterns, which can lie outside [Min, Max] and are not uniform. `_Max - double.Epsilon` equals `_Max` for normal values, so the exclusive guard does nothing. |
| GetDecimal | modernize | BUG: full-range path fills each 32-bit part from `random.Next()` (31 bits) with a uniform scale, heavily skewed; ranged path has only double precision and `_Max - _Min` throws `OverflowException` for spans above decimal.MaxValue. |
| GetChar / GetString | modernize | BUG: `GetChar` returns any UTF-16 unit including lone surrogates (0xD800–0xDFFF), so `GetString` builds invalid strings. Static `StringBuilder` is not thread-safe. Take an alphabet parameter. |
| PrimeNumberSeeds / GetSeed | drop | Public `ReadOnlyDictionary` of mutable `int[]` (anyone can change the primes); XOR of products mixes poorly. Deterministic seeds need a fixed hash (e.g. `math.hash`, decide), not `System.HashCode` (randomized per process on .NET Core; verify on Unity Mono/IL2CPP). |

## RegexTester.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| RegexTester | drop | Odin dependency; editor test UI for string extensions. |

## RuntimeCodeExecutor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| RuntimeCodeExecutor | drop | Odin + ~12.5 MB Roslyn DLLs + editor-only arbitrary code execution; not a general helper. If wanted, a separate editor-only package. BUGs: each run `Assembly.Load`s a new assembly that is never unloaded (leaks until domain reload, forever with it off); a null-returning lambda turned into `TaskCanceledException` is used as control flow; verify: `codeGenerator.Interface` (a UnityEngine.Object) is used inside `Task.Run` off the main thread. |
| removing the Roslyn DLLs | decide | verify that `init` accessors (PoolWrapperBase, ConcurrentPoolWrapperBase) still compile: the only `IsExternalInit` found ships inside Microsoft.CodeAnalysis.dll; Unity may need a package-internal one (moot if those types are dropped). |

## TimeResolution.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| TimeResolution (enum) | modernize | Only Benchmark uses it; follows Benchmark. Doc bug: `NanoSeconds` summary says microseconds; .NET naming is `Milliseconds` / `Microseconds` / `Nanoseconds`. |

## Title.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Title | drop | Odin-only inspector decoration. |

## Comparers/AscendingComparer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| AscendingComparer<T,C> | modernize | Merge with DescendingComparer into one `KeyComparer<T,TKey>` with a `descending` flag; use `Comparer<TKey>.Default` instead of `C : IComparable<C>` (null reference keys throw today). Passing the struct to `Array.Sort` / `List.Sort` boxes it once per sort; the key selector runs twice per comparison, so precompute keys (`Array.Sort(keys, items)`) for expensive selectors. |
| XML docs | modernize | Constructor doc names DescendingComparer, and `<returns>` describes descending order. |

## Comparers/DescendingComparer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| DescendingComparer<T,C> | modernize | Merge (see AscendingComparer). Swapping the arguments is the right way (negating the result breaks for int.MinValue). |

## Logging/CallerInfo.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CallerInfo (class) | decide | Owner: does the package ship logging helpers? Unity's console already links stack traces. If kept, make it a `readonly struct` that formats lazily; today each call allocates the object plus an interpolated string (not for hot paths). |
| FormatCallerInfo | modernize | Uses the file name as the class name (wrong for partial or nested types, or files named differently). Hyperlink depends on the `ToHyperlink` extension. |

## Logging/Console.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Console.Clear | modernize | Keep (no public API for it), but rename (clashes with `System.Console`), move to an Editor asmdef, cache the `MethodInfo`, and report clearly instead of `!` → NRE when the type is missing. verify: `"UnityEditor.LogEntries, UnityEditor"` still resolves in 6000.6; `typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.LogEntries")` avoids guessing the assembly. |

## Logging/RichTextColor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| RichTextColor (enum) | keep | Matches Unity's named rich-text colors (verify against 6000.6 docs and TextMeshPro, which may support fewer names). Emit lowercase names via a switch or array, not `Enum.ToString()`/`GetName()` (allocates). |

## Logging/UnityLogger.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| UnityLogger (class) | decide | Unity already writes Player.log (`Application.consoleLogPath`); keep only if a separate filtered file is required. If kept, fix the bugs below. |
| Init: file open | modernize | BUG: `FileMode.OpenOrCreate` without truncation writes from offset 0, so a shorter new log leaves the tail of the previous one in the file. BUG (verify per platform): `Application.dataPath` is read-only on Android, iOS and signed macOS apps; use `Application.persistentDataPath`. |
| OnLogMessageReceived | modernize | BUG: calls `Debug.LogException` inside a `logMessageReceivedThreaded` handler; if writing keeps failing (e.g. disposed writer) every failure logs again → endless recursion. `async void` plus non-FIFO `SemaphoreSlim` can reorder entries. |
| static state / subscriptions | modernize | BUG: with domain reload off, the handler is never unsubscribed (quit only closes the writer), so the next Play subscribes again: double writes, and the old subscription hits the closed writer → the recursion above. Needs a SubsystemRegistration reset and `-=` on quit. |

## Pooling/ArrayPool.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ArrayPool<T> (class) | replace | `System.Buffers.ArrayPool<T>.Shared` (thread-safe, power-of-two buckets; returns arrays ≥ the requested length, use with `Span<T>` slices) or `ArrayPool<T>.Create(maxLength, maxPerBucket)` for a bounded private pool. Only unique feature: exact-length arrays (decide whether any API needs exact `.Length`). Same simple name as `System.Buffers.ArrayPool<T>` → ambiguity. |
| Get/Return…Concurrent variants | replace | BUG: only the dictionary is concurrent; `ArrayBucket` (Queue + counters) is not, so two threads can dequeue the same array or corrupt the queue. TryGetValue-then-set also races and can lose a bucket. |
| Return / SetAmount | replace | BUG: `Return` overwrites `MaxAmount` with `_NewMaxAmount` (default 1) on every call, silently undoing `SetAmount`. BUG: no double-return check: an array returned twice is queued twice and two renters share it. |
| RentedCount / PeakRentedCount | replace | BUG: decremented only when the array is enqueued, so dropped returns make it drift upward; returning a foreign array at 0 wraps the uint to 4,294,967,295 (the Clamp runs after the wrap). |
| exact-length buckets | replace | One bucket per distinct length → unbounded dictionary growth for variable lengths. |
| static state | replace | Static dictionaries keep arrays and counters across Enter Play Mode without domain reload; would need a SubsystemRegistration clear if kept. |
| LogArrayBuckets | drop | Editor debug flag; builds an interpolated string per Get when on. |

## Pooling/ArrayPool.Get.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Get / GetConcurrent(…, index 0..2 values) | drop | Convenience overloads; the caller filling a span is clearer. |
| Get / GetConcurrent(…, IEnumerable<T>) | drop | Interface enumeration boxes struct enumerators; more values than `_Length` → `IndexOutOfRangeException` after renting (array leaks). |

## Pooling/ConcurrentCustomPool.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ConcurrentCustomPool<T> | decide | Only unique feature vs UnityEngine.Pool: thread-safe, async-waiting lease limit (`GetAsync` waits while MaxCapacity items are out). Owner: is a bounded async resource pool needed? For thread-safe StringBuilders a `[ThreadStatic]` cached instance is simpler. |
| Return | modernize | BUG: a double return enqueues before `SemaphoreSlim.Release()` throws `SemaphoreFullException`, so the object sits in the queue twice and two callers share it. A lease that is never returned blocks `GetAsync` forever at capacity (UnityLogger uses capacity 1). |
| finalizer | drop | Disposing a managed `SemaphoreSlim` from a finalizer is unneeded (no wait handle used); implement `IDisposable` if needed. |

## Pooling/CustomPool.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomPool<T> | replace | `UnityEngine.Pool.ObjectPool<T>` (create/get/release/destroy callbacks, `maxSize`, editor double-release check via `collectionCheck`); pools any type without a wrapper base class. The Queue (FIFO) also hands out the coldest object; ObjectPool uses a stack. |
| Return | replace | BUG: no double-return detection: an object returned twice is queued twice, so two `Get` callers share one StringBuilder and interleave text. |

## Pooling/CustomPoolBase.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomPoolBase<C,T> | drop | Exists only for the two custom pools. |

## Pooling/ObjectPools.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ObjectPools | drop | BUG: `StringBuilderPool` is never assigned anywhere in the library, so `StringBuilderPoolWrapper.Append`, `ConcurrentStringBuilderPoolWrapper.Append` and `Filename` throw NRE. Public settable statics break the no-globally-writable rule and persist across play sessions without domain reload. |

## Pooling/Wrappers/ConcurrentPoolWrapperBase.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ConcurrentPoolWrapperBase<T> | drop | Inheritance-based pooling; goes with ConcurrentCustomPool. |

## Pooling/Wrappers/ConcurrentStringBuilderPoolWrapper.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ConcurrentStringBuilderPoolWrapper | drop | Only UnityLogger uses it; `[ThreadStatic]` StringBuilder or ObjectPool covers it. |
| Append(string …) × 7 | drop | BUG: the "concurrent" helpers use the non-thread-safe `ObjectPools.StringBuilderPool`, so concurrent callers race on a `Queue` (and hit the uninitialized-pool NRE). |
| Return | drop | BUG: returns null for an empty builder, so `Append("")` returns null despite the non-nullable `string` return type. |

## Pooling/Wrappers/PoolWrapperBase.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PoolWrapperBase<T> | drop | Inheritance-based pooling; `ObjectPool<T>` pools any type. |

## Pooling/Wrappers/StringBuilderPoolWrapper.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| StringBuilderPoolWrapper | replace | `UnityEngine.Pool.ObjectPool<StringBuilder>` with `actionOnRelease: sb => sb.Clear()` (or `GenericPool<StringBuilder>` + manual `Clear`). |
| Return | replace | Use after return is not detected (the wrapper stays usable). |
| Append(string …) × 7 | replace | `string.Concat(a, b, c, d)` / `string.Concat(params string[])` allocates only the result; this copies into a StringBuilder and then allocates the same result. |

## Summary

Summary: 44 files, 126 rows (counted per table row) — keep 9, modernize 55, replace 24, drop 30, decide 8; 40 rows carry a BUG.

Top 5 most valuable improvements:
1. Replace the custom pools (CustomPool, wrappers, ObjectPools, ArrayPool) with `UnityEngine.Pool.ObjectPool<T>` and `System.Buffers.ArrayPool<T>.Shared`: fixes the never-initialized `StringBuilderPool` NRE (also breaks Filename), double-return sharing, non-thread-safe "concurrent" buckets and the MaxAmount reset.
2. Rebuild Randomizer as one seeded instance RNG with a single bounds contract: fixes `Float()` = +Infinity, DivideByZero on Min == Max, out-of-range doubles, surrogate chars and the thread-unsafe static `System.Random`.
3. Math / Mathfx: fix DecibelToLinear, UnsignedToSignedAngle, SmoothClamp and the zero-length NearestPoint NaN; replace copies with Mathf built-ins (Approximately, SmoothStep, LerpAngle, LerpUnclamped, Repeat, DeltaAngle, Vector3.Project); rename `Math` (clashes with System.Math); verify the Unify-wiki license before publishing.
4. Drop third-party and editor-tool code (Rewired, FMOD × 2, Odin Title/RegexTester, RuntimeCodeExecutor with ~12.5 MB Roslyn, NullChecker, unused enums) and rebuild PlatformDetector on runtime APIs (Editor never detected, Steamworks, missing WebGL jslib).
5. Fix static state and lifecycle for Enter Play Mode without domain reload: UnityLogger (duplicate subscriptions, log recursion, OpenOrCreate leaves old tail), PlayerLoopHelper (duplicate systems), Benchmark (broken busy guard and cancellation), plus FPSCounter's implicit operators that drop state.
