# Triage: Data\ (24 files)

Scope: `Assets/Plugins/MomSesImSpcl/Scripts/Data`. Target: Unity 6000.6.11f1, C# 9, .NET Standard 2.1, no third-party deps. "verify" = not confirmed for this target.

## ArrayBackedList.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ArrayBackedList<T>` (type) | modernize | Still useful: `List<T>` gives no span access on .NET Standard 2.1 (`CollectionsMarshal.AsSpan` is .NET 5+, verify). Drop `UnityEngine.Mathf` and `System.Linq` deps; add XML docs for complexity. |
| Serialization (`elements` only) | modernize | BUG: `lastUsedIndex` and `MinSize` are not serialized, so after a scene/asset load `Count` no longer matches `elements` (0 if the ctor runs, 1 if Unity skips ctors because there is no true parameterless ctor; verify). Serialize a count field or drop `[Serializable]`. |
| Indexer `this[int]` | modernize | BUG: bounds-checked only against capacity: `list[Count]` returns a stale/default slot and writes past `Count` are silently lost. Check against `Count`. |
| `Insert` / `RemoveAt` / `RemoveAtUnordered` | modernize | BUG: no `Count` check: `RemoveAt(Count + 2)` still decrements `Count` and wipes the last valid item; `Insert(i > Count)` puts the item outside the list and exposes a default slot. Use `Array.Copy` for the shift instead of the manual loop. |
| Ctor `(IEnumerable, int _MinSize)` | modernize | BUG: negative `_MinSize` is stored; the next `Clear()` calls `Array.Resize` with a negative size and throws. Validate. |
| `Clear` | modernize | Reallocates (`Array.Resize`) on every Clear after growth and drops the buffer when `MinSize == 0`, defeating reuse. Keep the buffer and `Array.Clear(0, Count)`; trade-off: memory stays held. |
| `GetEnumerator` | modernize | `yield` iterator allocates per `foreach` and has no version check (mutation during enumeration gives silent wrong results). Public struct enumerator + explicit interface impls. |
| `AsSpan` | keep | Main reason the type exists; document that the span is invalid after growth. |
| `Contains` / `IndexOf` / `Remove(T)` | keep | O(N) with `EqualityComparer<T>.Default`, no boxing; could delegate to `Array.IndexOf(elements, item, 0, Count)`. |
| `AddRange` / `TrimExcess` / `CopyTo` | keep | Correct; non-`ICollection` input allocates via `ToArray` (cold path only). |

