# Triage B: collections, strings, reflection, misc extensions

Source: `Assets/Plugins/MomSesImSpcl/Scripts/Extensions/` (old library). Target: `com.momsesimspcl.utilities` v5.0, Unity 6000.6.11f1, C# 9, .NET Standard 2.1.

## Cross-cutting decisions (owner)

| Topic | Verdict | Choice |
|---|---|---|
| RNG source | decide | Old code mixes `UnityEngine.Random` (global state; main thread only, verify) and `new System.Random()` per call. Pick one: shared/injectable `System.Random`, `UnityEngine.Random`, or `Unity.Mathematics.Random` (package dependency). |
| Rich-text helpers (`Bold`/`Italic`/`Underline`/`Color` on string, struct, class, StringBuilder) | decide | Keep in the public package (used by the library's own log messages) or make internal. |
| Custom `MomSesImSpcl.Utilities.Pooling.ArrayPool<T>` | decide | Keep it or use `System.Buffers.ArrayPool<T>.Shared` (already thread-safe). Same type name as the BCL pool causes ambiguity when both namespaces are imported. |
| Reflection get/set helpers | decide | Keep as public API or not. If kept: cache `MemberInfo`, document IL2CPP stripping (`link.xml`/`[Preserve]`). |
| `PrettyJson` / `PrintPretty` debug formatters | decide | Keep (rewritten) or drop. |
| `CombinedBindingFlags` | decide | Keep the preset enum in the public API or take plain `BindingFlags`. |

## ArrayExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetRandom<T>(T[])` | modernize | Empty array throws `IndexOutOfRangeException` (`Random.Range(0,0)` returns 0); add `TryGetRandom` or document. RNG per cross-cutting decision. |
| `GetRandom<T>(T[], uint, bool)` | modernize | BUG: unique path goes through `IList.GetRandom`, which shuffles the caller's array in place (undocumented side effect). Iterator defers argument validation to first `MoveNext`; prefer partial Fisher-Yates into a caller-provided `Span<T>`. |
| `Median<T>(T[], bool)` | modernize | Same defects as `IList.Median` (see there). |
| `ReturnToArrayPool<T>` / `ReturnToConcurrentArrayPool<T>` | decide | Depends on the custom-pool decision; with `ArrayPool<T>.Shared` both collapse into `Shared.Return(array)`. "Can be any array" invites returning arrays still in use. |
| `GetRandomAmount<T>(T[], int)` | modernize | BUG via `IList.GetRandomAmount` (exclusive upper bound, see there). |
| `Populate<T>(T[], Func<T>)` | keep | Simple loop, no hidden cost beyond the delegate call. |
| `PrettyJson<T>(T[], ...)` | decide | Wrapper of `IList.PrettyJson`; follows that decision. |
| `PrintPretty<T>(T[], ...)` (3 overloads) | decide | Wrappers of `IList.PrintPretty`; follow that decision. |
| `SortAscending<T,V>(Func)` / `(Func, start, length)` | modernize | `AscendingComparer` is a struct but passed as `IComparer<T>`, so it is boxed (1 alloc per call); key selector runs twice per comparison (O(N log N) calls). For expensive keys offer `Array.Sort(keys, items)` with precomputed keys. Null key NREs. |
| `SortAscending<T>()` | replace | `Array.Sort(array)` (uses `Comparer<T>.Default`). BUG: the lambda calls `_First.CompareTo` and NREs on null elements of a reference type. |
| `SortAscending<T>(start, length)` | replace | `Array.Sort(array, start, length)`. Old code allocates a `Comparer<T>.Create` per call and NREs on nulls. |
| `SortDescending<T,V>` (2 overloads) | modernize | Same as `SortAscending<T,V>`. |
| `SortDescending<T>()` / `(start, length)` | modernize | Use a cached static descending comparer (generic static class) instead of `Comparer<T>.Create` per call; null elements NRE. |
| `TryGet<T>(T[], int, out T?)` | modernize | BUG: negative index throws instead of returning false (inherits `IList.TryGet`). Casting to `IList<T>` adds interface dispatch; write `(uint)index < (uint)array.Length` directly. |

## ArrayPoolExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Rent<T>(ArrayPool<T>, int, out T[])` | drop | Trivial wrapper over `ArrayPool<T>.Rent`; the fluent `out` form adds nothing. |

## ICollectionExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `LastIndex<T>` | drop | `Count - 1` (or `^1`) is clearer; interface receiver boxes struct collections. |
| `Populate<T,N>(ICollection<T>, N, Func<T>)` | modernize | Take `int count`: generic `N` + `Convert.ToUInt32(object)` boxes, silently rounds floats (2.5 → 2, banker's rounding), and the catch/rethrow loses the original stack. Pre-size when the target is `List<T>`. |

## IDictionaryExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Count<K,V>(IDictionary<K,V[]>)` | modernize | BUG risk: more specific than LINQ `Count()`, so `dict.Count()` silently returns the total array length instead of the entry count when this namespace is imported. Rename (`TotalValueLength`); plain loop instead of LINQ `Sum`. |
| `Flatten<K,V>` / `Flatten<K,V,T>(Func)` | drop | One-line `dict.Values.SelectMany(...)` wrappers; LINQ is fine off hot paths without a wrapper. |
| `SetAll<K,V>` | modernize | `Keys.ToArray()` allocates every call; copy keys into a pooled list (`ListPool<K>`). Overwriting values while enumerating is allowed on .NET Core 3.0+ but verify on Unity's Mono/IL2CPP corlib before removing the copy. |

## IEnumerableExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Exclude<T>` | keep | Lazy filter with `EqualityComparer<T>.Default`; optional `IEqualityComparer<T>` overload if needed. |
| `FindIndex<T>(Predicate)` | keep | `List<T>.FindIndex`/`Array.FindIndex` cover concrete types; document that the interface receiver boxes struct enumerators (1 alloc). |
| `FindIndex<T,U>(U, Func<T,U,bool>)` | keep | State-passing overload avoids closures; good pattern to keep. |
| `FindIndexParallel<T>` | drop | BUG: `FirstOrDefault` on an `int` sequence returns 0 when nothing matches, so "no match" reports index 0 (the `!= -1` check is dead). Also `ToArray` copy and PLINQ overhead; threads unavailable on WebGL (verify). |
| `FirstOrDefault<T>(Predicate, T?)` | keep | Fills a real gap: `FirstOrDefault(Func, T)` is .NET 6+, not .NET Standard 2.1. Consider `Func<T,bool>` for LINQ consistency. |
| `For<T>(Action<T,int>)` | modernize | Rename `ForEachWithIndex`; boxes struct enumerators via the interface. |
| `ForEach<T>(Action<T>)` | keep | `List<T>.ForEach` instance method wins for lists; document enumerator boxing for other types. |
| `GetRandom<T>(IEnumerable)` | modernize | `ToArray()` copies the whole sequence per call; fast-path `IList<T>`/`IReadOnlyList<T>`, else reservoir sampling (O(N), 0 B). |
| `GetRandom<T>(IEnumerable, uint, bool)` | modernize | Full `ToArray()` copy plus double iterator; validation deferred. Reservoir sampling for unknown-length input. |
| `GetWeightedRandom<T,V>` | modernize | BUG: with duplicates, `BinarySearch` exact hit (`r == cumulative[i]`) picks element i although r belongs to i+1 (slight bias). `new System.Random()` per call (see `Shuffle`); anonymous-type LINQ list allocs; exceptions deferred until enumeration. |
| `GetRandomAmount<T>(IEnumerable, int)` | modernize | Same BUG as `IList.GetRandomAmount`, plus an extra `ToArray` copy. |
| `Median<T>(IEnumerable, bool)` | modernize | Same defects as `IList.Median`; `ToArray` then `OrderBy().ToArray()` = two copies. |
| `PrettyJson<T>` / `PrintPretty<T>` (4 members) | decide | Wrappers of the `IList` versions; follow that decision. |
| `Take<T>(params int[])` | modernize | Rename (`ElementsAt`): shares the name with LINQ `Take(int)` and can bind instead of it from code inside this namespace (verify overload resolution). BUG: results come in source order, not index order; duplicate or out-of-range indices leave `default` slots. `_Indices.Contains` is O(N·M) LINQ. |
| `ToSerializedDictionary<T,K,V>` | drop | Odin-only (`#if ODIN_INSPECTOR`). |

## IListExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Dequeue<T>` / `TryDequeue<T>` | modernize | `RemoveAt(0)` shifts every element (O(N)) while the name suggests O(1) queue semantics; rename `RemoveFirst`/`TryRemoveFirst` and document cost, or point users to `Queue<T>`. |
| `GetRandom<T>(IList)` | modernize | Empty list throws; XML doc says "Array". RNG per cross-cutting decision. |
| `GetRandom<T>(IList, uint, bool)` | modernize | BUG: unique path shuffles the caller's list in place (undocumented mutation). Uses `System.Random` while the sibling overload uses `UnityEngine.Random`. Partial Fisher-Yates over a pooled copy needs only `amount` swaps. |
| `GetRandomAmount<T>(IList, int)` | modernize | BUG: `Random.Range(1, max)` excludes `max`, so `_MaxAmount` (or the full count) is never returned; empty list passes `Range(1, 0)` (verify result). `OrderBy(Guid.NewGuid())` is O(N log N) with allocations; use partial Fisher-Yates. |
| `Median<T>(IList, bool)` | modernize | BUG: `unmanaged, IFormattable` admits non-numeric types (`DateTime`, enums) that throw in `Convert.ToDecimal`; NaN/Infinity throw `OverflowException`; empty list throws. `Convert` boxes each value. Without generic math (C# 9) offer `int`/`float`/`double` overloads; QuickSelect (O(N)) on a pooled copy instead of a full sort. |
| `Move<T>(int, int)` | keep | Document that `newIndex` refers to positions after removal; O(N) for `List<T>`. |
| `Move<T>(T, int)` | modernize | BUG: if the item is not in the list, `Remove` returns false and `Insert` adds it anyway. Return bool / throw. |
| `Pop<T>` | keep | Fine; document that an empty list throws; optional `TryPop`. |
| `Populate<T,N>(IList, ...)` | drop | Duplicate of `ICollection.Populate` (casts back and forth with `As<>`). |
| `PrettyJson<T>` | decide | BUG: output is not valid JSON (no outer brackets, quotes/backslashes not escaped, numbers and bools emitted as strings); NREs when an entry is not a member access. `Expression.Compile()` per element per entry (O(N·M) compiles; IL2CPP uses an interpreter, verify) and `string +=` (O(n²)). If kept: compile once per entry, `StringBuilder`, real escaping. |
| `PrintPretty<T>` (3 overloads) | decide | Same compile-per-cell and `string +=` cost; NRE when `_PrintName` and an entry is not a member access; `Regex.Replace` on a constant per call. If kept: compile once, `StringBuilder`, precompute constants. |
| `Remove<T>(Predicate)` | modernize | Rename `RemoveFirst` (reads like `ICollection.Remove(T)`, ambiguous when T is a delegate type); index loop over the `IList` indexer instead of the boxing `IEnumerable.FindIndex`. |
| `Shuffle<T>` | modernize | BUG: `new System.Random()` per call; on Mono-based corlibs the parameterless ctor seeds from `Environment.TickCount` (verify for Unity 6 Mono and IL2CPP), so shuffles within the same millisecond produce identical orders. Accept an RNG or use a shared one. |
| `SwapAndPop<T>` | keep | O(1) unordered removal; useful. |
| `TryGet<T>(IList, int, out T?)` | modernize | BUG: negative index throws `ArgumentOutOfRangeException` instead of returning false; the `AsBool()` trick hides the logic. Use `(uint)index < (uint)Count`. |

## ListExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SortAscending<T,V>(Func)` | modernize | Struct comparer boxed via `IComparer<T>`; key computed twice per comparison (see `ArrayExtensions`). |
| `SortAscending<T>()` | replace | `List<T>.Sort()` (`Comparer<T>.Default`). BUG: lambda NREs on null reference elements. |
| `SortDescending<T,V>(Func)` | modernize | Same as ascending. |
| `SortDescending<T>()` | modernize | Cached static descending `IComparer<T>`; `List.Sort(Comparison)` may wrap the delegate in a new comparer per call (verify on Unity corlib); null elements NRE. |

## QueueExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `TryDequeue<T>` / `TryPeek<T>` | replace | `Queue<T>.TryDequeue` / `Queue<T>.TryPeek` instance methods (.NET Standard 2.1; verify in Unity's profile). Instance methods win overload resolution, so these extensions are dead code where they exist. |

## SpanExtension.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| class `SpanExtension` | modernize | Rename to `SpanExtensions` (one class per type, plural convention). |
| `FindIndex<T,U>(Span, U, Func)` | modernize | Add `ReadOnlySpan<T>` overload (extension receivers don't use the Span→ReadOnlySpan conversion). For plain equality point to `MemoryExtensions.IndexOf`. |
| `FirstOrDefault<T,U>(Span, U, Func)` | modernize | Missing XML doc; add `ReadOnlySpan` overload; a `TryFirst(out T)` form avoids the ambiguous `default` result. |
| `GetRandom<T>(Span)` | modernize | Empty span throws; `ReadOnlySpan` overload; RNG decision. |

## StringBuilderExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Bold` / `Italic` / `Underline(StringBuilder, int)` | modernize | `Insert` shifts the buffer (O(n)); document that the tag wraps from `_Index` to the end. Add append-style variants (`AppendBold(string)`) that need no shift. |
| `Color(StringBuilder, RichTextColor, int)` | modernize | Three `Insert` calls → one; `GetName()` boxes per call (see `EnumExtensions.GetName`). |
| `GetAndClear` | keep | Useful, no hidden cost beyond `ToString`. |

## StringExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Bold` / `Italic` / `Underline` / `Color(string?)` | modernize | Remove `[AggressiveInlining]` (allocation dominates; rules allow it only with a measurement). `Color` boxes the enum in `GetName` each call; cache names. |
| `ConvertToTitleCase` | modernize | `ToLower()` is culture-sensitive (Turkish I) while `TextInfo` is invariant: use `ToLowerInvariant`. Document that acronyms get lowercased; rename `ToTitleCaseInvariant`. |
| `CamelCaseSpacing` | modernize | `new Regex(...)` per call (parse + allocation; the static regex cache doesn't cover instances): use a `static readonly Regex`. Misses digits/acronyms ("HTTPServer"). |
| `EscapeRichText` | decide | Swaps tag letters for Greek look-alikes (changes the text; copy/paste breaks) and only covers b/i/u/a. Choice: TMP `<noparse>` wrapping, keep the homoglyph trick, or drop. |
| `ExtractAfter` (2 overloads) | modernize | Patterns are regex, not literals: document it or add a literal variant. `new Regex` per call; the two overloads differ only in parameter order, merge them; `Mathf.Min` → `Math.Min` (no UnityEngine in string code). Occurrence 0 with `_RightToLeft = true` flips to "first from left", confusing. |
| `ExtractBefore` (2 overloads) | modernize | Same issues as `ExtractAfter`. |
| `ExtractBetween` (2 overloads) | modernize | BUG: combined pattern `$"{start}.*?{end}"` breaks alternations (start `a|b` becomes `a|b.*?c`); wrap each in `(?:...)`. `.` without `RegexOptions.Singleline` fails when content spans lines. Three `Regex` objects per call. |
| `GetCommonCharacters` | modernize | Rename `CommonPrefix`; `Any` lambda captures `i`, allocating a closure per character position; plain nested loop. |
| `HexToRGB` | replace | `ColorUtility.TryParseHtmlString`. BUG: passes 0–255 bytes into `UnityEngine.Color(float,float,float)` (expects 0–1), so `"#808080"` gives (128,128,128); requires a leading `#`, ignores alpha; `System.Drawing` detour is pointless. |
| `IsEmptyOrWhitespace` | replace | `string.IsNullOrWhiteSpace`. BUG: only `' '` counts, so `"\t\n"` returns false despite name and doc; null throws `ArgumentNullException` from LINQ `All`. |
| `LeadingWhitespacesCount` | keep | Allocation-free loop. |
| `NthIndexOf` | keep | Document: non-overlapping matches; empty `_Value` returns 0. |
| `NthIndexOfLast` | modernize | BUG: after a match at index 0, the next `LastIndexOf(value, -1)` on a non-empty string throws `ArgumentOutOfRangeException` instead of returning -1 (e.g. `"ab".NthIndexOfLast("a", 2)`; verify on Unity's corlib). |
| `OrNull(string?)` | keep | Tiny, used by logging. |
| `RemoveCharacters` (3 overloads) | modernize | `Aggregate` + `Replace(char.ToString(), ...)` allocates one string per char kind; `StringComparison` on single chars is meaningless or surprising with culture comparers. Single ordinal pass with `string.Create`; two overloads (`char`, `ReadOnlySpan<char>`). |
| `RemoveLast(char)` / `RemoveLast(string, StringComparison)` | keep | Correct, one allocation. |
| `RemoveNonDigits` | modernize | LINQ `Where` + `ToArray` + method-group delegate allocation per call (C# 9 doesn't cache method groups); `char.IsDigit` keeps non-ASCII digits (document or use `c is >= '0' and <= '9'`). Single pass with `string.Create`. |
| `RemoveRichText` | modernize | Static `Regex.Replace` + `RegexOptions.Compiled`: relies on the static cache (default size 15) and compilation is pointless on IL2CPP/AOT (verify); use a `static readonly Regex`. Misses TMP tags (`s`, `sprite`, `mark`, `size=50%`, `alpha`, …); document the supported set. |
| `RemoveRubyText` | decide | HTML-style ruby markup isn't a Unity rich-text feature; likely game-specific. Keep (with a `static readonly Regex`) only if it is a general use case. |
| `RemoveSpecialCharacters` | modernize | `[^a-zA-Z0-9]` strips every non-ASCII letter (ä, é, CJK); document or use `char.IsLetterOrDigit`. Pattern string built per call; use two `static readonly Regex`. |
| `RemoveString` | drop | Identical to `string.Replace(value, string.Empty, comparison)`. |
| `RemoveStrings` | modernize | `Aggregate` lambda captures `_StringComparison` (closure per call, as its own TODO says); plain `foreach`. |
| `RemoveWhitespaces` | modernize | BUG: removes only `' '`; tabs, newlines and NBSP stay despite the name. Single pass with `char.IsWhiteSpace`. |
| `ReplaceFirst` | modernize | Two `ToString` + concat = 3 allocations; `string.Create` gives 1. Empty `_OldValue` inserts at index 0; validate. |
| `ReplaceLast` | modernize | No `StringComparison` parameter (inconsistent with siblings); use `string.LastIndexOf(value, comparison)` (span overload with comparison may be .NET 5+, verify). Same 3 allocations. |
| `ReplaceNth` | modernize | Logic fine; same 3 allocations → `string.Create`. |
| `TrimStart(string, int, char)` | modernize | Rename `TrimStartMax` (reads like `string.TrimStart(params char[])`); `Mathf.Min` → `Math.Min`. |
| `ToHyperlink(string, object?, int?)` | modernize | `object` content boxes value types; nested interpolation; remove `[AggressiveInlining]`. Document that it targets Unity Console hyperlinks (`line` attribute). |
| `ToRelativePath` | modernize | BUG: matches against `Application.dataPath` (forward slashes), so Windows paths with backslashes come back unchanged; logs an error then returns the unconverted path. Normalize separators first; `Application.dataPath` is main-thread only (verify). Editor alternative `FileUtil.GetProjectRelativePath` (verify). |
| `ToURLString` | drop | App-specific policy (spaces → `_`) on top of `Uri.EscapeDataString`; the name suggests generic URL encoding. |

## NativeArrayExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Populate<T>(NativeArray<T>, Func<T>)` | keep | `NativeArray<T>` lives in UnityEngine.CoreModule, so no com.unity.collections dependency (verify). Document that a managed `Func` is not Burst-compatible. |

## ValueEnumerableExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ToArrayPoolSlice<E,A>` (2 overloads) | drop | ZLinq-only (`#if ZLINQ`). |

## ObjectPoolExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `PreloadAsync<T>` | modernize | Remove the UniTask branch; return Unity 6 `Awaitable` (verify `InstantiateAsync` awaiting in 6000.6). Missing XML doc; variable `_card` is game-specific. No cancellation or liveness check after `await`; instances run `Awake`/`OnEnable` before `Release`; items beyond `maxSize` get destroyed and `CountAll` isn't incremented (verify). Constraint `MonoBehaviour` → `Component`, receiver `IObjectPool<T>`. |

## StructExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Bold` / `Color` / `Italic` / `Underline<T>` (struct) | modernize | Merge with `ClassExtensions` into one unconstrained generic set (`T?` is allowed in C# 9; constrained `ToString()` doesn't box when overridden). Remove `[AggressiveInlining]`. |

## GenericExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsBool<T>` | drop | `is not null` bypasses `UnityEngine.Object`'s `==`, so a destroyed object returns true (wrong for Unity objects); the name hides the meaning. Only used as a trick in `TryGet`. |
| `GetPointer<T>(ref T, string)` (unsafe) | drop | BUG: returns a pointer from inside `fixed`; if the struct lives in a heap object or array the GC can move it and the pointer dangles. `Marshal.OffsetOf` gives the marshaled offset, which differs from the managed layout for `bool`/`char`/non-blittable fields. Callers can take `&s.field` or `UnsafeUtility.AddressOf`. |
| `GetPointer<T>(ref T, FieldInfo)` / `GetPointer<T>(T, FieldInfo)` | drop | BUG: Reflection.Emit `DynamicMethod` isn't supported under IL2CPP (AOT), so it fails in player builds (verify exact exception). New `DynamicMethod` per call; returns an unpinned interior pointer. |
| `SetFieldValue<T,V>` / `SetPropertyValue<T,V>` (Expression and string overloads) | modernize | BUG 1: struct receivers are boxed, so the caller's struct never changes but true is returned. BUG 2: the read-only auto-property path calls `_type.SetFieldValue(...)`, which binds to `TypeExtensions.SetFieldValue(Type, ...)` and calls `FieldInfo.SetValue(null, ...)` on an instance backing field → `TargetException`. Uses compile-time `typeof(T)`, not `GetType()`; not-found both logs and returns false; no `MemberInfo` cache; closures per call. |
| `FallbackMemberMessage<I>` (internal) | keep | Error path only. |
| `ToMemoryStream<T>` | drop | BUG: null receiver short-circuits `?.` before `OrNull()`, so `Encoding.GetBytes(null)` throws. Otherwise a trivial wrapper. |

## ClassExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Bold` / `Color` / `Italic` / `Underline<T>` (class) | modernize | Merge with `StructExtensions`; `Color`'s parameter is misnamed `_Struct`; remove `[AggressiveInlining]`. |
| `OrNull<T>` (class) | modernize | Generic `!= null` is a reference check, so a destroyed `UnityEngine.Object` isn't reported as "null"; decide whether to special-case `UnityEngine.Object`. |

## ObjectExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `As<T>` | drop | Wrapper over `as`. |
| `To<T>` | drop | Wrapper over a cast; internal `array.To<IList<T>>()` calls add interface dispatch for nothing. |
| `GetFieldValue<V>` / `GetPropertyValue<V>` (2 overloads each) | modernize | BUG: when the member value is null and `V` is a reference type, `is V` fails and the error message calls `_memberValue.GetType()` → `NullReferenceException` instead of returning null. Uncached reflection per call; value types boxed by `GetValue`. Share one implementation with `TypeExtensions`. |
| `UnsafeAs<T>` | modernize | BUG: no `where T : class`; a value-type `T` reinterprets an object reference as struct bits (garbage or crash). Verify `System.Runtime.CompilerServices.Unsafe` availability in Unity's profile. |

## TypeExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumCount(Type)` | modernize | `GetEnumValues()` allocates an array per call; cache per enum in a generic static class (`EnumInfo<E>.Count`). |
| `GetEnumValues<T>(Type)` | modernize | Unchecked `(T[])` cast throws on mismatch; no cache. Prefer `EnumValues<E>() where E : struct, Enum` with a cached array (return a copy or `ReadOnlySpan<E>`); `Enum.GetValues<T>` is .NET 5+, not available. |
| `GetFieldValue<V>` / `GetPropertyValue<V>` (static and instance overloads) | modernize | Same null → NRE BUG as `ObjectExtensions`; duplicated `GetMemberValue`; no cache. |
| `ImplementsInterface(Type, Type)` | modernize | BUG: with `ZLINQ` defined, `.Any(...)` sits in the `#else` branch, so the expression becomes `GetInterfaces().AsValueEnumerable()` → compile error. Non-generic path uses `IsAssignableFrom`, which is also true for base classes and the type itself; misses a closed generic interface type passed as `_Type`. |
| `ImplementsInterface(Type, Type, params Type[])` | modernize | BUG: doc says empty parameter types still return true, code throws `ArgumentException`. Merge with the first overload. |
| `SetFieldValue<V>` / `SetPropertyValue<V>` (static) | modernize | No cache; reports not-found via both `LogError` and `false`. The static backing-field path itself works. |

## EnumExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| file-level `using Sirenix.Utilities;` | modernize | BUG: unconditional Odin `using` → compile error in any project without Odin. Remove it and the `ODIN_INSPECTOR` branch. |
| `AsBindingFlags` | decide | Depends on keeping `CombinedBindingFlags`. |
| `GetName<E>` | modernize | `Enum.GetName` boxes and does a reflection lookup per call (hit by every rich-text `Color` call); cache names per enum type; constrain `where E : struct, Enum`; returns null for undefined/flag combos (document). |
| `ToSByte` … `ToULong<E>` (8 members) | modernize | BUG: size check only under `UNITY_EDITOR`; in player builds a size mismatch (byte-backed enum `.ToLong()`) reads past the value → silent garbage. Make the check unconditional (`Unsafe.SizeOf<E>()` is a JIT constant; verify IL2CPP folds it) or widen via a switch on size; `where E : struct, Enum`. Alternative: `UnsafeUtility.EnumToInt` (verify). |
| `EnumTypeCheck<E,T>` (private) | modernize | Drop the Odin `GetNiceName` branch; see above about running it outside the Editor. |

## ExpressionExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetMemberName<T,V>` | modernize | Doesn't unwrap `UnaryExpression` (Convert), so `x => x.SomeInt` as `Func<T,object>` throws (PrintPretty has its own copy of that unwrap; share it). Each call site builds an expression tree (allocations); keep string/`nameof` overloads for frequent calls. |

## ExceptionExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `CustomMessage` | drop | Writes the private `_message` field via reflection (implementation detail; `_field!` NREs if renamed or stripped; subclasses overriding `Message` may ignore it). Use `new XException(message, inner)` or `Exception.Data`. |

## DateTimeExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `EstimateTime` | modernize | BUG: adds time-since-last-update to total elapsed (already included) → overestimates; divides by `CurrentStep + 1` (off by one); `CurrentStep > TotalSteps` underflows `ulong` → `TimeSpan.MaxValue`. `DateTime.Now` jumps with DST/clock changes → `UtcNow` or `Stopwatch` timestamps; `Mathf.Max` converts `ulong` to float. Rename `EstimateRemaining`. |

## DirectoryInfoExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `DeepCopy` (2 overloads) | modernize | BUG: target inside source (`A` → `A/Backup`) shows up in `GetDirectories` → recursion until the path is too long. Exclusion is an exact `FullName` string match (case, trailing separator, relative paths fail); symlink/junction loops (verify). Merge overloads; `HashSet` with a platform-appropriate comparer. |

## UriExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ToHyperLink(Uri, ...)` | drop | One-call wrapper over `uri.OriginalString.ToHyperlink(...)`; casing (`HyperLink`) is inconsistent with the string version. |

## Summary

Counts (rows above, overload groups counted once; cross-cutting table not counted): keep 16, modernize 76, replace 6, drop 17, decide 9 (124 rows).

Top 5 most valuable improvements:
1. Remove compile breakers and plugin dependencies: unconditional `using Sirenix.Utilities` in `EnumExtensions`, the broken `ZLINQ` branch in `ImplementsInterface`, and the Odin/ZLinq/UniTask-only members.
2. Fix silent wrong results: `HexToRGB` (0–255 into `Color`), `IsEmptyOrWhitespace`/`RemoveWhitespaces` (only `' '`), `FindIndexParallel` (no match = 0), `TryGet` (negative index), `Move(item)` (inserts missing item), `NthIndexOfLast` (throws), `ExtractBetween` (alternation/newline), `EstimateTime` (double counting).
3. Random helpers: one shared or injectable RNG instead of `new System.Random()` per call (same-millisecond repeats), no in-place shuffle of the caller's collection, partial Fisher-Yates / reservoir sampling instead of `ToArray` and `OrderBy(Guid)`, fix `GetRandomAmount`'s exclusive bound.
4. Reflection helpers: fix the backing-field `TargetException`, the struct boxed-copy no-op and the null → NRE path; one shared, cached implementation; drop the unsafe `GetPointer` family (dangling pointers, Reflection.Emit fails on IL2CPP).
5. String and enum allocations: `static readonly Regex` instead of per-call construction, single-pass `string.Create` for the `Remove*`/`Replace*` family, cached enum names for `GetName` (hit by every `Color` tag), `Array.Sort`/`List.Sort` instead of lambda sorts.
