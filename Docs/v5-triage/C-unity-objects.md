# Triage C: Unity object extensions

Applies to every kept member: move to namespace `MomSesImSpcl.Utilities`, redo XML docs to the plugin format (`<br/>` line ends, `<see cref>`, warnings in `<b>`), drop `_Visualize`/`Draw.Sphere` debug parameters from math helpers (they mix drawing into calculations and push methods past 4 parameters). `[MethodImpl(AggressiveInlining)]` stays only where a measurement shows the call matters (reuse-and-extensions rule).

## AnimatorExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ParameterNameToHash(Animator, string)` | modernize | Editor validation uses LINQ `All` with a capturing lambda; use a plain loop. Doc must say "call once and cache in a `static readonly int`". Replace the `#if ANIMATION` guard (nothing in the package defines it) with no guard, or an asmdef `versionDefines` entry on `com.unity.modules.animation`. Verify: `Animator.parameters` is empty while the Animator is inactive or not initialized, which would make validation throw for valid names. |
| `StateNameToHash(Animator, string, string, out int)` | modernize | BUG: `ValidateState` calls `HasState(-1, …)` before checking `_layerIndex == -1`, so an unknown layer name reaches `HasState` with an invalid index (verify whether it logs or throws). Check the layer first. `GetLayerIndex` runs twice in the editor; pass the index through. |

## CameraExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `CanvasToWorldPosition(Camera, RectTransform, Vector2)` | modernize | BUG: the `Vector2` viewport point becomes a `Vector3` with z = 0, so `ViewportToWorldPoint` returns the camera position for every input on a perspective camera. Add a distance parameter. Also assumes the canvas rect fills the viewport; document that. Reads `_Canvas.rect` twice. |
| `CalculateFrustumPoints(Camera, Vector3 / float, bool, bool)` → `Vector3[]` | modernize | BUG: midpoint mode overwrites in place, so index 3 uses the already-overwritten `[0]` (gets `(c3 + mid01) / 2`, not `(c3 + c0) / 2`). Returns a pooled array; the doc never says the caller owns it and must return it. Take a caller-owned `Vector3[]` (length 4) or return a small struct of 4 corners. Uses the package `Distance` extension; `Vector3.Distance` does the same. |
| `CalculateFrustumPoints(Camera, int, Vector3 / float, bool, bool)` → `Vector3` | modernize | Builds all 4 corners to return one; no index check (index 4+ throws). Compute one corner directly or take a `Corner`-style enum. Inherits the midpoint BUG above. |
| `CalculateFrustumPointsAtHeight(Camera, float, bool, bool)` | modernize | Returns a pooled array without ownership doc; `_Visualize` is not forwarded consistently. When the forward ray never reaches the height, distance is `Infinity`/negative and the corners are garbage before the plane cast; return `bool` (TryXxx) instead of logging a warning with string interpolation and the package `Bold()` helper. |
| `CalculateMouseAngle(Camera, Vector3)` | modernize | Reads legacy `Input.mousePosition`, which throws when Active Input Handling is "Input System Package" only. Take the screen point as a parameter (`ScreenAngleTo(Vector2 screenPoint, Vector3 world)`). Points behind the camera give a mirrored angle; document it. |
| `CalculateSize(Camera, float, bool)` | modernize | Transforms 4 corners and needs `Unity.Mathematics.math.distance`. Closed form is cheaper: perspective height = `2 * d * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)`, ortho height = `2 * orthographicSize`, width = height × `aspect` (verify for physical cameras with lens shift/gate fit). Doc wrongly says it returns `Screen.width/height`; it is the world-space frustum size. |
| `WorldPointToLocalPointInRectangle(Camera, Canvas, Vector3)` | modernize | Passes `_Canvas.worldCamera` even for Screen Space Overlay canvases, where `RectTransformUtility` expects `null` (verify whether a stale serialized camera breaks it). Ignores the `bool` result; return `TryXxx`. Overlaps `RectTransformExtensions.WorldToCanvasPosition`; keep one. |

## ColorOverLifetimeExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SetColors(ColorOverLifetimeModule, Color)` | modernize | BUG: reads `color.gradient`, which is null unless the mode is `Gradient` (e.g. mode `Color` → NullReferenceException), and always writes back as single-gradient mode, silently converting `TwoGradients`/`RandomColor`. Handle by `MinMaxGradient.mode`. `colorKeys` getter allocates a new array per call; fine off hot paths, document it. |
| `SetColor(ColorOverLifetimeModule, int, Color)` | modernize | Same null/mode BUG; no index check (out of range throws). |

## ComponentExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetComponentInChildren<T>(Component, bool, bool, bool)` | modernize | Forwarder to the `GameObject` version; inherits its bugs. Keep one implementation on `Component` (a `GameObject` overload can call `.transform`). |
| `GetComponentsInChildren<T>(Component, bool, bool, bool)` | modernize | Same; inherits the self-only BUG below. Change the return type from a lazy `IEnumerable<T>` to filling a caller `List<T>`. |

## CornerExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Corner` (enum the file extends) | decide | Unity's `TextAnchor` has the same 9 names in the same order. Owner chooses: replace `Corner` with `TextAnchor` (no new type) or keep a package enum (clearer name outside text). |
| `GetDirection(Corner)` | keep | Correct; doc should say diagonals are not normalized (length √2). |
| `GetPivot(Corner)` | keep | Correct; also the building block for `RectTransformExtensions.WorldCorner` (see there). |
| `GetRotation(Corner)` | keep | Correct z angles; default arm returns `Vector2.zero` via implicit conversion, use `Vector3.zero` for clarity. |
| `IsDiagonal(Corner)` | modernize | Doc typo "Checker whether". |

## GameObjectExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetComponentInChildren<T>(GameObject, bool, bool, bool)` | modernize | BUG: `_OnlyDirectChildren = true, _ExcludeSelf = false` still skips the object's own components. Allocates a full array per child (`GetComponentsInChildren` then takes the first); use `child.GetComponentInChildren<T>(includeInactive)`. Use `TryGetComponent` instead of `GetComponent` + `is {}`: verify that `GetComponent` returns an editor fake-null for a missing component, which `is {}` treats as found. Direct-child filter uses `activeSelf`; Unity's own filter is `activeInHierarchy`. |
| `GetComponentsInChildren<T>(GameObject, bool, bool, bool)` | modernize | BUG: with both flags false it returns `GetComponents<T>()` (self only), not children; should be `GetComponentsInChildren<T>(includeInactive, list)`. Same self-skip, fake-null and per-child array issues as above. Iterator allocates; fill a caller `List<T>` (Unity's `GetComponentsInChildren<T>(bool, List<T>)` pattern). |

## MaterialExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `TryGetInt(Material, int / string, out int, bool)` | modernize | Replace the generic `TypeCode` + `Unsafe.As` dispatch with direct calls: `HasInteger(id) ? GetInteger(id)`. `HasProperty` is true for a property of any type, so a float property reports success with a wrong value. Verify: `GetInteger` vs legacy ShaderLab `Int` properties (stored as float, read by `GetInt`/`GetFloat`). Doc: prefer the `int` id overload with a `static readonly` `Shader.PropertyToID`. |
| `TryGetFloat(Material, int / string, out float, bool)` | modernize | Same; use `HasFloat` + `GetFloat`. Logging uses interpolation and the package `Bold()`; keep logging editor-only or drop `_PrintIfNotFound`. |
| `TryGetColor(Material, int / string, out Color, bool)` | modernize | Same; use `HasColor` + `GetColor`. Verify `System.Runtime.CompilerServices.Unsafe` availability under .NET Standard 2.1 is no longer needed once the dispatch is gone. |

## MonoBehaviourExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `RectTransform<T>(T) where T : MonoBehaviour` | replace | `transform as RectTransform` (or `(RectTransform)transform` to fail loudly). The generic adds nothing; UI `Graphic` already has `rectTransform`. |

## RectTransformExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `WorldCorner(RectTransform, Corner)` | modernize | Rent-a-pooled-array + `GetWorldCorners` is replaceable by one call with no array: `rt.TransformPoint(rect.min + Vector2.Scale(rect.size, corner.GetPivot()))`. Same result under an affine transform, 0 B. |
| `WorldCornerOffset(RectTransform, Corner, Corner, float)` | modernize | Same no-array rewrite. `_Percentage` is passed to clamped `Vector3.Lerp` (0–1), so 50 "percent" lands on `_To`; rename to `t` / `normalized` and doc the range. Rename method (e.g. `LerpWorldCorners`). |
| `ToWorld(RectTransform, Func<RectTransform, Vector3>)` | drop | Trivial `rt.TransformPoint(f(rt))`; the delegate invites closure allocations. |
| `ViewportToCanvasPosition(RectTransform, Vector3)` | modernize | Equals `rect.min + Vector2.Scale(rect.size, viewport)` keeping z (don't use `Rect.NormalizedToPoint`: it clamps). Reads `rect` 3 times. Doc must say it assumes the rect fills the viewport (root canvas). |
| `WorldToCanvasPosition(RectTransform, Camera, Vector3)` | modernize | Points behind the camera (viewport z < 0) map mirrored; return `TryXxx` or doc it. Duplicates `CameraExtensions.WorldPointToLocalPointInRectangle` with different assumptions; keep one (the `RectTransformUtility` route handles camera-space canvases and scale). |

## SelectableExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetNextActive(Selectable, MoveDirection)` / `(…, out Selectable)` | modernize | BUG: infinite loop when navigation cycles without returning to the start, e.g. A→B→C→B with B and C non-interactable. Bound the walk (visited count or max steps). Use `IsInteractable()` (also respects `CanvasGroup.interactable`) instead of `.interactable`. Replace `[CanBeNull]` with `#nullable enable`; rename `FindNextInteractable`. |

## TransformExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Unity.Mathematics` dependency (`float2`/`float3` members) | decide | Owner decides whether the package depends on `com.unity.mathematics`. If not, the `float2`/`float3` rows below are dropped outright. |
| `AsRectTransform(Transform)` | replace | `transform as RectTransform`; the package `As<T>` wrapper adds nothing. |
| `EulerAngles` / `LocalEulerAngles` (`float3`) | replace | Implicit `Vector3`→`float3` conversion: `(float3)t.eulerAngles`. Current code reads the property 3 times (3 native calls plus 3 quaternion→euler conversions). |
| `GetDistanceToHeight(Transform, float)` | modernize | Returns a negative value when the height is behind and `+Infinity` when level; doc both or make it `TryGetForwardDistanceToHeight`. Name should say "along forward". |
| `GetPointAtDistance(Transform, float, Direction)` | drop | `t.position + t.forward * d` is clearer at the call site; missing default arm throws `SwitchExpressionException` on an undefined enum value. |
| `Local(Transform, Axis / Vector3, …, Operation, …)` (2 public overloads) | replace | `Transform.TransformPoint(offset)` (axis form: `TransformPoint(Vector3.right * d)`). BUG: the base vector is `Vector3.zero`, so `Multiply` gives zero and `Divide` gives zero or NaN; result is always `t.position`, contrary to the doc. 7 parameters. |
| `Local(Transform, Axis / Vector3, Vector3 angles, …)` (2 public overloads) | modernize | BUG: `Quaternion.Euler(_Angles - localEulerAngles)` is not a rotation composition; with `_Angles = 0` and a 90° y rotation it rotates the offset by -90° instead of not at all, and multi-axis differences are wrong. Mixes world position with local scale/rotation, so parented transforms give wrong results. Correct form: `t.position + Quaternion.Euler(angles) * Vector3.Scale(offset, t.lossyScale)`. |
| `LocalPosition2` / `Position2` / `LocalPosition3` / `Position3` | replace | `(float3)t.position`, `((float3)t.position).xy`. Current code reads `position` 2–3 times (each a native world-position computation). |
| `Rotation2D` / `LocalRotation2D` | drop | Niche and misnamed: it zeroes z, which is the 2D rotation axis in Unity, so "2D" means the opposite. Zeroing one euler component of a decomposed rotation is also ambiguous. |
| `SignedEulerAngles` / `SignedLocalEulerAngles` | modernize | Useful (inspector-style −180..180). Local overload's doc says `eulerAngles`; fix. Depends on `Math.UnsignedToSignedAngle` (other triage); `Mathf.DeltaAngle(0, a)` per component is the built-in equivalent. |
| `ToWorld(Transform, Func<Transform, Vector3>)` | drop | Trivial `t.TransformPoint(f(t))`; delegate invites closure allocations. |
| `Vector2EulerAngles` / `LocalVector2EulerAngles` | replace | Implicit `Vector3`→`Vector2` conversion: `(Vector2)t.eulerAngles`. |
| `Vector2Position` / `LocalVector2Position` | replace | Implicit `Vector3`→`Vector2` conversion: `(Vector2)t.position`. |

## UnityEngineObjectExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Get<T>(Object) where T : Object` | modernize | BUG: `is T` / `is Component` bypass Unity null, so a destroyed object is returned as-is or `GetComponent` throws `MissingReferenceException`; check `_Object == null` first. BUG: `T` = a non-component `Object` (e.g. `Material`) reaches `GetComponent<T>()`, which throws `ArgumentException`. ScriptableObject branch and final `as T` are dead. Make it `TryGet<T>(out T)` with `TryGetComponent`, constraint `class` to allow interfaces. |

## TMPInputFieldExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Deselect(TMP_InputField)` | modernize | Can stay: TextMeshPro ships inside `com.unity.ugui` 2.x in Unity 6 (verify the `Unity.TextMeshPro` asmdef name). Replace `#if TMP` (defined nowhere in the package) with an asmdef reference/`versionDefines` on `com.unity.ugui`. Verify `ReleaseSelection()` exists in that version and whether `EventSystem.current.SetSelectedGameObject(null)` is also needed. |

## BankExtensions.cs (FMOD)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetBankName(Bank)` | drop | FMOD-bound; the only general part is "text after last `/`", already covered by string helpers (`Path.GetFileName`-style). |

## EventInstanceExtensions.cs (FMOD)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetParameterId(EventInstance, string)` | drop | FMOD-bound; ignores both `RESULT` codes (silent errors). |
| `ReleaseIfValid(EventInstance)` | drop | FMOD-bound. |
| `StartIfValid(EventInstance)` | drop | FMOD-bound. |

## EventReferenceExtensions.cs (FMOD)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEventDescription(EventReference)` / `(…, out bool)` | drop | FMOD-bound wrappers of `RuntimeManager.GetEventDescription`. |
| `GetParameterId(EventReference, string)` | drop | FMOD-bound; ignores `RESULT`. |
| `PlayOneShot(EventReference, string / string[], float / float[])` | drop | FMOD-bound; no length check between names and values arrays. |
| `PlayOneShot(EventReference, Type, STOP_MODE, …)` (3 overloads) | drop | FMOD-bound. BUG: when a previous instance exists, `StopAndRelease` sets the dictionary entry to `default` after the new instance was stored, so the new instance can never be stopped by `Stop`. Static dictionaries are never reset (domain reload off). |
| `Stop(EventReference, Type, STOP_MODE)` | drop | FMOD-bound. |

## ParameterDescriptionExtensions.cs (FMOD)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetName(PARAMETER_DESCRIPTION)` | drop | FMOD-bound; trivial (`.name` already does it via implicit `StringWrapper` conversion). |

## InputActionEventDataExtensions.cs (Rewired)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `HorizontalDirection` / `VerticalDirection` | drop | Rewired-bound. BUG: axis 0 maps to `Left`/`Down` instead of `MoveDirection.None`. If wanted, a plain `float` → `MoveDirection` helper with a dead zone is the reusable part. |

## ObscuredIntExtensions.cs (Anti-Cheat Toolkit)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsEnum<T>(ObscuredInt)` | drop | ACTK-bound. BUG: `Unsafe.As<int, T>` reads past the 4-byte int for `long`-backed enums. A boxing-free int→enum helper belongs in the enum triage, with a size check. |

## RpcTargetExtensions.cs (Netcode for GameObjects, not Photon)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ExcludeServerAndSender(RpcTarget, RpcParams, out ulong[], bool, bool)` | drop | Bound to `Unity.Netcode` (`#if NETCODE`), a package dependency. Hard-codes server id `0` instead of `NetworkManager.ServerClientId`; pooled `out` array has unclear lifetime with `RpcTargetUse.Temp`. |

## TweenExtensions.cs (DOTween)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `OnFinish<T>(T, Action)` | drop | DOTween-bound. BUG: a completed tween with auto-kill fires `OnComplete` then `OnKill`, so `_Action` runs twice. |
| `OnCompleteAdd<T>(T, Action)` | drop | DOTween-bound; allocates a closure per call. |

## UniTaskExtensions.cs (UniTask)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetResult<T>(UniTask<T>)` | drop | UniTask-bound; calling `GetResult` on a pending UniTask is invalid (throws or blocks, verify), so the helper hides a misuse. |

## Summary
Summary: keep 3, modernize 29, replace 7, drop 20, decide 2 (61 rows). Top 5 improvements: (1) `GameObject/ComponentExtensions.GetComponent(s)InChildren`: fix the self-only and self-skip BUGs, switch to `TryGetComponent` and caller-owned `List<T>`, stop allocating an array per child. (2) `TransformExtensions.Local` family: Multiply/Divide on `Vector3.zero` and the euler-subtraction rotation are both wrong; replace with `TransformPoint` and `Quaternion.Euler(angles) * Vector3.Scale(offset, lossyScale)`. (3) `CameraExtensions`: fix the midpoint overwrite and the z = 0 `CanvasToWorldPosition` collapse, use caller-owned corner storage instead of undocumented pooled arrays, closed-form `CalculateSize`, drop legacy `Input.mousePosition`. (4) `SelectableExtensions.GetNextActive`: bound the walk (infinite loop on cycles) and use `IsInteractable()`. (5) `MaterialExtensions` + `UnityEngineObjectExtensions.Get`: typed `HasFloat/HasInteger/HasColor` instead of `HasProperty` + `Unsafe` dispatch, and Unity-null/`TryGetComponent` handling for destroyed and non-component inputs.
