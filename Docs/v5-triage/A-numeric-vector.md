# Triage A: numeric and vector extensions

Scope: `Extensions/` numeric, vector, quaternion, plane, rect, range, color files. Old namespace `MomSesImSpcl.Extensions`; target `MomSesImSpcl.Utilities`. Cross-cutting notes:
- Several files use `Unity.Mathematics` only for trivial calls (`math.distance`, `math.clamp`, `math.round`, `math.dot`). If the owner decides against a hard `com.unity.mathematics` dependency, those swap 1:1 to `Mathf`/`Vector3` calls.
- `NumericEnumerator` (in `Utilities/`, used by every `GetEnumerator` row) has the defects listed under IntExtensions; they apply to every per-type row.
- Existing `[MethodImpl(AggressiveInlining)]` is applied everywhere without measurement; the plugin rule says to keep it only where a measurement shows the call matters. Rows below don't repeat this.

## BoolExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsByte(bool)` | keep | Useful for branchless arithmetic. Optional: `UnsafeUtility.As<bool,byte>` is branch-free; whether the JIT/IL2CPP already avoids a branch for `b ? 1 : 0` needs verify per backend. |
| `AsInt(bool)` | keep | Same as `AsByte`. |
| `AsSignedInt(bool)` | modernize | Correct (true 1, false -1). Rename to state the mapping, e.g. `ToSign()`; the name doesn't say false maps to -1. |
| `Reverse(bool)` | drop | Wraps `!b`; adds nothing. |

## ByteExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsFloat(byte)` | drop | Implicit conversion `byte` to `float` already exists. |
| `GetEnumerator(byte)` | decide | Keep the `foreach (var i in n)` idiom or drop it for plain `for`. If kept, fix `NumericEnumerator` (see IntExtensions). |

## DoubleExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `HasSign(double)` | drop | BUG: missing `this`, so `d.HasSign()` doesn't compile; only callable as a static. Wraps `d < 0`; "HasSign" is misleading (every number has a sign); `-0.0` returns false. |

## FloatExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Approximately(float, float)` | drop | One-line wrapper over `Mathf.Approximately`. |
| `AsBool(float)` | drop | Wraps `f != 0f`; NaN returns true, which the doc doesn't say. |
| `AsInt(float)` | drop | Wraps an `(int)` cast; name hides truncation toward zero (vs `Mathf.RoundToInt`/`FloorToInt`). |
| `AsUInt(float)` | drop | Wraps `(uint)` cast; negative or out-of-range input gives an unspecified result in unchecked context (backend-dependent, verify on IL2CPP). |
| `Clamp(float, min, max)` | replace | `Mathf.Clamp` (or `math.clamp` if Mathematics is kept). |
| `HasSign(float)` | drop | Wraps `f < 0f`; misleading name; `-0f` returns false. If a sign-bit test is wanted, `float.IsNegative` (verify in .NET Standard 2.1). |
| `Oscillate(float, ...)` | decide | Game-feel helper; owner decides if it belongs in a general package. BUG: `_InvertDirection` negates the base value (`_Float * _direction`), not the offset, unlike the Vector2/3/float3 versions. Hidden `Time.realtimeSinceStartup` read (main thread only); take time as a parameter. Amplitude formula `(amp - |f|) * .5` is unexplained. `Mathf.PerlinNoise1D`: verify exists in 6000.6. |

## IntExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsBool(int)` | drop | Wraps `i != 0`. |
| `AsEnum<T>(int)` | modernize | BUG: `Unsafe.As<int,T>` reads 8 bytes from a 4-byte local when `T` has a `long`/`ulong` underlying type (garbage high bits). Constraint `where T : Enum` also admits `System.Enum` itself (reinterprets an int as an object reference). Use `where T : unmanaged, Enum` and guard `UnsafeUtility.SizeOf<T>() == 4` or widen via `long`. `System.Runtime.CompilerServices.Unsafe` availability in Unity's .NET Standard 2.1 profile: verify; Unity's own `UnsafeUtility.As` is an alternative. |
| `AsFloat(int)` | drop | Implicit conversion exists. |
| `GetEnumerator(int)` | decide | Keep the idiom or drop. If kept, fix `NumericEnumerator`. BUG: doc says the sequence starts at 0, but `MoveNext` pre-increments from 0, so `foreach (var i in 3)` yields 1, 2, 3 (end inclusive). `Current` is `long`, forcing casts for `int` users. `End == long.MaxValue` never terminates (`++Current` wraps). |
| `HasSign(int)` | drop | `(i >> 31).AsBool()` equals `i < 0`; the plain comparison is clearer and compiles to the same or better code (verify if it matters). |

## LongExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(long)` | decide | Same as `GetEnumerator(int)`. |
| `HasSign(long)` | drop | BUG: missing `this` (not an extension). Wraps `l < 0`. |

## NumericExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `TrimTrailingZero<T>(T, string format)` | modernize | BUG: with a format that has no decimal point (`"F0"`, `"G"`, `"N0"`) or an integer value, trailing zeros of the integer part are cut: 100 gives `"1"`. BUG: `"F29"` on `float` prints binary noise (0.1f gives `"0.100000001490116119384765625"`). Use a custom format such as `"0.#########"` (no trimming needed) or `"R"`/`"G9"`. Allocates 2 strings; add a `TryFormat(Span<char>)` path (verify `float.TryFormat` in .NET Standard 2.1). |
| `TrimTrailingZero<T>(T, CultureInfo, string)` | modernize | Same BUGs, plus: `TrimEnd('.')` ignores the culture's separator, so de-DE gives `"5,"`. Use `NumberFormatInfo.NumberDecimalSeparator` or the custom format above. |

## SByteExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(sbyte)` | decide | Same as `GetEnumerator(int)`. |
| `HasSign(sbyte)` | drop | BUG: missing `this` (not an extension). Wraps `< 0`. |

## ShortExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(short)` | decide | Same as `GetEnumerator(int)`. |
| `HasSign(short)` | drop | BUG: missing `this` (not an extension). Wraps `< 0`. |

## UIntExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(uint)` | decide | Same as `GetEnumerator(int)`. If kept, one generic or `int`/`long` pair is enough instead of 7 per-type files. |

## UShortExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(ushort)` | decide | Same as `GetEnumerator(int)`. |

## Float3Extensions.cs
Whole file depends on `com.unity.mathematics`: decide whether the package takes that dependency (an optional assembly with a `versionDefines` guard is the alternative).

| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsVector3(float3)` | drop | Unity.Mathematics already defines implicit `float3` to `Vector3` conversion. |
| `Average(float3)` | keep | Could be `math.csum(v) / 3f`; same result. |
| `Normalize(float3)` | replace | `math.normalize` (or `math.normalizesafe` for zero-safe). Wrapper adds nothing; zero input returns NaN (see `Get3DLookAtRotation` BUG). |
| `Oscillate(float3, ...)` | decide | Game-feel helper; owner decides scope. BUG: `noise.snoise` already returns about [-1, 1]; `* 2 - 1` shifts it to about [-3, 1], biasing the offset negative. 13 parameters: use a settings struct. `[BurstCompile]` on a method of a non-Burst class does nothing (verify). `_FadeInDuration == 0` with zero elapsed time gives 0/0 = NaN fade. |
| `ToQuaternion(float3)` | modernize | Name hides that input is Euler degrees in ZXY order; rename (e.g. `EulerDegreesToQuaternion`) or drop in favour of `quaternion.Euler(math.radians(v))`. Remove no-op `[BurstCompile]`. |
| `WithX/WithY/WithZ(float3, float)` | keep | Useful in expressions. Remove no-op `[BurstCompile]` (applies to all `With*` rows). |
| `WithXY/WithXZ/WithYZ(float3, a, b)` | keep | Same. |
| `WithXY/WithXZ/WithYZ(float3, value)` | keep | Same. |
| `WithXYZ(float3, x, y, z)` | drop | Equals `new float3(x, y, z)`; ignores the receiver. |
| `WithXYZ(float3, value)` | drop | Equals `new float3(value)`; ignores the receiver. |

## Vector2Extensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Angle(Vector2, Vector2)` | modernize | BUG (doc mismatch): doc says "angle between", code returns the heading of `target - origin` with Y negated (screen/mouse space). Rename (e.g. `ScreenHeadingDegreesTo`) and document; clashes in meaning with `Vector2.Angle`. |
| `Average(Vector2)` | modernize | Doc says "all three axes"; fix doc. |
| `Clamp(Vector2, min, max)` | keep | No single built-in for scalar bounds. |
| `Clamp(Vector2, xMin, xMax, yMin, yMax)` | modernize | 5 parameters; take `Vector2 min, Vector2 max` like the Vector3 version (`Vector2.Max(min, Vector2.Min(v, max))`). |
| `Diagonal(Vector2)` | replace | `Vector2.magnitude`. Doc typo "lenght". |
| `Direction(Vector2, Vector2)` | modernize | Name implies normalized; it returns the raw offset. Rename (e.g. `OffsetTo`) or document "unnormalized". |
| `Distance(Vector2, Vector2)` | replace | `Vector2.Distance`. |
| `Divide/Minus/Multiply/Plus(Vector2, Axis, float)` | decide | Keep the `Axis`-driven ops (useful for inspector-configured data) or drop. If kept, fine as is; `default` arm throws for `Z`-containing axes, which the doc should say. |
| `Divide(Vector2, float)` | drop | `v / f` operator. |
| `Divide(Vector2, Vector2)` | keep | No built-in component-wise divide. |
| `Minus(Vector2, float)` / `Plus(Vector2, float)` | keep | No built-in scalar add; cheap and clear. |
| `Minus(Vector2, Vector2)` / `Plus(Vector2, Vector2)` | drop | `-`/`+` operators. |
| `Multiply(Vector2, float)` | drop | `*` operator. |
| `Multiply(Vector2, Vector2)` | replace | `Vector2.Scale`. |
| `Get(Vector2, Axis)` | decide | Part of the `Axis` set. Param is misnamed `_Vector3`; doc typo "ALl". |
| `Get2DLookAtRotation(Vector2, Vector2, ...)` | keep | Document that the -90 default assumes a sprite facing +Y. |
| `GetBiggest(IEnumerable<Vector2>)` | modernize | BUG: seeded with 0, so all-negative input returns 0 on that axis; empty input silently returns zero. `foreach` over `IEnumerable<T>` boxes the struct enumerator (allocates for `List<T>`). Seed from the first element, fold with `Vector2.Max`, add a `ReadOnlySpan<Vector2>` overload, rename `ComponentMax`. |
| `GetSmallest(IEnumerable<Vector2>)` | modernize | BUG: seeded with 0, so all-positive input returns 0. Same fixes with `Vector2.Min`. |
| `GetPointAround(Vector2, Vector3, ...)` | modernize | BUG: builds a 3D offset around `_Direction`, then drops Z, so the radius shrinks unless `_Direction` is +-Z. For 2D, use `center + radius * new Vector2(cos, sin)`. Angle-zero reference depends on `math.orthonormal_basis` (undocumented). Editor-only `Draw` visualization couples math to debug drawing; split it out. |
| `Greater(Vector2, Vector2)` | modernize | Means "any component greater"; name reads as "all". Rename `AnyGreaterThan`. |
| `MidPoint(Vector2, Vector2)` | keep | Clear and cheap. |
| `Operation(Vector2, Operation, Axis, float)` | decide | Enum-dispatch for data-driven ops; keep with the `Axis` set or drop. `AggressiveInlining` on a nested switch is counterproductive in code size (verify). |
| `Operation(Vector2, Operation, Vector2)` | decide | Same choice. |
| `Oscillate(Vector2, speed, ...)` | decide | Game-feel helper; scope choice. Hidden `Time.realtimeSinceStartup`; pass time in. |
| `Oscillate(Vector2, startTime, speed, ...)` | decide | Same; 8 parameters, use a settings struct if kept. |
| `Set(Vector2, Vector2)` | drop | Returns `_Values`; ignores the receiver. |
| `Set(Vector2, Axis, float)` | decide | Part of the `Axis` set. |
| `Set(Vector2, Axis, Vector2)` | decide | Part of the `Axis` set; if kept, simplify to one switch instead of `Get` + chained `Set`. |
| `Smaller(Vector2, Vector2)` | modernize | "Any component smaller"; rename `AnyLessThan`. |
| `ToVector3(Vector2)` | drop | Implicit `Vector2` to `Vector3` conversion exists. |
| `ToQuaternion(Vector2)` | drop | Wraps `Quaternion.Euler`; name hides Euler-degrees semantics. |
| `WithX/WithY(Vector2, float)` | keep | Useful in expressions. |
| `WithXY(Vector2, x, y)` | drop | Equals `new Vector2(x, y)`; ignores the receiver. |
| `WithXY(Vector2, value)` | drop | Equals `new Vector2(v, v)` / `Vector2.one * v`. |