## ArrayPoolSlice.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ArrayPoolSlice<T>` (type) | modernize | Rename (for example `PooledArray<T>`), add a static `Rent(int minLength)` so the array returned on Dispose provably came from `ArrayPool<T>.Shared`. Alternative `MemoryPool<T>.Shared` (`IMemoryOwner<T>`) guards double-dispose but allocates an owner object per rent: decide. |
| `Dispose` | modernize | BUG: struct copies share one array; disposing two copies returns it twice, so two later `Rent` calls get the same buffer (data corruption). `default(ArrayPoolSlice<T>).Dispose()` throws `ArgumentNullException`. Ctor accepts foreign arrays; returning one may throw or pollute the pool (implementation-dependent, verify on Unity's runtime). Document "dispose once", null-guard. |
| Indexer / `GetSlice(int,int)` | modernize | Not bounded by `Size`; `GetSlice(int,int)` docs say 0..Size but it takes any range. Expose `Span<T> AsSpan()` bounded to `Size`. |
| `implicit operator int` | drop | A slice silently converting to its size is surprising in arithmetic and overload resolution. |
| `implicit operator T[]` | drop | Hands out the unused tail as if it were data; the `Array` property is enough. |
| `Any()` | modernize | Rename to `IsEmpty`/`HasItems` (reads like LINQ). |
| `ToString` | modernize | Depends on `StringBuilderPoolWrapper` and rich-text `Bold()`; plain string. |

## BankReference.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `BankReference` | drop | FMOD-only (`FMODUnity.BankRef`). |

## ConcurrentObservableCollection.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ConcurrentObservableCollection<T>` (type) | decide | Drop (recommended) or rewrite by composition (private `List<T>` + lock + event). Built on `new`-hiding, so thread safety depends on the static type; Unity has no `INotifyCollectionChanged` consumer by default (verify UI Toolkit binding). |
| `ToArray` | drop | BUG: `return this.ToArray();` calls itself: `StackOverflowException` on first call, also via `IProducerConsumerCollection<T>`. |
| `new` members (Add, Remove, Count, indexer, ...) | drop | BUG: calls through `Collection<T>`, `IList<T>`, `ICollection<T>` or LINQ bypass the lock; races corrupt the list. The base indexer setter stays reachable unlocked. |
| `GetEnumerator` | drop | BUG: lock is released before enumeration starts; a concurrent writer causes `InvalidOperationException` or torn reads. Needs a snapshot. |
| `OnCollectionChanged` | drop | BUG: uses the caller's `SynchronizationContext`: worker-thread changes fire on the worker, main-thread changes are deferred one frame with possibly stale indices. With no context the handler runs inside the write lock, and reading `Count` there throws `LockRecursionException` (NoRecursion policy). Allocates a closure per change; `PropertyChanged` is not marshalled. |
| `readerWriterLock` | drop | `ReaderWriterLockSlim` is `IDisposable` and never disposed. |

## EventReferenceGuid.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `EventReferenceGuid` | drop | FMOD-only; also has a stray `GetHashCode(EventReferenceGuid)` instance method (half an `IEqualityComparer`). |

## FMODParameter.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `FMODParameter` | drop | FMOD-only. For the record: `NullParameter` leaks the `Marshal.StringToHGlobalAnsi` buffer; the editor-only serialized field changes serialization layout between editor and player (verify impact). |

## Float4Parameter.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Float4Parameter` | decide | Drop, or generalize into one serializable `Optional<T>` (value + `hasValue`) with a PropertyDrawer. Without Odin, `hasValue` is no longer auto-set on edit. |
| Implicit operators (Vector2/3/4, Quaternion, bool) | drop | Lossy silent conversions plus an implicit `bool` make overload resolution ambiguous; the Quaternion path depends on extension `ToQuaternion`. Explicit accessors instead. |

## HDRColor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `HDRColor` | replace | `[ColorUsage(true, true)] Color` field; the attribute also applies to array/list elements. The wrapper exists only to carry that attribute. |

## InterfaceReference.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `InterfaceReference<T>` (type) | modernize | Still needed: `[SerializeReference]` cannot hold `UnityEngine.Object`, and no built-in serialized interface field to an Object is known for 6000.6 (verify). Add a PropertyDrawer that filters assignments; editor check that `T` is an interface. |
| `implicit operator bool` | modernize | BUG: `is not null` ignores Unity's fake null: a destroyed target returns `true`, then `Interface` returns the destroyed Object and use throws `MissingReferenceException`. Use Unity's Object `==`/`bool` operator. |
| Validation (`OnValidate` via `OnBeforeSerialize`) | modernize | BUG: a non-GameObject Object that does not implement `T` (wrong Component, ScriptableObject) is kept silently and `Interface` returns null at runtime. Runs on every editor serialization and allocates a `GetComponents` array each time; Unity API in serialization callbacks is discouraged (verify for `GetComponents`). Move into the drawer. |
| `Interface` | keep | `as T` per call is cheap; optionally cache. |

## NullableReferenceType.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `NullableReferenceType<T>` | replace | `System.Runtime.CompilerServices.StrongBox<T?>`; neither is Unity-serializable (Unity cannot serialize `Nullable<T>`). |

## ObservableDictionary.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ObservableDictionary<K,V>` (type) | modernize | Generic names `TKey`/`TValue`, capacity/comparer ctors, XML docs; document that events fire during mutation and it is not thread-safe. |
| `Clear` | modernize | BUG: loop starts at `i = Count`, so `Keys.ElementAt(Count)` throws `ArgumentOutOfRangeException` for every dictionary, empty included: Clear never works. Also O(N²). Snapshot keys or raise one `Cleared` event. |
| `Remove(KeyValuePair)` | modernize | BUG: removes by key and ignores the value, breaking the `ICollection<KVP>` contract; delegate to `((ICollection<KVP>)dictionary).Remove`. |
| Indexer setter / `OnItemRemoved` | modernize | `OnItemUpdated` fires even when the value is unchanged (decide); `OnItemRemoved` lacks the removed value (`Dictionary.Remove(key, out value)` exists in netstandard2.1, verify). |
| `GetEnumerator` / `Keys` / `Values` | modernize | Interface-typed returns box the struct enumerators (heap alloc per `foreach`). Return `Dictionary<,>.Enumerator`, `KeyCollection`, `ValueCollection`. |
| `TryGetValue` / `ContainsKey` / `Add` / `CopyTo` | keep | Thin, correct delegation. |

## ParameterLabel.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ParameterLabel` | drop | FMOD-only (`#if FMOD`); editor-only `label` field changes layout between editor and player. |

## ReadonlySelectableEntries.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ReadonlySelectableEntries<V>` | decide | Odin-only (`#if ODIN_INSPECTOR`, Odin buttons). Drop, or merge all four Selectable types into one `SelectableList<T>` (serialized `List<SerializedKeyValuePair<bool,T>>` + PropertyDrawer with Select all/none and a read-only-values flag). |
| `Entries` | modernize | `AsReadOnly()` allocates a new wrapper per access; cache it or return `IReadOnlyList<T>`. |
| `Populate` / `GetSelected` | modernize | `_selected.Contains` on an array is O(N·M) and LINQ allocates; use a `HashSet<V>` (cold editor path, so low priority). |

## ReadonlySelectableEntry.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ReadonlySelectableEntry<V>` | decide | Same as `SelectableEntry<V>` except for its drawer; fold into the merged type or drop. BUG: `using UnityEditor;` in a runtime assembly breaks player builds when Odin is installed (verify with a build). Its drawer sets `GUI.enabled = true` instead of restoring the previous value (`EditorGUI.DisabledScope`). |

## ReferenceType.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ReferenceType<T>` | modernize | Keep for the serialized case (`StrongBox<T>` covers the non-serialized one). The implicit conversion to `T` throws `NullReferenceException` on a null wrapper; implicit conversions should not throw. Consider renaming (for example `Box<T>`). |

## SelectableEntries.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SelectableEntries<V>` | decide | Odin-only; see the merge-or-drop option under ReadonlySelectableEntries. No parameterless ctor. |
| `SetKeys(int loop)` / `SetKeys(ICollection<V>, bool)` | modernize | Each loop iteration reads `this.Entries` 2–3 times, allocating a `ReadOnlyCollection` each time; `_Values.Contains` is O(M) per entry. The name hides that it also sets the opposite on all other entries. |
| `GetSelected` | modernize | Lazy LINQ over a fresh wrapper; return a list or fill a caller buffer. |

## SelectableEntry.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SelectableEntry<V>` | decide | Odin-only wrapper around `SerializedKeyValuePair<bool,V>`; merge or drop with the other Selectable types. |

## SerializedDictionary.cs (and SerializedDictionary.cs~)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedDictionary<K,V>` (type) | modernize | Most valuable type here; no built-in for all projects (SRP Core's `UnityEngine.Rendering.SerializedDictionary` needs that package, verify). Rename generics, XML docs, a PropertyDrawer that flags bad keys. |
| `OnAfterDeserialize` (duplicate keys) | modernize | BUG: the default list "+" duplicates the last row (same key), `dictionary[key] = value` collapses it, the next `OnBeforeSerialize` rewrites the list, and the new row vanishes: entries cannot be added in a plain Inspector. Duplicates in YAML lose data silently (last wins). Keep the list authoritative in the editor and warn on duplicates. |
| `OnAfterDeserialize` (null keys) | modernize | BUG: a null key (unassigned `UnityEngine.Object` key, null `[SerializeReference]`) throws `ArgumentNullException` from the callback. Skip and report. |
| `OnBeforeSerialize` | modernize | Clears and rebuilds the list on every editor serialization (Inspector repaint, save, Undo; also `Instantiate` in players): O(N) per call, and rows reorder to Dictionary order after removals (YAML diff noise). Rebuild only when a dirty flag is set. |
| Editor-only list sync in `Add`/`Remove`/indexer | drop | BUG: `Remove` of a missing key calls `list.RemoveAt(-1)` and throws in the editor only (players return false). Uses `object.Equals` (boxes struct keys, ignores the custom comparer) and capturing lambdas. `OnBeforeSerialize` already syncs. |
| `CopyTo` editor block | drop | Dead: copies the list into a temp array that is thrown away (one allocation per call). |
| `Remove(KeyValuePair)` | modernize | BUG: ignores the value (same contract violation as ObservableDictionary). |
| Comparer ctors | modernize | Comparer is lost when Unity recreates the instance on load (verify ctor behavior): a case-insensitive dictionary becomes case-sensitive. Document, or take the comparer from an overridable member. |
| `GetEnumerator` / `Keys` / `Values` | modernize | Boxing alloc per `foreach` through interfaces; expose the concrete Dictionary enumerator and collections. |
| Runtime memory | decide | Players keep both list and dictionary (2× entry memory). Clearing the list after load saves memory but costs a rebuild on `Instantiate`. |
| `SerializedDictionary.cs~` | drop | Stale backup copy (Unity ignores `~` files); remove from the repo. |

## SerializedGUID.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedGUID` | drop | Wraps `FMOD.GUID`. A general `System.Guid`-backed serializable id is a separate decide (`UnityEngine.Hash128` may cover it; verify it serializes). |

## SerializedKeyValuePair.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedKeyValuePair<K,V>` (type) | modernize | Rename generics; add `IEquatable`, implicit/explicit conversion back to `KeyValuePair`. Works without Odin via the default drawer. |
| `using UnityEditor;` | modernize | BUG: unconditional `UnityEditor` using in a runtime assembly: player build fails with CS0246 (verify with a player build). |
| `KEY` / `VALUE` consts | keep | Used by drawers; can be unconditional (consts cost nothing at runtime). |
| Copy ctor `(SerializedKeyValuePair)` | drop | Redundant: structs copy by value. |
| `Deconstruct`, ctors | keep | Fine. |

## SerializedParameterId.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedParameterId` | drop | FMOD-only (`PARAMETER_ID`). |

## SerializedTuple.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedTuple<T>` (type) | decide | Both items share one `T`, so it is a pair, not a tuple. Rename to `SerializedPair<T>`, or generalize to `<T1,T2>` and merge with `SerializedKeyValuePair`. |
| `using UnityEditor;` | modernize | BUG: same player-build compile error as SerializedKeyValuePair (verify). |
| `ToString` | modernize | BUG: `item1.ToString()` throws `NullReferenceException` for a null reference-type item (`GetHashCode` handles null, `ToString` does not). Also emits rich-text tags. |
| `GetHashCode` | modernize | Use `System.HashCode.Combine` (in netstandard2.1). |
| `Item1Label` / `Item2Label` + Odin drawer | modernize | Labels work only with Odin. A plain PropertyDrawer reading `TupleLabelsAttribute` from `fieldInfo` restores them; drop the per-instance label strings. |
| `==` / `Equals` / `Deconstruct` | keep | `EqualityComparer<T>.Default`, no boxing. |

## ShuffleBag.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ShuffleBag<T>` (type) | modernize | Thin wrapper; fold into static factories on `WeightedShuffleBag<T>` (uniform, binary) to shrink the API. |
| Ctor `(T, T, float)` | modernize | BUG: chance is quantized to 1/100 with `Mathf.RoundToInt` (banker's rounding): 0.004 never succeeds, 0.996 never fails, 0.125 becomes 12%. `NaN` passes the range check (comparisons are false) and corrupts the counts. Validate `NaN` and take exact weights or a resolution parameter. |
| GCD reduction (through WeightedShuffleBag) | decide | 0.5 becomes a 2-item bag: at most 2 in a row and every second draw is predictable; 0.3 becomes 10 items. Shorter cycles give stronger streak control but more predictability; owner picks the semantics. |
| `ShuffleBag.BinaryDraw`, `params` ctor, `Draw` | keep | Fine. |

## WeightedShuffleBag.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `WeightedShuffleBag<T>` (type) | modernize | Keep; XML docs on draw cost and that it is not thread-safe. |
| Randomness (`IListExtensions.Shuffle`) | modernize | BUG (conditional): allocates `new System.Random()` per refill; where it is seeded from `Environment.TickCount` (.NET Framework behavior, verify on Unity's Mono/IL2CPP), bags refilled in the same millisecond get identical orders. Not seedable, so no deterministic tests or replays. Inject an RNG (`System.Random` vs `Unity.Mathematics.Random`: decide). Fisher–Yates itself is unbiased. |
| `PopulateBag` memory | modernize | Expands to sum(weight)/gcd items: weights 1 and 1,000,000 give a 1,000,001-entry list, also serialized. Alternative: per-outcome remaining counts with weighted pick, O(K) memory and O(K) per draw (K = outcomes) vs O(1) draw now; pick by expected weights. |
| `OnAfterDeserialize` | modernize | BUG: silently deletes outcomes with weight <= 0: on an empty list, "+" adds weight 0 and the row vanishes; typing 0 mid-edit deletes it. Inspector edits do not refill `bag`, so removed outcomes keep being drawn until it empties. Warn in a drawer and refill on change. |
| Serialized `bag` field | decide | Persisting draw state writes into scenes/assets (YAML churn, ScriptableObject state kept after Play) vs `[NonSerialized]`, which loses state on domain reload. |
| `Remove` | modernize | Calls the `IEnumerable` `FindIndex` extension: boxes the List enumerator (alloc per call). Use an index loop. |
| `Add` / `Draw` / `Clear` / `Reset` | keep | Correct; consider `TryDraw` instead of throwing on empty. |

## Summary
Counts (85 rows): keep 10, modernize 45, replace 2, drop 18, decide 10. Per type (24): modernize 9 (ArrayBackedList, ArrayPoolSlice, InterfaceReference, ObservableDictionary, ReferenceType, SerializedDictionary, SerializedKeyValuePair, ShuffleBag, WeightedShuffleBag), replace 2 (HDRColor, NullableReferenceType), drop 6 (BankReference, EventReferenceGuid, FMODParameter, ParameterLabel, SerializedGUID, SerializedParameterId; plus the `SerializedDictionary.cs~` backup), decide 7 (ConcurrentObservableCollection, Float4Parameter, SerializedTuple, 4 Selectable types).

Top 5 improvements:
1. SerializedDictionary: make the serialized list authoritative in the editor (duplicate/null keys warned, not deleted), rebuild only when dirty, and drop the editor-only sync code (fixes vanishing rows, `RemoveAt(-1)`, null-key exceptions).
2. Remove `using UnityEditor;` from runtime files (SerializedKeyValuePair, SerializedTuple, ReadonlySelectableEntry): likely player-build compile errors.
3. ArrayBackedList: serialize the count, bounds-check against `Count`, struct enumerator, Clear without reallocating.
4. ArrayPoolSlice: rent through the type, bound access to `Size`, document dispose-once, drop the implicit `int`/`T[]` conversions (double-return corrupts the shared pool).
5. Shuffle bags: injectable seeded RNG, exact or validated chances (`NaN`, quantization), and a non-destructive Inspector path for weights.
Also fix-or-drop now: ObservableDictionary.Clear always throws; ConcurrentObservableCollection.ToArray overflows the stack.