## Vector3Extensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Angle(Vector3, Vector3)` | modernize | Same BUG/doc mismatch as Vector2 (Y-negated heading, Z ignored). `a.Angle(b)` vs `Vector3.Angle(a, b)` give different results: rename. |
| `Average(Vector3)` | keep | No built-in. |
| `Clamp(Vector3, Vector3, Vector3)` | keep | Could be `Vector3.Max(min, Vector3.Min(v, max))` to drop the Mathematics dependency. |
| `Direction(Vector3, Vector3)` | modernize | Same naming issue as Vector2. |
| `Distance(Vector3, Vector3)` | replace | `Vector3.Distance`. |
| `Divide/Minus/Multiply/Plus(Vector3, Axis, float)` | decide | Same `Axis`-set choice as Vector2. |
| `Divide(Vector3, float)` | drop | `/` operator. |
| `Divide(Vector3, Vector3)` | keep | No built-in component-wise divide. |
| `Minus(Vector3, float)` / `Plus(Vector3, float)` | keep | No built-in scalar add. |
| `Minus(Vector3, Vector3)` / `Plus(Vector3, Vector3)` | drop | Operators. |
| `Multiply(Vector3, float)` | drop | `*` operator. |
| `Multiply(Vector3, Vector3)` | replace | `Vector3.Scale`. |
| `Get(Vector3, Axis)` | decide | Part of the `Axis` set. |
| `Get2DLookAtRotation(Vector3, Vector3, ...)` | modernize | Duplicate of the Vector2 version; forward to it. Document the -90 default. |
| `Get3DLookAtRotation(Vector3, Vector3, ...)` | modernize | BUG: if `_Up` is +-`Vector3.right` and the direction is collinear with it, `math.cross` returns zero, `math.normalize` returns NaN, and the `< .01f` fallback never fires (NaN compare is false), giving a NaN rotation. Check `sqrMagnitude` before normalizing or use `math.normalizesafe`. `_LocalAxis` collinear with `_Up` is also degenerate (verify Unity's behaviour). |
| `GetBiggest(IEnumerable<Vector3>)` | modernize | Same BUG and fixes as Vector2 (`Vector3.Max`, span overload, no enumerator boxing). |
| `GetSmallest(IEnumerable<Vector3>)` | modernize | Same BUG and fixes (`Vector3.Min`). |
| `GetPointAround(Vector3, Vector3, ...)` | modernize | Correct in 3D. Use `math.radians`/`Mathf.Deg2Rad`; document the angle-zero reference; split the editor `Draw` call out; `TryXxx` instead of `Debug.LogError` if used on hot paths. |
| `Greater(Vector3, Vector3)` | modernize | Rename `AnyGreaterThan`. |
| `HasReachedTarget(Vector3, origin, target, pct)` | modernize | `_toTarget` and `_direction` are the same vector; simplify to `Vector3.Dot(cur - origin, dir) >= pct * dir.sqrMagnitude`. Document that `origin == target` always returns true. |
| `Max(Vector3)` | modernize | BUG: both branches assign `_Vector3.x`, so it always returns `x`; `(1, 5, 9).Max()` returns 1. Use `Mathf.Max(x, Mathf.Max(y, z))` (or `math.cmax`). |
| `MidPoint(Vector3, Vector3)` | keep | Clear and cheap. |
| `Operation(Vector3, Operation, Axis, float)` | decide | Same as Vector2. |
| `Operation(Vector3, Operation, Vector3)` | decide | Same as Vector2. |
| `Oscillate(Vector3, speed, ...)` | decide | Game-feel helper. Only X and Y oscillate; doc says "around this Vector3". Hidden time read. |
| `Oscillate(Vector3, startTime, speed, ...)` | decide | Same. |
| `Set(Vector3, Vector3)` | drop | Returns `_Values`; ignores the receiver. |
| `Set(Vector3, Axis, float)` | decide | Part of the `Axis` set. |
| `Set(Vector3, Axis, Vector3)` | decide | Part of the `Axis` set; simplify to one switch. |
| `Smaller(Vector3, Vector3)` | modernize | Rename `AnyLessThan`. |
| `ToVector2(Vector3)` | drop | Implicit `Vector3` to `Vector2` conversion exists. |
| `ToQuaternion(Vector3)` | drop | Wraps `Quaternion.Euler`. |
| `WithX/WithY/WithZ(Vector3, float)` | keep | Useful in expressions. |
| `WithXY/WithXZ/WithYZ(Vector3, a, b)` | keep | Same. |
| `WithXY/WithXZ/WithYZ(Vector3, value)` | keep | Same. |
| `WithXYZ(Vector3, x, y, z)` | drop | Equals `new Vector3(x, y, z)`. |
| `WithXYZ(Vector3, value)` | drop | Equals `Vector3.one * v`. |

## Vector4Extensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ToQuaternion(Vector4)` | modernize | No built-in conversion. Document that the result isn't normalized. |

## QuaternionExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Divide(Quaternion, Axis, float)` | drop | Arithmetic on `eulerAngles` depends on Unity's decomposition (0..360 wrap, re-expression past 90 degrees X): an angle of -10 reads as 350, so dividing by 2 gives 175, not -5. Reads `eulerAngles` up to 3 times per call. |
| `Multiply(Quaternion, Axis, float)` | drop | Same Euler-decomposition problem (350 * 2 wraps to 340, not -20). |
| `Minus/Plus(Quaternion, Axis, float)` | modernize | Single-axis Y is `Quaternion.AngleAxis(v, Vector3.up) * q`; Z is `q * Quaternion.AngleAxis(v, Vector3.forward)` (Unity Euler order ZXY). X and combined axes still need Euler; read `eulerAngles` once. |
| `Set(Quaternion, Axis, float)` | modernize | Read `eulerAngles` once; document that the other axes come from Unity's decomposition, which may differ from what was set. |
| `ArgumentOutOfRangeException(string, Axis)` (private) | modernize | Rename (shadowing the type name is confusing), e.g. `InvalidAxis`. Throw path only, so the interpolation is fine. |
| `ToVector4(Quaternion)` | keep | No built-in conversion. |
| `WithX(Quaternion, float)` / `WithY(Quaternion, float)` | modernize | Single `eulerAngles` round-trip; document decomposition caveat. |
| `WithZ(Quaternion, float)` | modernize | BUG: calls `WithY(_Z)`, so it sets the Y angle, not Z. |
| `WithXY/WithXZ/WithYZ/WithXYZ(Quaternion, ...)` | modernize | BUG: sets `eulerAngles` once per axis; after the first set, Unity may re-decompose (e.g. X=100 reads back as X=80, Y+180, Z+180), so the next step keeps the altered angles. Setting X=100 and Y=0 doesn't give `Quaternion.Euler(100, 0, z)`. Read once, build `Quaternion.Euler(x, y, z)` once. |

## PlaneExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ProjectPointOnPlane(Plane, Vector3)` | replace | `Plane.ClosestPointOnPlane`. BUG: sign is wrong. Unity planes satisfy `dot(n, p) + distance = 0`, but this returns a point with `dot(n, p) = +distance`. `new Plane(Vector3.up, new Vector3(0, 5, 0))` (distance -5) projects the origin to (0, -5, 0) instead of (0, 5, 0). |

## RectExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Extends(Rect)` | modernize | Rename to `Extents` (matches `Bounds.extents`; "Extends" is a typo). Body can be `rect.size * .5f`. |

## RangeExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEnumerator(Range)` | decide | Keep `foreach (var i in 2..5)` or drop. If kept: BUG: end is inclusive, contradicting C# `Range` (exclusive end), so `0..3` yields 0, 1, 2, 3. BUG: `^n` (from-end) indices are read as plain values (`^1` acts as 1). Missing `<param>` doc. |

## ColorExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `BlendColors(Color, string, float)` | drop | BUG: `StringExtensions.HexToRGB` builds `new Color(R, G, B)` from bytes 0-255 without dividing by 255, so the blend mixes a 0-1 color with a 0-255 one. Uses `System.Drawing` (verify availability on all Unity platforms). Use `ColorUtility.TryParseHtmlString` + `Color.LerpUnclamped` at the call site. |
| `BlendColors(Color, Color, float)` | replace | `Color.LerpUnclamped(a, b, t)` (or `Color.Lerp` for clamped `t`). Returning a hex string mixes blending with formatting, allocates, and drops alpha. |
| `ByteToFloat(Color)` | replace | Use `Color32` (0-255) and its implicit conversion to `Color`. Stray `;;`. |
| `ToHex(Color)` | replace | `"#" + ColorUtility.ToHtmlStringRGB(c)` (or `RGBA`). BUG: no clamping; HDR `r = 1.5` gives `"17F"` (3 digits), negative gives `"FFFFFFxx"`. `AggressiveInlining` on a string-allocating method gains nothing. |
| `WithAlpha(Color, float)` | keep | Common, cheap, no built-in. |

## Summary
Counts (rows, overloads grouped): keep 22, modernize 33, replace 11, drop 36, decide 26 (128 rows). Rows carrying a BUG: 26.

Top 5 most valuable improvements:
1. Fix silent wrong-result BUGs before porting: `Vector3.Max` (always returns x), `PlaneExtensions.ProjectPointOnPlane` (wrong sign; replace with `Plane.ClosestPointOnPlane`), `Quaternion.WithZ` (sets Y), `GetBiggest`/`GetSmallest` (0 seed).
2. Rebuild `Quaternion.With*`/`Plus`/`Minus`/`Set` to read `eulerAngles` once and build one `Quaternion.Euler`, using `AngleAxis` for single-axis Y/Z; drop Euler `Multiply`/`Divide`.
3. Fix `TrimTrailingZero` (strips integer zeros, culture separator, float binary noise) with a custom numeric format and a `TryFormat(Span<char>)` path.
4. Fix or drop `NumericEnumerator`-based `foreach` over numbers/ranges (starts at 1, inclusive end, ignores `^`, `long.MaxValue` hang); and fix `AsEnum<T>` (reads past an int for `long` enums; `unmanaged, Enum` constraint).
5. Cut the wrapper surface (operator/implicit-conversion/`Mathf` duplicates, receiver-ignoring `WithXYZ`/`Set`) and decide the `Axis`/`Operation` enum ops, the Oscillate family, and the `com.unity.mathematics` dependency (Float3Extensions plus trivial `math.*` calls elsewhere).
