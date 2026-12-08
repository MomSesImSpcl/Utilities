# Triage: third-party integrations (group G)

Scope: every v4 file and `#if` block bound to a third-party plugin, at commit `2346572` (the last pre-v5 commit), under `Assets/Plugins/MomSesImSpcl/Scripts`. Target: Unity 6000.6.11f1, C# 9, .NET Standard 2.1. "verify" = not confirmed for this target.

Decision 13 brings the integrations back: each one lives in its own assembly `MomSesImSpcl.Utilities.<Plugin>` (plus `.Editor` where needed) that compiles only when the plugin is installed, with no `#if` blocks in shared code. Restoring an integration still goes through triage: where the plugin's current version already provides a helper, the verdict is replace (with a `MIGRATION.md` line), and an assembly is only created when something is left to put in it. Each plugin's current API was checked against its docs or source; the sources are listed per section.

## Overview

| Plugin | v4 code | Detection (verified) | Proposed assembly | Recommended outcome |
|---|---|---|---|---|
| DOTween (free and Pro) | `TweenExtensions` (57), `CameraShake` (217), `LightFlicker` (73), `DOTween Ease Effects.txt` | DOTween adds `DOTWEEN` itself when `DOTween.dll` is imported (since 1.2.760), removes it on delete. Precompiled `DOTween.dll`, auto-referenced, no asmdef, no UPM package. | `MomSesImSpcl.Utilities.DOTween`, `defineConstraints: ["DOTWEEN"]`, `overrideReferences: false` | No assembly yet: both extensions have built-ins (`OnKill`, `onComplete +=`); CameraShake and LightFlicker stay dropped (decision 6). |
| FMOD for Unity | 12 files (1,322 lines) | No define of its own. 2.04 is the UPM package `com.fmod.fmod-for-unity` per the docs, but the 2.04.00 tarball from fmod.com installs as `com.fmod.fmod-for-unity.v204`; 2.03 converted by hand is `com.firelight.fmod-for-unity`; folder installs have nothing. Asmdefs `FMODUnity`, `FMODUnityEditor`. | `MomSesImSpcl.Utilities.FMOD` (+ optional `.Editor`), `versionDefines` on both package names set `FMOD`, `defineConstraints: ["FMOD"]`; folder users set `FMOD` by hand | Keep: parameter `PlayOneShot` overloads (fixed) and `BankReference`. The rest is covered by FMOD itself (`FMOD.GUID`, `StudioEventEmitter`, editor `EventManager`). |
| Rewired | `InputActionEventDataExtensions` (37), `CustomRewiredStandaloneInputModule` (129) + editor (16) | No define, no asmdef (removed in 1.1.8.3). The input module is loose source in firstpass assemblies, which no asmdef can reference. | `MomSesImSpcl.Utilities.Rewired`, `defineConstraints: ["REWIRED"]` (manual define), or a UPM sample | Drop all three, or keep the extension in an assembly and ship the module as a sample. |
| Anti-Cheat Toolkit | `ObscuredIntExtensions` (28), `#if ACTK_IS_HERE` in `AsEnumDrawer` (36) | `ACTK_IS_HERE` is ACTk's documented manual option (Settings checkbox). Asmdefs `ACTk.Runtime`, `ACTk.Editor`. | `MomSesImSpcl.Utilities.ACTk(.Editor)`, `defineConstraints: ["ACTK_IS_HERE"]` | No assembly: `AsEnum` becomes `((int)x).AsEnum<T>()`; the shared `AsEnumDrawer` learns ObscuredXxx through their conversion operators, with no ACTk code. |
| Steamworks.NET | `#if STEAMWORKS_NET` in `PlatformDetector` (~9) | Adds `STEAMWORKS_NET` itself, for the selected Standalone target only. UPM git-URL install `com.rlabrecque.steamworks.net` supports `versionDefines`. | `MomSesImSpcl.Utilities.Steamworks`, `versionDefines` ≥ 2025.165.0 | Drop and document `SteamUtils.IsRunningOnSteamHardware()`; v4's `IsSteamRunningOnSteamDeck` no longer exists. |
| UniTask | `UniTaskExtensions` (25), `#if UNITASK` in `ObjectPoolExtensions` | UPM `com.cysharp.unitask` (2.5.11) → `versionDefines`. | `MomSesImSpcl.Utilities.UniTask` | No assembly: `GetResult` only hides a misuse; v5 `PreloadAsync` returns `Awaitable`, and UniTask ships `AsUniTask()`. |
| ZLinq | `ValueEnumerableExtensions` (47), `#if ZLINQ` in `TypeExtensions` | Core is a NuGet DLL (no package name); only `com.cysharp.zlinq` (ZLinq.Unity) is a UPM package. | `MomSesImSpcl.Utilities.ZLinq`, keyed on `com.cysharp.zlinq` | No assembly: ZLinq's own `ToArrayPool()` returns `PooledArray<T>`; the v4 code no longer compiles against ZLinq 1.x. |
| Netcode for GameObjects | `RpcTargetExtensions` (37) | UPM `com.unity.netcode.gameobjects` (2.13.3) → `versionDefines`. Asmdef `Unity.Netcode.Runtime`. | `MomSesImSpcl.Utilities.Netcode`, define `MOMSESIMSPCL_NETCODE` | **Keep**: `ExcludeServerAndSender` → `NotServerAndSender`, fixed. No built-in target excludes server and sender. |
| VR_BUILD | `#if VR_BUILD` in `PlatformDetector` (~4) | Hand-set define, no plugin. | none | Drop: `GetInputSource` is already gone in v5. |
| Odin Inspector (leftovers) | RegexTester, Title, Rotator, Test, SerializedSingletonMonoBehaviour, Odin parts of EnumExtensions / IEnumerableExtensions, SwingingLineRenderer | Odin adds `ODIN_INSPECTOR` (+ `_3`, …) on every editor load; the define stays after Odin is removed. | existing `MomSesImSpcl.Utilities.Odin.Editor` | Nothing restored: all drop or replace (`[Title]`/`[Header]`, `ToDictionary`). |
| Roslyn | `RuntimeCodeExecutor` (251), `ICodeGenerator` (29), 7 bundled DLLs (13 MB) | User installs Roslyn: UnityNuGet `org.nuget.microsoft.codeanalysis.csharp` → `versionDefines`; NuGetForUnity → manual define. Unity 6.6 caps Roslyn at 4.13.0. | `MomSesImSpcl.Utilities.Roslyn.Editor` | Drop (personal debug tool, Mono/editor only). |

`versionDefines` only key on Unity packages and modules (Unity manual, asmdef *includes*), so folder plugins need a define of their own or one the user sets. An asmdef reference to a missing assembly does not exclude code by itself, so every integration assembly needs a `defineConstraints` entry. Folder-plugin defines that the user sets by hand stay set after the plugin is removed, and the assembly then fails to compile: the README must say so.

## Decide items for Mark

Recommendations are marked ✓. Numbers are referenced in the per-plugin sections below.

**Owner decisions (2026-12-06):** Mark accepted every ✓ recommendation, G1–G24. Result: two integration assemblies (`MomSesImSpcl.Utilities.Netcode`, `MomSesImSpcl.Utilities.FMOD`), ObscuredXxx support in the shared `AsEnumDrawer` through conversion operators, and README/`MIGRATION.md` notes for everything dropped.

**DOTween**
- G1. TweenExtensions: ✓ replace with DOTween's built-ins (`OnKill`, `onComplete +=`), or keep two null-safe fluent helpers.
- G2. CameraShake: ✓ keep dropped (decision 6; `Camera.DOShakePosition` and Cinemachine Impulse cover it), or restore as a DOTween-only component (rewrite).
- G3. LightFlicker: ✓ keep dropped, or restore (DOTween-only, or dependency-free in core).
- G4. With G1–G3 as recommended the DOTween assembly is empty: ✓ don't create it now (the recipe stays documented), or create it anyway.

**FMOD**
- G5. Detection: ✓ `versionDefines` on `com.fmod.fmod-for-unity`, `com.fmod.fmod-for-unity.v204` (added after the 2.04.00 check, PR #19) and `com.firelight.fmod-for-unity` (≥ 2.3.0) plus a manual `FMOD` define for folder installs; or an editor script that adds the define when the `FMODUnity` assembly exists. Symbol name: ✓ `FMOD` (v4-compatible) or `MOMSESIMSPCL_FMOD`.
- G6. Type-keyed `PlayOneShot`/`Stop`: ✓ drop (use `StudioEventEmitter` or an owned `EventInstance`), or rewrite as a small owning handle.
- G7. `FMODParameter` + `ParameterLabel`: ✓ drop, or rewrite as one serializable `EventParameter` with a drawer fed by FMOD's editor cache.
- G8. `FMODHelper`: ✓ drop, or keep thin editor wrappers over FMOD's undocumented `EventManager`.
- G9. `BankReference`: ✓ keep in the FMOD assembly (per-bank sample preload), or drop for `[BankRef] string` + `StudioBankLoader`.
- G10. FMOD versions to support and test: ✓ 2.03.15 and 2.04.00 (neither lists Unity 6.6 yet).

**Rewired**
- G11. ✓ drop all three files; or keep the extension in `MomSesImSpcl.Utilities.Rewired` and ship the input module as a UPM sample (`Samples~/Rewired`); or require a user-made `Rewired.asmdef` (fragile).
- G12. Skip non-interactable Selectables on Explicit navigation independent of Rewired: ✓ not now, or a small `IMoveHandler` component in core.
- G13. Define name if anything Rewired stays: ✓ `REWIRED` (v4 name) or `MOMSESIMSPCL_REWIRED`.

**Anti-Cheat Toolkit**
- G14. `ObscuredInt.AsEnum`: ✓ drop and document `((int)value).AsEnum<T>()`, or keep in `MomSesImSpcl.Utilities.ACTk`.
- G15. `[AsEnum]` on ObscuredXxx fields: ✓ generic support in the shared drawer through the type's conversion operators (no ACTk code, no define); or an accessor-registration hook filled by `MomSesImSpcl.Utilities.ACTk.Editor`; or no support (v5 today).

**Steamworks.NET**
- G16. Steam hardware detection: ✓ drop and document `SteamUtils.IsRunningOnSteamHardware()`, or a `MomSesImSpcl.Utilities.Steamworks` assembly with a cached `SteamHardware.Current`.
- G17. If kept: ✓ UPM git-URL installs only (`versionDefines`), or also folder installs through `STEAMWORKS_NET`.

**UniTask, ZLinq, Netcode**
- G18. UniTask assembly: ✓ none, or an empty one for future helpers.
- G19. ZLinq assembly: ✓ none; or keyed on `com.cysharp.zlinq`; or a manual define.
- G20. Netcode minimum version: ~~2.0.0~~ ✓ 2.11.0 (changed after the release check, PR #18: 2.0.0–2.10.0 don't compile on Unity 6000.6), or 1.8.1 (API floor, untested).

**VR, Odin, Roslyn**
- G21. Runtime "XR device active" helper: ✓ no, or `XRSettings.isDeviceActive` in core via `versionDefines` on `com.unity.modules.xr`.
- G22. Stale `ODIN_INSPECTOR` after Odin removal: ✓ document in the README (no detector can run while the assembly fails to compile).
- G23. Odin constraint symbol: ✓ `ODIN_INSPECTOR`, or `ODIN_INSPECTOR_3`.
- G24. RuntimeCodeExecutor: ✓ drop; or an editor-only `MomSesImSpcl.Utilities.Roslyn.Editor` window; or a separate package.

## Not verified

- DOTween: whether `onKill` fires once for tweens nested in a Sequence.
- FMOD: the 2.04 source isn't public, so its asmdef names, GUIDs and package version string are unconfirmed; neither 2.03.15 nor 2.04.00 lists Unity 6.6; whether the `…WithLabel` setters exist in 2.02.
- `||` in `defineConstraints`: documented in the 2022.3 manual, truncated on the 6000.6 page.
- ACTk: asmdef names in 6.9.3 (read from a 6.0.0 install); whether `boxedValue` round-trips the obscured fields.
- Rewired: install path read from a local 1.1.58.4 install.
- UniTask `.unitypackage` installs: whether they add a define.
- Netcode: what `ServerClientId` means in distributed-authority mode; whether NGO's IL post-processor skips the new assembly cleanly.
- ZLinq: whether `PooledArray.Dispose` clears arrays of value types.
- Odin 4.x: which version symbols it adds (`ODIN_INSPECTOR_4`?).
- Roslyn: whether `CSharpScript` runs on Unity's Mono; how `Assembly.Load(byte[])` fails under IL2CPP.
- None of the plugins is installed in this repo, so no integration is compile-tested yet; each plugin PR says which ones it could install.

## Side findings

- `MIGRATION.md` (PR 1 section, WebGL `PlatformDetector`) says the `.jslib` was not shipped. v4 did ship `Plugins/WebGL/PlatformDetector.jslib`, but it exports `IsHandheldDevice`, not `IsMobileDevice`. Wording fix only.

## DOTween

v4 had a small DOTween footprint, all gated on `#if DOTWEEN`: `Scripts/Extensions/TweenExtensions.cs` (57 lines, 2 methods), `Scripts/Components/CameraShake.cs` (217 lines, also `#if UNITASK` and `#if ODIN_INSPECTOR` inside), `Scripts/Components/LightFlicker.cs` (73 lines, also `#if ODIN_INSPECTOR`), the reference text `DOTween Ease Effects.txt` (180 lines, a copy of DOTween's `Ease` enum with docs) and the `DOTWEEN` line in `Scripts/Scripting Define Symbols.txt`. No other `#if DOTWEEN` block exists at `2346572` (git grep). The v4 asmdef never referenced DOTween explicitly and the repo's `ProjectSettings.asset` has no `DOTWEEN` define, so none of this code was compiled in this repo. Current DOTween checked: **v1.3.045 (2026-10-12)**, DOTween Pro 1.0.435 on the Asset Store (same date); minimum Unity 2022.3. All members used (`Transform.DOShakePosition`, `Light.DOIntensity`, `OnComplete`, `OnKill`, `DOVirtual.DelayedCall`) live in the precompiled core `DOTween.dll`, not in the optional Modules, so free and Pro behave the same.

**Detection (verified in DOTween's source).** DOTween adds the global define `DOTWEEN` by itself the moment `DOTween.dll` (or `DOTweenPro.dll` / DOTweenTimeline) is imported, before any Setup step: `UtilityWindowPostProcessor.OnPostprocessAllAssets` calls `DOTweenDefines.DOTween.Add()` (changelog 1.2.760: "when importing DOTween a DOTWEEN global define is added, and removed if DOTween is deleted"). It also adds `DOTWEENPRO` when `DOTweenPro.dll` is imported (1.3.045). Removal happens on folder delete (`OnWillDeleteAsset`) or package removal. The define is written with `PlayerSettings.SetScriptingDefineSymbolsForGroup` to every *valid* `BuildTargetGroup` (platform module loaded at that moment). Setup (Utility Panel) only adds module defines (`DOTWEEN_NOAUDIO`, `DOTWEEN_NOPHYSICS`, `DOTWEEN_NOPHYSICS2D`, `DOTWEEN_NOSPRITES`, `DOTWEEN_NOUI` (inverted), `DOTWEEN_UITOOLKIT`, `DOTWEEN_TEXTMESHPRO`, `DOTWEEN_EPO`, `DOTWEEN_TK2D`, `DOTWEEN_DEAUDIO`, `DOTWEEN_DEAUDIOV2`, `DOTWEEN_DEUNITYEXTENDED`). `DOTWEEN_TMP` is a **legacy** define (pre-1.2.050), removed by Setup; the current one is `DOTWEEN_TEXTMESHPRO`. "Create ASMDEF" is optional and writes `DOTween.Modules.asmdef` (in `DOTween/Modules/`) plus, with Pro, `DOTweenPro.Scripts` and `DOTweenPro.EditorScripts` (and `DOTweenTimeline.Scripts` / `.EditorScripts`). These files are generated text with fresh GUIDs, so reference them by name only. DOTween itself is a precompiled `DOTween.dll` with no asmdef; its `.meta` (GUID `a811bde74b26b53498b4f6d872b09b6d`) has no `isExplicitlyReferenced`, so Auto Referenced is on and every asmdef with `overrideReferences: false` sees it. **No official UPM package exists**: `com.demigiant.dotween` is not on OpenUPM (404) and the changelog never mentions UPM; DOTween's editor code only *recognises* that package name for user-wrapped installs (`EditorUtils.PackageName`), and community mirrors use other names. So `versionDefines` cannot detect it. **Proposal:** one runtime assembly `MomSesImSpcl.Utilities.DOTween` (rootNamespace `MomSesImSpcl.Utilities`), `references: ["MomSesImSpcl.Utilities"]`, `overrideReferences: false` (auto-reference `DOTween.dll`, as the Odin asmdef does), `defineConstraints: ["DOTWEEN"]`, `versionDefines: []`, no Editor assembly. Zero setup for free and Pro users (DOTween ≥ 1.2.760). Do not use Modules APIs (UI/Physics/Sprite/Audio shortcuts): without "Create ASMDEF" those compile into `Assembly-CSharp`, which no asmdef can reference; if ever needed, require Create ASMDEF and reference `DOTween.Modules`. Caveat: a platform module installed after DOTween does not get `DOTWEEN` (only valid groups are written); re-importing DOTween fixes it, document in README. IL2CPP: no reflection in our code; nothing to preserve. **But see Decide items: with the recommended verdicts below, nothing is left to put in this assembly.**

### TweenExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `OnFinish<T>(T, Action)` | replace | Built-in: `tween.OnKill(action)` or `tween.onKill += action` (public field `Tween.onKill`). With `autoKill` (DOTween default, `DOTween.defaultAutoKill = true`) the kill always follows completion, so `onKill` alone fires exactly once on "completed or killed". BUG (C-unity-objects.md): on completion DOTween fires `onComplete` (`Tween.cs` l.281), then auto-kill `Despawn` fires `onKill` (`TweenManager.cs` l.232), so `_Action` runs twice. New BUG: reads `_Tween.onKill` without a null check; built-in `OnComplete`/`OnKill` are null-safe, but `DOShakePosition` etc. return `null` for duration ≤ 0, so `OnFinish` throws `NullReferenceException`. New: `onKill` is not fired when the app quits (`PurgeAll(isApplicationQuitting: true)` skips callbacks), also when leaving Play Mode in the editor. Closure per call. |
| `OnCompleteAdd<T>(T, Action)` | replace | Built-in: `tween.onComplete += action` (public field `Tween.onComplete`, `TweenCallback` delegate). Same chaining, no closure, no `Action`→`TweenCallback` wrapper. v4 also NREs on a `null` tween. If a fluent form is wanted: `if (t != null) t.onComplete += a; return t;`. |

### CameraShake.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `CameraShake` (class) | decide | Dropped by decision 6. Restoring it as DOTween-only needs a rewrite: base `SingletonMonoBehaviour<T>` and `InitializationMethod` are dropped in v5; `CameraHelper.Camera` is now `Camera.main` (MIGRATION.md); `#if UNITASK` and `#if ODIN_INSPECTOR` blocks violate "no `#if` in shared code". See F-components-editor-misc.md (CameraShake). |
| Inspector debug fields `intensity`, `duration`, `strength` | drop | Debug mirrors of runtime state behind Odin `ReadOnly` (`#if ODIN_INSPECTOR`). |
| `printShakeValues` (`#if UNITY_EDITOR` serialized field) | drop | Editor-only serialized field changes the serialization layout between editor and player (verify: Unity's "different serialization layout" error in builds). Debug only. |
| Editor `Shake(...)` Odin button | drop | Odin-only test button inside a runtime class. |
| `Shake((Min,Max) duration, (Min,Max) strength, int, float, (float,float), int?)` | decide (if restored: modernize) | BUGs: `#if UNITASK` changes the meaning of `_FreezeTime` (frames vs milliseconds); `Task.Delay` path is milliseconds, documented as frames; restores `Time.timeScale = 1f` instead of the previous value; async result discarded (`CS4014`) so exceptions are lost. Fix: freeze with `DOVirtual.DelayedCall(seconds, restore, ignoreTimeScale: true)` (DOTween core) and save/restore the old `timeScale`; no UniTask/Task. v5 renames: `FloatExtensions.Clamp` → `Mathf.Clamp`; `Float3Extensions.WithXYZ` → `new float3(x)`; `Average` still exists. |
| `Shake(float, Vector3, Vector3, int, int)` | decide (if restored: keep) | Uses `Vector3Extensions.Clamp` (still in v5). |
| `KillTween()` / `static originPosition`, `static shakeTween` | decide (if restored: modernize) | BUG (new, confirms the F "verify"): leaving Play Mode, `DOTweenComponent.OnApplicationQuit` → `DOTween.Clear` → `PurgeAll(isApplicationQuitting: true)` skips `onKill`, so `shakeTween` stays non-null; without domain reload the next session calls `Kill()` on a purged tween and teleports the camera to a stale `originPosition`. Reset statics with `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`. BUG: saves/restores world `position`, but `Transform.DOShakePosition` tweens `localPosition`. Design: overwriting the camera position fights any follow script (F: prefer an additive offset; Cinemachine Impulse exists). |
| private `Shake(float, Vector3, int)` | decide (if restored: modernize) | BUG: `DOShakePosition` returns `null` when duration ≤ 0, then `OnFinish` throws. Uses `OnComplete` + `OnFinish` (double fire). Fix: one `OnKill` callback; guard duration. DOTween also offers `Camera.DOShakePosition` directly. |

### LightFlicker.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `LightFlicker` (class) | decide | Dropped by decision 6. The whole effect is one DOTween call chain (`light.DOIntensity(...).SetEase(...).OnComplete(...)`); F-components-editor-misc.md suggests a dependency-free rewrite instead. |
| `minIntensityMultiplier`, `maxIntensityMultiplier` | decide (if restored: modernize) | `[Range(0, float.MaxValue)]` makes an unusable slider; use `[Min(0)]`, and `[Range(0, 1)]` for the min multiplier: above 1 it yields a negative intensity. |
| `duration` (`SerializedTuple<float>`, `[TupleLabels]`, `#if ODIN_INSPECTOR InlineProperty`) | decide (if restored: modernize) | Drop the `#if ODIN_INSPECTOR` block. `SerializedTuple` and `TupleLabelsAttribute` exist in v5 and compile without Odin (fixes the F compile BUG for non-Odin projects); two plain floats are simpler. No check that min ≤ max. |
| `ease` (`DG.Tweening.Ease`) | decide (if restored: keep) | Fine. |
| `light` field (`#pragma warning disable CS0108, CS0114`) | decide (if restored: modernize) | Hides obsolete `Component.light`; rename (e.g. `targetLight`) and drop the pragma. |
| `Awake`, `OnEnable`, `Flicker()` | decide (if restored: modernize) | BUG: no `OnDisable` kill, so the chain keeps running while disabled, and each re-enable starts another chain (stacked flicker). Destroying the Light leaves a tween on a dead target (DOTween safe mode logs it). Fix: keep the tween, `Kill()` it in `OnDisable` (or `SetLink(gameObject, LinkBehaviour.KillOnDisable)`). `OnComplete(this.Flicker)` allocates a delegate and a tween per cycle; cache the `TweenCallback`. |

### DOTween Ease Effects.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| `DOTween Ease Effects.txt` | drop | Already drop in F-components-editor-misc.md. A copy of DOTween's `Ease` enum with prose docs; DOTween ships its own XML docs (`DOTween.XML`). Not package content. |

### Scripting Define Symbols.txt (`DOTWEEN` line)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `DOTWEEN` entry | drop | DOTween adds and removes `DOTWEEN` itself since 1.2.760; no manual step. Point the README at "install DOTween (free or Pro) ≥ 1.2.760". |

### Decide items
1. **TweenExtensions: replace with DOTween's built-ins, or keep fixed fluent helpers?** Options: (a) replace: MIGRATION.md lines `OnFinish` → `OnKill` / `onKill +=` (fires once with auto-kill), `OnCompleteAdd` → `onComplete +=`; (b) keep two one-line, null-safe helpers in `MomSesImSpcl.Utilities.DOTween` (`t.onKill += a` / `t.onComplete += a`). Recommendation: (a). The plugin already provides both; (b) adds an assembly for two one-liners.
2. **CameraShake: restore as a DOTween-only component, or keep dropped (decision 6)?** Restoring means a rewrite (no singleton, no UniTask, static reset, local vs world position, null tween, timeScale restore). Recommendation: keep dropped. `Camera.DOShakePosition` (DOTween) and Cinemachine Impulse cover it.
3. **LightFlicker: restore as a DOTween-only component, or keep dropped (decision 6)?** Restoring needs the enable/disable fix and inspector cleanup. Recommendation: keep dropped; if wanted, a dependency-free version in the core package (F's per-frame lerp) needs no DOTween at all.
4. **Ship a `MomSesImSpcl.Utilities.DOTween` assembly at all?** With 1a, 2 and 3 as recommended, it would be empty. Recommendation: do not create it now; keep the detection recipe above (`defineConstraints: ["DOTWEEN"]`, `overrideReferences: false`) for when a real DOTween helper appears.

### Sources
- https://dotween.demigiant.com/download.php (v1.3.045, changelog: 1.2.760 DOTWEEN define, 1.2.815 module defines, 1.3.045 DOTWEENPRO define and min Unity 2022.3)
- https://dotween.demigiant.com/getstarted.php (Setup via Tools/Demigiant Utility Panel)
- https://assetstore.unity.com/packages/tools/visual-scripting/dotween-pro-32416 (Pro 1.0.435, 2026-10-12)
- https://github.com/Demigiant/dotween (branch `develop`, last commit 2026-07-26), files read:
  - `_DOTween.Assembly/DOTweenEditor/DOTweenDefines.cs` (all define names, legacy `DOTWEEN_TMP`)
  - `_DOTween.Assembly/DOTweenEditor/DOTweenProcessors.cs` (define added on DLL import, removed on delete / package removal)
  - `_DOTween.Assembly/DOTweenEditor/EditorUtils.cs` (`PackageName = "com.demigiant.dotween"`, `AddGlobalDefine` per valid BuildTargetGroup)
  - `_DOTween.Assembly/DOTweenEditor/ASMDEFManager.cs` (asmdef names and generated content)
  - `_DOTween.Assembly/DOTween/DOTween.cs` (`Version = "1.3.045"`, `defaultAutoKill`, `Clear`)
  - `_DOTween.Assembly/DOTween/Tween.cs`, `Core/TweenManager.cs`, `Core/DOTweenComponent.cs` (callback order, quit purge skips `onKill`)
  - `_DOTween.Assembly/DOTween/TweenSettingsExtensions.cs`, `ShortcutExtensions.cs`, `DOVirtual.cs` (null-safe `OnComplete`/`OnKill`, `DOShakePosition` returns null for duration ≤ 0, `DOIntensity`, `DelayedCall`)
  - `UnityTests.Unity6000.3/Assets/Plugins/Demigiant/DOTween/DOTween.dll.meta` (GUID, auto-referenced)
- https://openupm.com/packages/com.demigiant.dotween/ (404: not on OpenUPM)
- https://docs.unity.com/en-us/engine/current/manual/programming-environment/script-compilation/assembly-definition-files/includes (version defines usable as define constraints; resources: Unity, packages, modules)
- https://docs.unity.com/en-us/engine/current/manual/programming-environment/script-compilation/assembly-definition-files/assembly-definitions-referencing (asmdefs auto-reference all precompiled plugins unless Override References)

## FMOD for Unity

**What v4 had.** 12 files, 1,322 lines, every one wrapped in `#if FMOD` (`FMODHelper` in `#if FMOD && UNITY_EDITOR`):

| File | Lines |
|---|---|
| `Extensions/BankExtensions.cs` | 30 |
| `Extensions/EventInstanceExtensions.cs` | 51 |
| `Extensions/EventReferenceExtensions.cs` | 287 |
| `Extensions/ParameterDescriptionExtensions.cs` | 25 |
| `Data/BankReference.cs` | 58 |
| `Data/EventReferenceGuid.cs` | 106 |
| `Data/FMODParameter.cs` | 139 |
| `Data/ParameterLabel.cs` | 88 |
| `Data/SerializedGUID.cs` | 89 |
| `Data/SerializedParameterId.cs` | 73 |
| `Utilities/EventReferenceComparer.cs` | 31 |
| `Utilities/FMODHelper.cs` | 345 |

Other bindings: `MomSesImSpcl.asmdef` references `GUID:0c752da273b17c547ae705acf0f2adf2` (FMODUnity), `MomSesImSpclEditor.asmdef` references that GUID plus `GUID:aab3caaf43456d6449a3e035348ff798` (FMODUnityEditor) (already listed in F-components-editor-misc.md). `Scripting Define Symbols.txt` documents the hand-set `FMOD` symbol. No `#if FMOD` block sits in any shared file (`git grep -i fmod 2346572` finds nothing else).

**Current FMOD version checked.** FMOD for Unity 2.03.15 (2026-09-21, docs footer; GitHub branch `2.03` commit "Update for 2.03.15", 2026-09-29) and 2.04.00 (2026-09-29, docs footer). Source read from the official repo `fmod/UnityIntegration`, branch `2.03`. The repo's `2.04` branch still holds 2.02.35, so the 2.04 source is not public: every 2.04 source claim is **verify**. Supported Unity versions: 2.03.15 lists up to 6.5 and 2.04.00 lists 6.0, 6.3 and 6.5. Neither lists 6.6, so this target is **verify**.

**Distribution changed in 2.04.** Up to 2.03, FMOD ships as an Asset Store `.unitypackage` in `Assets/Plugins/FMOD`. You can turn it into a local UPM package by hand; the docs name it `com.firelight.fmod-for-unity` with version `2.3.15`. From 2.04, FMOD is a UPM package named `com.fmod.fmod-for-unity` ("Install package by name..." or a tarball from fmod.com); the 2.04.00 tarball is actually named `com.fmod.fmod-for-unity.v204`. The 2.04 upgrade steps say to delete `Assets/Plugins/FMOD`. It is not on the Unity registry or OpenUPM (both answer "not found"). In the 2026-12-08 check, the Asset Store still delivered the 2.02 line (2.02.35, a folder install that does not compile on 6000.6).

**Assemblies FMOD ships (2.03 source).** All names and GUIDs come from the `.asmdef.meta` files:

| Asmdef | Path | GUID | Notes |
|---|---|---|---|
| `FMODUnity` | `Assets/Plugins/FMOD/FMODUnity.asmdef` | `0c752da273b17c547ae705acf0f2adf2` | runtime; `defineConstraints: ["UNITY_2021_3_OR_NEWER"]`, `autoReferenced: true` |
| `FMODUnityEditor` | `Assets/Plugins/FMOD/src/Editor/FMODUnityEditor.asmdef` | `aab3caaf43456d6449a3e035348ff798` | Editor only |
| `FMODUnityResonance` / `FMODUnityResonanceEditor` | `addons/ResonanceAudio/...` | `44d09cf463b68274884d8a3c8a94e528` (runtime) | not needed |
| `FMODUnityHaptics` | `addons/Haptics/Scripts` | n/a | not needed |

The GUIDs match v4's references. The GitHub `2.02` and `2.04` branches carry the same two GUIDs, but `2.04` holds 2.02 code, so the 2.04.00 UPM names and GUIDs are **verify**.

**Scripting defines FMOD adds.** None on import, and none in the Setup Wizard. The 2.03 source calls `PlayerSettings.SetScriptingDefineSymbols` in only two places:
- `UNITY_BOLT_EXIST`, added by the "FMOD > Generate Visual Scripting Units" menu (`Editor/BoltIntegration.cs`).
- `FMOD_SERIALIZE_GUID_ONLY`, added when the "Serialize GUIDs Only" setting is turned on (`Editor/SettingsEditor.cs:2856`).

FMOD's own `versionDefines` (`UNITY_TIMELINE_EXIST` and the others) are assembly-scoped. Nothing reliable exists to gate on, except the UPM package name from 2.04 on.

**Detection proposal.** The plugin doesn't define anything we can rely on, so the proposal is a mix (**decide**, see below). Facts checked:
- `versionDefines` take "a package or module" (Unity manual).
- Symbols set by `versionDefines` can be used as define constraints.
- `defineConstraints` accept `||` across one line; lines are ANDed (2022.3 manual, with the example `UNITY_IOS || UNITY_EDITOR_OSX`).

Runtime asmdef `MomSesImSpcl.Utilities.FMOD`:
```json
"references": ["MomSesImSpcl.Utilities", "FMODUnity"],
"defineConstraints": ["FMOD"],
"versionDefines": [
  { "name": "com.fmod.fmod-for-unity",      "expression": "2.3.0", "define": "FMOD" },
  { "name": "com.fmod.fmod-for-unity.v204", "expression": "2.3.0", "define": "FMOD" },
  { "name": "com.firelight.fmod-for-unity", "expression": "2.3.0", "define": "FMOD" }
]
```
- 2.04+ (UPM) and 2.03 converted to a local UPM package by FMOD's own steps: compiles automatically.
- 2.03 or 2.02 in `Assets/Plugins/FMOD`: the user adds `FMOD` to Scripting Define Symbols once, the same step as v4, documented in README.

The expression is `2.3.0` on purpose: the exact version string of the 2.04 UPM package (`2.4.0`?) is **verify**, and `2.3.0` matches either way. References go by name (as the Odin asmdef does), not GUID, so a GUID change in the 2.04 package can't break them. Optional editor asmdef `MomSesImSpcl.Utilities.FMOD.Editor`: same constraint and versionDefines, `includePlatforms: ["Editor"]`, references `MomSesImSpcl.Utilities.FMOD`, `FMODUnity`, `FMODUnityEditor`. It is needed only if decide item 4 keeps editor helpers.

**Namespace warning.** Set `rootNamespace` to `MomSesImSpcl.Utilities`, the way the Odin asmdef uses `MomSesImSpcl.Utilities.Editor`. Never declare a namespace `MomSesImSpcl.Utilities.FMOD`: inside `MomSesImSpcl.Utilities.*` it would shadow the global `FMOD` namespace, and every `FMOD.GUID` / `FMOD.Studio.*` would then need `global::`.

**IL2CPP and stripping.** No reflection and no native callbacks, so nothing needs `[Preserve]` or `[MonoPInvokeCallback]`. Editor-only parts: only `FMODHelper` and any drawer.

**Dependencies on v5 core.** These v4 helpers are gone or renamed in v5, per `MIGRATION.md`. Restored code must use the replacements:

| v4 helper | v5 replacement |
|---|---|
| `ExtractAfter` | new signature |
| `RemoveString` | `string.Replace` |
| `AsInt` | cast |
| `Bold` | `RichTextExtensions` |
| custom `ArrayPool<T>` / `ReturnToArrayPool` | `System.Buffers.ArrayPool<T>.Shared` (decision 3) |

### Extensions/BankExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetBankName(Bank)` | drop | One line: `bank.getPath(out var p); Path.GetFileName(p)`. Also logs and returns "" on error, which hides the `RESULT` (C-unity-objects.md). |

### Extensions/EventInstanceExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetParameterId(EventInstance, string)` | drop | Ignores both `RESULT` codes and returns a zero `PARAMETER_ID` on failure (C-unity-objects.md). `EventInstance.setParameterByName` / `setParameterByNameWithLabel` do the lookup natively (fmod_studio.cs:1452/1459). |
| `ReleaseIfValid` / `StartIfValid` | drop | Wrap one `if`; `release()` on an invalid handle just returns `ERR_INVALID_HANDLE`. Inline where needed. |

### Extensions/ParameterDescriptionExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetName(PARAMETER_DESCRIPTION)` | drop | `.name` already converts implicitly to `string` (C-unity-objects.md). |

### Extensions/EventReferenceExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetEventDescription(EventReference)` | drop | One-line wrapper of `RuntimeManager.GetEventDescription(EventReference)` (documented API). |
| `GetEventDescription(EventReference, out bool)` | drop | BUG: `RuntimeManager.GetEventDescription` throws `EventNotFoundException` for a missing event (RuntimeManager.cs:1410-1428), so `_IsValid` is never `false` for one; callers get an exception instead. Non-throwing check: `RuntimeManager.StudioSystem.getEventByID(guid, out d) == RESULT.OK`. |
| `GetParameterId(EventReference, string)` | drop | Ignores `RESULT` (C-unity-objects.md); throws for a missing event (see above). |
| `PlayOneShot(EventReference, string, float)` / `(…, string[], float[])` | modernize | Still needed: FMOD's `RuntimeManager.PlayOneShot` docs say "Parameters cannot be set". Fixes: (1) BUG: no position. `CreateInstance` docs say the caller must set 3D attributes, so a 3D event plays at a far-away placeholder (1e+17 in the editor source, 1e+18 in docs) and is inaudible. Add `Vector3 position = default` + `set3DAttributes`, as FMOD's own overload does. (2) BUG: no length check between names and values (C-unity-objects.md). `setParametersByIDs` passes `count` to native code (fmod_studio.cs:1436), so shorter `values` means a native read past the array. Validate. (3) BUG: `GetOrAddCachedParameterId` caches a failed lookup (zero ID) forever, so a parameter used before its bank loads is never set again. (4) A missing event throws, while FMOD's `PlayOneShot` catches and logs a warning: match it. (5) Use `setParameterByName` and drop the static ID cache, `EventReferenceGuid` and the pooled array; add a `PARAMETER_ID` overload for hot paths and a label overload (`setParameterByNameWithLabel`). (6) Bypasses FMOD's "Stop Events Outside Max Distance" check (private `CreateInstanceWithinMaxDistance`): document it. |
| `PlayOneShot(EventReference, Type, STOP_MODE, …)` (3 overloads) + `Stop` + private `GetOrAddEventInstances` / `StopAndRelease` | replace | `StudioEventEmitter` keeps one instance per component (`Play`, `Stop` with `AllowFadeout`, `SetParameter`), or the caller holds its own `EventInstance`. BUG (earlier finding "FMOD PlayOneShot loses the instance", C-unity-objects.md): `StopAndRelease` sets the entry to `default` after the new instance was stored, so the new instance can't be stopped and is never released (leak). New: if `stop()` fails, the previous instance is neither released nor tracked. Keyed by `Type`, so two objects of the same class stop each other's sounds. Not a one-shot (the instance is kept). No 3D attributes. Static dictionaries are never reset (domain reload off) and never cleared on bank unload. See decide item 2. |
| fields `eventInstances`, `parameterIds` | drop | Go with the overloads above. |

### Data/BankReference.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `BankReference` | modernize | Earlier verdict was drop (D-data.md) for being FMOD-only; in the FMOD assembly it still fits. It is a serializable `[BankRef] string` plus a per-bank `preloadSamples`, feeding `RuntimeManager.LoadBank(string, bool loadSamples)`. FMOD's `StudioBankLoader` has only one `PreloadSamples` for all its banks, so per-bank preload is new. Remove the Odin `#if` (decision 10; plain layout). Drop `implicit operator string` (use `.Bank`). See decide item 5. |

### Data/EventReferenceGuid.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `EventReferenceGuid` | drop | `FMOD.GUID` is already `[Serializable]`, `IEquatable<GUID>`, with `==`, `!=` and `GetHashCode` (RuntimeUtils.cs:10-63): key by `eventReference.Guid`. Stray `GetHashCode(EventReferenceGuid)` instance method (D-data.md). |

### Data/FMODParameter.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `FMODParameter` (event GUID + `PARAMETER_ID` + editor-only name) | decide | Sets parameters by ID with no name lookup. FMOD's `ParamRef` (`Name`, `Value`, `ID`) has no event GUID, and FMOD's docs say it can't be picked in the inspector. v4 had no drawer (Odin `ReadOnly`), so only code (`FMODHelper.GetParameters`) could fill it. BUG (D-data.md): `NullParameter` leaks the `Marshal.StringToHGlobalAnsi` buffer. New BUG: `CreateNullParameter` never assigns `parameterName`, so `NullParameter.ParameterName` is `null`, not `"NULL"`. Editor-only serialized field changes the layout between editor and player (D-data.md, verify). See decide item 3. |

### Data/ParameterLabel.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ParameterLabel` | drop | `setParameterByIDWithLabel` / `setParameterByNameWithLabel` set labeled parameters by label text (fmod_studio.cs:1429/1459). In the editor, `EditorParamRef.Labels` lists them. Editor-only `label` field changes the layout (D-data.md). Goes with decide item 3. |

### Data/SerializedGUID.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedGUID` | drop | `FMOD.GUID` is `[Serializable]` with public `Data1..Data4` (RuntimeUtils.cs:10, fmod.cs:162); `EventReference` serializes it directly. Not generic: it only wraps `FMOD.GUID`. So neither core nor the FMOD assembly needs it. A generic serializable id stays the separate decide from D-data.md (`UnityEngine.Hash128`, verify). |

### Data/SerializedParameterId.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedParameterId` | drop | `PARAMETER_ID` is `[Serializable]` (fmod_studio.cs:156-162); `ParamRef.ID` serializes it on `StudioEventEmitter`. FMOD-only, not generic. `ToString` depends on the old `Bold`. |

### Utilities/EventReferenceComparer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `EventReferenceComparer` | drop | Key collections by `EventReference.Guid` (`FMOD.GUID` is `IEquatable`). Note for the docs: `EventReference` itself overrides neither `Equals` nor `GetHashCode` (EventReference.cs), so keying by the struct falls back to `ValueType.Equals`: reflection plus boxing, because it holds a `string` in the editor. Its hash is the XOR of four ints. Fine. |

### Utilities/FMODHelper.cs (editor only)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `FMODSystem` + `Init` (own editor Studio system) | drop | An own system is the documented way for editor code (Troubleshooting 13.15), but nothing needs one once the members below use FMOD's editor cache. FMOD also has `EditorUtils.System` (public, undocumented). BUGs: if `initialize` fails, the created system leaks (no `release`). Hard-codes `"Master.strings"`, but master banks are configurable (`Settings.MasterBanks`), so the getter throws on renamed masters. |
| `GetBank(EventReference)` | replace | `EventManager.EventFromGUID(guid).Banks` (`EditorEventRef.Banks`). BUG: unloads banks that were already loaded before the call (`IsBankLoaded` true) when they don't contain the event. O(banks × events). |
| `LoadBank` / `IsBankLoaded` / `GetBankFilePathInUnity` | drop | Plumbing for the above. BUG: `Application.dataPath.RemoveString("Assets")` removes every "Assets" in the path (project at `D:/Assets/Game/Assets` gives a wrong path). Ignores Source Type (Studio project / single / multiple platform build, verify). `IsBankLoaded` ignores `RESULT`, and its `"bank:/" + name` match misses banks in subfolders. |
| `GetEventDescription(EventReference, out EventDescription)` | drop | Returns and outs the same value; needs banks loaded. Editor metadata is in `EditorEventRef`. |
| `GetParameters` (2 overloads) | replace | `EditorEventRef.Parameters` / `LocalParameters` (`EditorParamRef`: `Name`, `ID`, `Min`, `Max`, `Default`, `Type`, `Labels`). BUG: returns a `ListPool` list (the caller must release it, undocumented) through both `out` and return value; a `null` `_Exclude` throws `NullReferenceException`. |
| `GetParameterLabels` | replace | `EditorParamRef.Labels`. BUG: sizes the array by `maximum + 1` for any parameter, so a continuous parameter with max 100 yields 101 entries and 101 logged errors. A fractional max is truncated. Should check `PARAMETER_FLAGS.LABELED`. |
| `GetEventPathForGuid(string)` | replace | Editor: `EventManager.EventFromGUID(FMOD.GUID.Parse(s))?.Path`. Runtime: `RuntimeManager.StudioSystem.lookupPath(guid, out path)` (fmod_studio.cs:608; needs the strings bank). |

`EventManager`, `EditorEventRef` and `EditorParamRef` are public in `FMODUnityEditor` but absent from the documented Scripting API. They can change between FMOD versions (verify per version).

### API changes since 2.02 that affect restored code
- "Serialize GUIDs Only" (Unity revision history; 2.03 source) sets `FMOD_SERIALIZE_GUID_ONLY`, which makes `EventReference.Path` `[NonSerialized]`. Editor code must not rely on `Path`; use `EventManager.EventFromGUID(guid).Path`.
- `RuntimeManager.PathToEventReference(string)` and `EventReference.Find(string)` (editor only; used from `Reset`) build references from paths. `AttachInstanceToGameObject` gained a `GameObject` overload, and `PlayOneShotAttached` exists.
- `StudioEventEmitter` members `PlayEvent`/`StopEvent` were renamed `EventPlayTrigger`/`EventStopTrigger`. One-shots no longer trigger outside max distance when "Stop Events Outside Max Distance" is on.
- 2.04: minimum Unity 6.0; UPM-only install; settings file moves to `Assets/Resources/FMOD`.

### Decide items
1. **Detection.** (a) Recommended: `versionDefines` on `com.fmod.fmod-for-unity` and `com.firelight.fmod-for-unity` (≥2.3.0) setting `FMOD`, `defineConstraints: ["FMOD"]`; folder (Asset Store 2.03/2.02) users add `FMOD` to the Scripting Define Symbols once (README). (b) An editor script in the core package detects the `FMODUnity` assembly (`CompilationPipeline.GetAssemblies()`) and adds/removes the define in Player Settings, as FMOD itself does for `UNITY_BOLT_EXIST`. No manual step, but it writes ProjectSettings for every build target and must clean up when FMOD is removed. (c) Symbol name: `FMOD` (v4-compatible, recommended) or `MOMSESIMSPCL_FMOD` (no clash risk).
2. **Type-keyed `PlayOneShot`/`Stop`.** Drop and point to `StudioEventEmitter` or an owned `EventInstance` (recommended), or rewrite as a small owning handle (one instance, stop-and-release on replay, `Dispose`).
3. **`FMODParameter` + `ParameterLabel`.** Drop (recommended unless Mark's game uses them), or rewrite as one serializable `EventParameter` (event `FMOD.GUID` + `PARAMETER_ID`, no editor-only fields) with a PropertyDrawer that lists parameters and labels from `EventManager.EventFromGUID(...)`.
4. **`FMODHelper`.** Drop it (recommended; FMOD's editor cache covers it), or keep thin `GetParameters`/`GetParameterLabels`/`GetEventPath` wrappers over `EventManager` in `MomSesImSpcl.Utilities.FMOD.Editor`, to insulate callers from that undocumented API.
5. **`BankReference`.** Keep in the FMOD assembly (per-bank preload; recommended) or drop in favour of `[BankRef] string` + `StudioBankLoader`.
6. **Supported FMOD range.** Test against 2.03.15 and 2.04.00; both are unconfirmed on Unity 6000.6. The restored code needs only APIs present since 2.02 (verify the `WithLabel` methods there), so the manual define also works for 2.02.

### Sources
- https://www.fmod.com/docs/2.03/unity/api.html
- https://www.fmod.com/docs/2.03/unity/api-runtimemanager.html
- https://www.fmod.com/docs/2.03/unity/api-common.html
- https://www.fmod.com/docs/2.03/unity/api-studioeventemitter.html
- https://www.fmod.com/docs/2.03/unity/user-guide.html (install, manual UPM `com.firelight.fmod-for-unity`, `UNITY_BOLT_EXIST`)
- https://www.fmod.com/docs/2.03/unity/troubleshooting.html (13.15 RuntimeManager outside runtime)
- https://www.fmod.com/docs/2.03/unity/welcome.html, https://www.fmod.com/docs/2.03/unity/welcome-whats-new-203.html
- https://www.fmod.com/docs/2.04/unity/welcome.html, https://www.fmod.com/docs/2.04/unity/welcome-whats-new-204.html
- https://www.fmod.com/docs/2.04/unity/user-guide.html (UPM `com.fmod.fmod-for-unity`, upgrade from 2.03)
- https://fmod.com/docs/2.04/api/welcome-revision-history.html
- https://github.com/fmod/UnityIntegration (branch `2.03`: `FMODUnity.asmdef(.meta)`, `src/Editor/FMODUnityEditor.asmdef(.meta)`, `src/EventReference.cs`, `src/ParamRef.cs`, `src/RuntimeUtils.cs`, `src/RuntimeManager.cs`, `src/fmod_studio.cs`, `src/fmod.cs`, `src/StudioEventEmitter.cs`, `src/StudioBankLoader.cs`, `src/Settings.cs`, `src/Editor/{EventManager,EditorUtils,EditorEventRef,EditorParamRef,EditorBankRef,SettingsEditor,BoltIntegration}.cs`)
- https://packages.unity.com/com.fmod.fmod-for-unity and https://package.openupm.com/com.fmod.fmod-for-unity (both: not found)
- https://docs.unity.com/en-us/engine/current/manual/programming-environment/script-compilation/assembly-definition-files/includes (versionDefines resources, symbols usable as define constraints)
- https://docs.unity3d.com/2022.3/Documentation/Manual/class-AssemblyDefinitionImporter.html (`||` in define constraints; the 6000.6 page truncates that sentence)

## Rewired

v4 had a two-method `InputActionEventData` extension, a `RewiredStandaloneInputModule` subclass that skips non-interactable Selectables during navigation, and an empty custom editor that reuses Rewired's inspector for the subclass. Current Rewired is **1.1.65.5** (Release notes, guavaman.com). Detection: Rewired is an Asset Store folder plugin. It ships **no asmdefs** (they were added in 1.1.8.0 and removed in 1.1.8.3 "due to issues with asset integration dependencies"; the docs say "Rewired does not support asmdef files out of the box"). It adds **no scripting define** (1.1.57.0 removed its only define script, the TMP one). Its runtime API is a precompiled, auto-referenced DLL (`Rewired_Core.dll`, `isExplicitlyReferenced: 0` in a local install, `Assets/Plugins/Rewired/Internal/Libraries/Runtime/`), so any asmdef sees `Rewired.InputActionEventData` without a reference. But `RewiredStandaloneInputModule` and `RewiredStandaloneInputModuleInspector` are **loose source** (`Rewired/Integration/UnityUI/...cs`), so by default they compile into `Assembly-CSharp-firstpass` / `Assembly-CSharp-Editor-firstpass`, which an asmdef cannot reference (Unity manual, Referencing assemblies). The v4 `GUID:2a0d1602c4d48c643bc5f848459f18a7` is `Rewired.asmdef`, a **user-made** asmdef from Mark's own projects; other users don't have it. Proposal if kept: `MomSesImSpcl.Utilities.Rewired` (runtime, extension only) with `defineConstraints: ["REWIRED"]`, a define the user sets once (README), no references needed. The module and its editor cannot ship as an asmdef integration in a generic way; see Decide items. IL2CPP: nothing special.

### Extensions/InputActionEventDataExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `HorizontalDirection` / `VerticalDirection` | drop | Reuse C-unity-objects.md: BUG, axis 0 maps to `Left`/`Down` instead of `MoveDirection.None`. Also no dead zone. Each is one line over `GetAxis()`; Rewired 1.1.65 still has no built-in equivalent (release notes list no direction helper). If wanted, the reusable part is an engine-only `float`/`Vector2` → `MoveDirection` helper with a dead zone (Unity's own `BaseInputModule.DetermineMoveDirection` is `protected static`), which needs no Rewired assembly. |

### Utilities/CustomRewiredStandaloneInputModule.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `CustomRewiredStandaloneInputModule` (type) | decide | Cannot live in an asmdef unless the user has their own asmdef over Rewired's source (see paragraph). Only matters for **Explicit** navigation: uGUI 2.6.0 `Selectable.FindSelectable` (automatic navigation) already skips `!IsInteractable()` and `Navigation.Mode.None` (checked in the 6000.6.11f1 built-in package source); `FindSelectableOnLeft` etc. return `selectOnLeft` as is in Explicit mode. The skip logic is input-system agnostic (the Input System's `InputSystemUIInputModule` has the same gap), so a Rewired-bound subclass is the wrong place for it. |
| `SendMoveEventToSelectedObject` | drop (or fix if kept) | Copies ~70 lines of Rewired's own method (1.1.58.4 source matches) and must be re-synced on every Rewired update. BUG (E-utilities.md): NRE when `eventSystem.currentSelectedGameObject` is null or has no `Selectable`; Rewired's base passes the null object to `ExecuteEvents.Execute`, which tolerates it. New BUG: when no interactable target is found, `_previous` is the last **non-interactable** Selectable visited, and the `else` branch sends the move event to it instead of the selected object, so navigation continues from an unselected, disabled element. New: v5's replacement helper `FindNextInteractable` returns `null` for `MoveDirection.None` (v4 `GetNextActive` returned the start); harmless here because the `None` case is checked after, but the call is wasted work every move. Uses `GetNextActive`, renamed `FindNextInteractable` in v5 (MIGRATION.md l. 397). |

### Editor/CustomEditors/CustomRewiredStandaloneInputModuleEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `CustomRewiredStandaloneInputModuleEditor` | decide (follows the module) | Needed while the module exists: Rewired's `[CustomEditor(typeof(RewiredStandaloneInputModule))]` has no `editorForChildClasses`, so subclasses get the default inspector (checked in local 1.1.58.4 source). Base `RewiredStandaloneInputModuleInspector` is loose source in `Integration/UnityUI/Editor`, same asmdef problem as the module. `[Browsable(false)]`/`[EditorBrowsable]` add nothing; drop them. |

### Decide items
1. **Keep Rewired at all?** (a) Drop all three files (**recommended**): the extension is a buggy one-liner, the module duplicates Rewired source and cannot be an asmdef integration. (b) Keep the extension in `MomSesImSpcl.Utilities.Rewired` (`defineConstraints: ["REWIRED"]`) and ship module + editor as a UPM sample (`Samples~/Rewired`, no asmdef), so the copied scripts compile into `Assembly-CSharp(-Editor)` and see the firstpass Rewired source and `MomSesImSpcl.Utilities`. (c) Require users to create a `Rewired.asmdef` like Mark's and reference it by name: fragile, non-standard.
2. **Skip non-interactable on Explicit navigation, independent of the input system?** (a) Not now (**recommended**; `FindNextInteractable` already exists in v5 for anyone who wants it). (b) A small `IMoveHandler` component or doc recipe in the core ugui-gated code.
3. **Define name if anything Rewired stays:** `REWIRED` (v4 name, already set in Mark's projects, **recommended**) or `MOMSESIMSPCL_REWIRED`. Either way it is manual: if Rewired is removed but the define stays, the assembly fails to compile.

### Sources
- https://guavaman.com/projects/rewired/docs/ReleaseNotes.txt (latest 1.1.65.5; 1.1.8.0/1.1.8.3 asmdef add/remove; 1.1.57.0 define script removed)
- https://guavaman.com/projects/rewired/docs/HowTos.html#asmdef-files
- https://guavaman.com/projects/rewired/docs/RewiredStandaloneInputModule.html
- https://docs.unity3d.com/6000.3/Documentation/Manual/assembly-definitions-referencing.html (no references from asmdefs to predefined assemblies; asmdefs auto-reference precompiled DLLs)
- Unity 6000.6.11f1 built-in package `com.unity.ugui` 2.6.0, `Selectable.cs` (FindSelectable, FindSelectableOnLeft)
- Rewired 1.1.58.4 Asset Store install (user-made `Rewired.asmdef`, `Rewired_Core.dll.meta`, module and inspector source)

---

## Anti-Cheat Toolkit (ACTk)

v4 had `ObscuredInt.AsEnum<T>()` and ObscuredByte..ObscuredULong cases in `AsEnumDrawer`, both behind `ACTK_IS_HERE`. Current ACTk is **6.9.3** (2026-10-12, docs.codestage.net changelog); ACTk 6.x obscured types gained a serialized `hash` (plus editor-only `version`) next to `hiddenValue`/`currentCryptoKey`, and keep `implicit operator int(ObscuredInt)`, `implicit operator ObscuredInt(int)`, `GetDecrypted()` (API page). Detection: ACTk is an Asset Store folder plugin (`CodeStage/AntiCheatToolkit`). It ships asmdefs **`ACTk.Runtime`** (GUID `db2875c6bc6e11c4fb8730f4afcd8265`, matches v4) and **`ACTk.Editor`** (GUID `8ef82b58ed1acc8419a02b8a05286620`), read from a local 6.0.0 install; names for 6.9.3: verify. Its own `versionDefines` only cover audio and Newtonsoft. **`ACTK_IS_HERE`** is the vendor's documented "optional marker for third-party integrations": a checkbox in ACTk Settings (Conditional Compilation Symbols); when ticked, ACTk writes it to **every** build target group (local `SettingsUtils.cs`). Not set automatically on import. Proposal if anything stays: `defineConstraints: ["ACTK_IS_HERE"]`, references `ACTk.Runtime`; README tells users to tick the box. Risk: removing ACTk without unticking leaves the define and breaks compilation (vendor's own behaviour for all its integrations). Editor-only drawer: no IL2CPP impact.

### Extensions/ObscuredIntExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `AsEnum<T>(this ObscuredInt)` | drop (see Decide 1) | Reuse C-unity-objects.md: BUG, `Unsafe.As<int, T>` reads past the int for `long`-backed enums. v5 `IntExtensions.AsEnum<T>(this int) where T : unmanaged, Enum` already fixes sizes 1/2/4/8, and `ObscuredInt` converts to `int` implicitly, so the whole member is `((int)value).AsEnum<T>()`. A separate runtime assembly for one line is not worth it; document the one-liner in MIGRATION.md. If kept: delegate to `IntExtensions.AsEnum`, constraint `unmanaged, Enum`. |

### Editor/PropertyDrawers/AsEnumDrawer.cs (ACTk blocks only)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetBoxedValue` ObscuredXxx cases | replace | v5 drawer (`Packages/com.momsesimspcl.utilities/Editor/PropertyDrawers/AsEnumDrawer.cs`) uses `longValue`/`ulongValue` and rejects non-`Integer` fields; an ObscuredXxx field is `SerializedPropertyType.Generic`, so it now draws the warning. The v4 path worked only through `dynamic` overload resolution of `Enum.ToObject` via the implicit `ObscuredInt → int` operator. See Decide 2 for how to bring it back without `#if`. |
| `ConvertToBoxedValue` ObscuredXxx cases | replace | Writing `boxedValue = (ObscuredInt)x` builds a fresh struct through ACTk's private ctor (new key, `hash`, editor `version`), which matches what ACTk's own `ObscuredIntDrawer` writes (`Encrypt` + `HashUtils.CalculateHash`). Keep that approach; the attribute drawer wins over ACTk's type drawer (Unity picks attribute drawers first; verify on 6000.6). `boxedValue` round-trip of ACTk's internal fields on 6000.6: verify. |

### Decide items
1. **ObscuredInt.AsEnum:** (a) drop, document `((int)value).AsEnum<T>()` (**recommended**). (b) Keep in `MomSesImSpcl.Utilities.ACTk` runtime assembly (`ACTK_IS_HERE`, refs `MomSesImSpcl.Utilities`, `ACTk.Runtime`), delegating to `IntExtensions.AsEnum`.
2. **`[AsEnum]` on ObscuredXxx fields:** (a) **Generic, no ACTk code (recommended):** the shared drawer also accepts a `Generic` struct field whose type has implicit/explicit operators to and from an integer type; read via `boxedValue` + cached `op_Implicit`/`op_Explicit`, write via `boxedValue`. Works for every ObscuredXxx integer type, needs no ACTk assembly and no define; `[AsEnum]` on such a field is explicit user intent. Cost: ~20 lines of editor reflection (cache per type). (b) **Extension point:** make the drawer's value access pluggable (e.g. a static `RegisterAccessor(Type, Func<SerializedProperty, long>, Action<SerializedProperty, long>)`), and a `MomSesImSpcl.Utilities.ACTk.Editor` assembly (`ACTK_IS_HERE`, refs `MomSesImSpcl.Utilities`, `MomSesImSpcl.Utilities.Editor`, `ACTk.Runtime`, Editor platform) registers the 8 ObscuredXxx types from `[InitializeOnLoad]`. Note: a second drawer for `AsEnumAttribute` in another assembly is not an option; Unity keeps one drawer per attribute type (which one wins: verify). (c) Drop ObscuredXxx support (current v5 state; the field shows the warning).

### Sources
- https://docs.codestage.net/actk/changelog/index.html (6.9.3, 2026-10-12; 6.x changes)
- https://docs.codestage.net/actk/manual/integrations.html ("Some add-ons expect the ACTK_IS_HERE compilation symbol")
- https://docs.codestage.net/actk/manual/getting-started.html (symbol list: `ACTK_IS_HERE` "optional marker for third-party integrations")
- https://docs.codestage.net/actk/manual/obscured-types.html
- https://docs.codestage.net/actk/api/CodeStage.AntiCheat.ObscuredTypes.ObscuredInt.html (implicit operators, `GetDecrypted`, `Encrypt`/`Decrypt`)
- ACTk 6.0.0 Asset Store install (`ACTk.Runtime.asmdef(.meta)`, `ACTk.Editor.asmdef.meta`, `ObscuredInt.cs` fields, `ObscuredIntDrawer.cs`, `Settings/SettingsUtils.cs`)

---

## Steamworks.NET (Steam Deck detection)

v4 returned `Platform.SteamDeck` from `GetCurrentPlatform` when `STEAMWORKS_NET` was set, on Linux players only, via `SteamUtils.IsSteamRunningOnSteamDeck()` (with a "TODO: check if this is the correct method"). v5 `PlatformDetector` (`Runtime/Utilities/PlatformDetector.cs`) has no SteamDeck value (MIGRATION.md l. 41). Current Steamworks.NET is **2025.165.0** (Steamworks SDK 1.65, released 2026-10-29). **`IsSteamRunningOnSteamDeck` is gone in 2025.165.0** (present in 2025.164.1; Valve: "Deprecated as of Steamworks SDK 1.65"), so the v4 line no longer compiles. The replacement is `SteamUtils.IsRunningOnSteamHardware()` → `ESteamHardwareType` (`None`, `SteamDeck`, `SteamMachine`, `SteamFrame`); Valve says it is meant for analytics/diagnostics and points to `GetSteamHardwareDefaultConfig()`, `IsRunningUnderProton()`, `GetCurrentBatteryPower()` etc. for feature decisions. All `SteamUtils` calls throw `InvalidOperationException("Steamworks is not initialized.")` if `SteamAPI.Init` failed (`InteropHelp.TestIfAvailableClient`). Detection: installable three ways (installation page): A `.unitypackage`, B UPM git URL (package `com.rlabrecque.steamworks.net`), C copy the folder into `Assets`. The asmdef name is the same in all: **`com.rlabrecque.steamworks.net`** (GUID `68bd7fdb68ef2684e982e8a9825b18a5`; `includePlatforms`: Android, Editor, LinuxStandalone64, macOSStandalone, WindowsStandalone32/64). `STEAMWORKS_NET` **is** added by the package itself (`Editor/RedistInstall.cs`, `[InitializeOnLoad]`), but only for the **selected** build target group, only when it is Standalone, and only while the setting "CanManageDefineSymbols" (default true) is on. `versionDefines` works only for route B. Proposal if kept: `MomSesImSpcl.Utilities.Steamworks`, `versionDefines: [{ name: "com.rlabrecque.steamworks.net", expression: "2025.165.0", define: "MOMSESIMSPCL_STEAMWORKS" }]`, `defineConstraints: ["MOMSESIMSPCL_STEAMWORKS"]`, reference `com.rlabrecque.steamworks.net`, `includePlatforms` equal to Steamworks.NET's (a reference to an assembly not built for the target platform: verify behaviour). Routes A/C would need `STEAMWORKS_NET` as an alternative; `||` in `defineConstraints` is not in the 6000.3 manual (only `!` is): verify, and that path has no version floor.

### Utilities/PlatformDetector.cs (Steamworks parts)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Platform.SteamDeck` + `GetCurrentDeviceFamily` mapping | drop | Already dropped in v5; do not re-add to the shared enum (it would mean "unknown" without the plugin). Steam hardware is a property orthogonal to the OS platform. |
| SteamDeck branch (`IsSteamRunningOnSteamDeck`) | drop (see Decide 1) | Reuse E-utilities.md (Steamworks dependency). New: does not compile on Steamworks.NET 2025.165.0 (method removed). New BUG: only checked under `UNITY_STANDALONE_LINUX`, but most Deck players run **Windows builds under Proton**, which reported `Windows`. New BUG: throws `InvalidOperationException` out of `GetCurrentPlatform` if Steam is not initialized (Steam not running, DRM-free copy, editor without Steam). Also a P/Invoke on every call. If kept: `SteamUtils.IsRunningOnSteamHardware() == ESteamHardwareType.k_ESteamHardwareTypeSteamDeck`, guarded (`SteamAPI.IsSteamRunning()` + catch), cached once. The env var idea from E-utilities.md (`SteamDeck=1`): verify (not found in the pages read). |

### Decide items
1. **Steam hardware detection:** (a) Drop; document the one-liner `SteamUtils.IsRunningOnSteamHardware()` in MIGRATION.md (**recommended**: the user's `SteamManager` already owns Steam init, and a wrapper adds one enum compare). (b) `MomSesImSpcl.Utilities.Steamworks` with one static `SteamHardware.Current` (cached `ESteamHardwareType`, `None` on any failure), no change to shared `PlatformDetector`.
2. **If (b): install routes.** (a) UPM git URL only, via `versionDefines` (**recommended**, gives the 2025.165.0 floor). (b) Also `.unitypackage`/folder installs via `STEAMWORKS_NET` (needs verified `||` support, no version floor, define only on the selected Standalone target).

### Sources
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/package.json (2025.165.0)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Runtime/com.rlabrecque.steamworks.net.asmdef (+ `.asmdef.meta` for the GUID)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Editor/com.rlabrecque.steamworks.net.editor.asmdef
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Editor/RedistInstall.cs (`AddDefineSymbols`, Standalone only)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Editor/Settings/EditorSteamworksNETSettings.cs (`CanManageDefineSymbols`)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Runtime/autogen/isteamutils.cs (+ same file at tags `2025.164.1`, `2025.163.0`, `2025.162.1`)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Runtime/autogen/SteamEnums.cs (`ESteamHardwareType`)
- https://raw.githubusercontent.com/rlabrecque/Steamworks.NET/master/com.rlabrecque.steamworks.net/Runtime/InteropHelp.cs (`TestIfAvailableClient`)
- https://api.github.com/repos/rlabrecque/Steamworks.NET/releases/tags/2025.165.0
- https://steamworks.github.io/installation/ (install options A/B/C)
- https://partner.steamgames.com/doc/api/ISteamUtils (`IsSteamRunningOnSteamDeck` deprecated in SDK 1.65; `IsRunningOnSteamHardware`)
- https://docs.unity3d.com/6000.3/Documentation/Manual/class-AssemblyDefinitionImporter.html and https://docs.unity3d.com/6000.3/Documentation/Manual/assembly-definition-includes.html (define constraints: all must be defined, `!` negates; versionDefines resource = package/module)

---

## VR_BUILD

v4 `GetInputSource` returned `InputSource.VR` when the hand-set `VR_BUILD` define was on ("Must only be enabled when the VR/XR packages are installed", `Scripting Define Symbols.txt`); everything after it was unreachable (CS0162). No plugin defines it. v5 already dropped `GetInputSource`/`InputSource` (MIGRATION.md l. 113; E-utilities.md: device family does not tell the input in use). Nothing is left to key it to, so no assembly. If VR detection is wanted later, it is a Unity module, not third-party: `UnityEngine.XR.XRSettings.isDeviceActive` lives in `UnityEngine.XRModule` (module `com.unity.modules.xr`, `1.0.0`), so a `versionDefines` entry in the core asmdef (like `com.unity.modules.animation`) is enough. `com.unity.xr.management` (dist-tag `latest` 4.6.1 on the registry; 4.7.0 also published, not tagged latest) depends on `com.unity.modules.xr` and is only needed for loader control, not for "is a headset active".

### Utilities/PlatformDetector.cs (VR parts)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `#if VR_BUILD` branch in `GetInputSource` | drop | Host method already dropped in v5. Reuse E-utilities.md: unreachable code. Compile-time define says "built with XR", not "headset active". |
| `InputSource.VR` | drop | Enum already dropped in v5. |

### Decide items
1. **Runtime "XR device active" helper?** (a) No (**recommended**; nothing in v5 asks for it). (b) `PlatformDetector.IsXRDeviceActive => XRSettings.isDeviceActive` in core, gated by `versionDefines` on `com.unity.modules.xr`.

### Sources
- https://packages.unity.com/com.unity.xr.management (dist-tag latest 4.6.1; dependencies `com.unity.modules.xr` 1.0.0)
- Unity 6000.6.11f1 editor, `UnityEngine.XRModule.xml` (`XRSettings.isDeviceActive`)

---

## UniTask

v4 had `UniTaskExtensions.cs` (26 lines, one member) and a `#if UNITASK` return-type switch in `ObjectPoolExtensions.PreloadAsync` (13 lines in file of 27). `CameraShake.cs` also had two `#if UNITASK` blocks; CameraShake is dropped (decision 6), so they go with it. Current UniTask: `com.cysharp.unitask` 2.5.11 (`package.json` on master). The v5 `PreloadAsync` already returns `Awaitable`, and UniTask ships `AsUniTask(this Awaitable)` / `AsUniTask<T>(this Awaitable<T>)` under `UNITY_2023_1_OR_NEWER`, so a UniTask overload adds nothing. Recommendation: no `MomSesImSpcl.Utilities.UniTask` assembly. If one is ever needed: asmdef `MomSesImSpcl.Utilities.UniTask`, references `["MomSesImSpcl.Utilities", "UniTask"]` (asmdef name `UniTask`, GUID `f51ebe6a0ceec4240a699833d6309b23` per F-components-editor-misc.md), `versionDefines: [{ "name": "com.cysharp.unitask", "expression": "2.5.0", "define": "MOMSESIMSPCL_UNITASK" }]`, `defineConstraints: ["MOMSESIMSPCL_UNITASK"]`. This only works for the UPM install (git URL or OpenUPM); the `.unitypackage` from GitHub Releases lands in `Assets/Plugins/UniTask` and defines nothing (verify), so those users would get no integration.

### UniTaskExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `GetResult<T>(UniTask<T>)` | drop | Same as C-unity-objects.md. Verified now: on a pending task, UniTask's `GetResult` throws `InvalidOperationException` "Not yet completed, UniTask only allow to use await." (`UniTaskCompletionSource.cs`), so the helper only hides a misuse. Where a sync read is valid (`Status.IsCompleted()`), `GetAwaiter().GetResult()` is already one call. |

### ObjectPoolExtensions.cs (`#if UNITASK` block)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `PreloadAsync<T>` UniTask return type | drop | Already resolved in v5: returns `Awaitable` (`Runtime/Extensions/ObjectPoolExtensions.cs`), as B-collections-strings.md asked. UniTask users `await` it directly or call `.AsUniTask()` (UniTask `UnityAwaitableExtensions.cs`). The B-triage bugs (negative `CountActive`, `maxSize` destroy) are documented in the v5 XML doc and MIGRATION.md. |

### Decide items
- **UniTask assembly**: (a) none (recommended: no helper left that UniTask lacks), (b) keep an empty-ready `MomSesImSpcl.Utilities.UniTask` asmdef for future helpers. Recommend (a); add it only when a concrete helper exists.

### Sources
- https://raw.githubusercontent.com/Cysharp/UniTask/master/src/UniTask/Assets/Plugins/UniTask/package.json
- https://raw.githubusercontent.com/Cysharp/UniTask/master/src/UniTask/Assets/Plugins/UniTask/Runtime/UnityAwaitableExtensions.cs
- https://raw.githubusercontent.com/Cysharp/UniTask/master/src/UniTask/Assets/Plugins/UniTask/Runtime/UniTaskCompletionSource.cs
- https://docs.unity.com/en-us/engine/6000.0/manual/programming-environment/script-compilation/assembly-definition-files/includes

## ZLinq

v4 had `ValueEnumerableExtensions.cs` (48 lines, two overloads of `ToArrayPoolSlice`) and two `#if ZLINQ` blocks in `TypeExtensions.cs` (the `using ZLinq;` and the broken `.AsValueEnumerable()` branch in `ImplementsInterface`). Current ZLinq: core `ZLinq` 1.6.1 on NuGet (netstandard2.1 included), Unity extensions `com.cysharp.zlinq` 1.6.1 (displayName `ZLinq.Unity`). Unity install per README: core through NuGetForUnity, plus the UPM git URL `https://github.com/Cysharp/ZLinq.git?path=src/ZLinq.Unity/Assets/ZLinq.Unity`. The core is a plain DLL (`ZLinq.dll`, in `Assets/Packages` by default, or `Packages/nuget-packages` in NuGetForUnity's "In Packages folder" mode) with no package name, so `versionDefines` cannot see it. `ZLinq.Unity.asmdef` itself uses `overrideReferences: true`, `precompiledReferences: ["ZLinq.dll"]`. Current `ToArrayPool()` returns `PooledArray<TSource>` (struct, `IDisposable`, `Size`, `Span`, `Memory`, `Deconstruct(out T[], out int)`, no implicit tuple conversion), which is what `ToArrayPoolSlice` used to build by hand. Recommendation: no ZLinq assembly. Detection if one is ever wanted: `versionDefines: [{ "name": "com.cysharp.zlinq", "expression": "1.6.1", "define": "MOMSESIMSPCL_ZLINQ" }]`, `defineConstraints: ["MOMSESIMSPCL_ZLINQ"]`, `overrideReferences: true`, `precompiledReferences: ["ZLinq.dll"]`, references `["MomSesImSpcl.Utilities"]` (plus `"ZLinq.Unity"` only for its Unity extensions). This keys on the ZLinq.Unity package; ZLinq.Unity only compiles when `ZLinq.dll` is present, so the define implies the DLL. Core-only users (no ZLinq.Unity) get nothing: **decide** (below).

### ValueEnumerableExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ToArrayPoolSlice<E,A>(ValueEnumerable, out Span<A>, bool)` | replace | `using var pooled = source.ToArrayPool(); var span = pooled.Span;` (ZLinq `PooledArray<T>`). BUG with ZLinq 1.x: `ToArrayPool()` returns `PooledArray<T>`, not `(T[] Array, int Size)`, so `new ArrayPoolSlice<A>(_arrayTuple, ...)` no longer compiles (no implicit conversion in `ToArrayPool.cs`). Inherits the ArrayPoolSlice double-return bug (D-data.md). |
| `ToArrayPoolSlice<E,A>(ValueEnumerable, bool)` | replace | Same: `ToArrayPool()`. The only extra was `clearOnDispose`; `PooledArray.Dispose` clears only for reference types (verify). If clearing structs matters: `pooled.Span.Clear()` before dispose. |

### TypeExtensions.cs (`#if ZLINQ` blocks)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ImplementsInterface(Type, Type)` ZLinq branch | drop | Already resolved in v5: the overloads are merged and plain C# (`Runtime/Extensions/TypeExtensions.cs`, MIGRATION.md). The v4 compile BUG (with `ZLINQ`, `.Any(...)` sat in the `#else`) is B-collections-strings.md row 202. A loop over `GetInterfaces()` doesn't need ZLinq. |
| `using ZLinq;` | drop | Nothing left uses it. |

### Decide items
- **ZLinq assembly**: (a) none (recommended: `PooledArray<T>` covers the helper), (b) `MomSesImSpcl.Utilities.ZLinq` keyed on `com.cysharp.zlinq` (users must install ZLinq.Unity too; the ZLinq README already tells Unity users to), (c) a manual define `MOMSESIMSPCL_ZLINQ` documented in README (works for core-only installs, but one more step per project). Recommend (a); if a helper comes back, (b).

### Sources
- https://github.com/Cysharp/ZLinq (README: Unity install, `PooledArray`)
- https://raw.githubusercontent.com/Cysharp/ZLinq/main/src/ZLinq.Unity/Assets/ZLinq.Unity/package.json
- https://raw.githubusercontent.com/Cysharp/ZLinq/main/src/ZLinq.Unity/Assets/ZLinq.Unity/Runtime/ZLinq.Unity.asmdef
- https://raw.githubusercontent.com/Cysharp/ZLinq/main/src/ZLinq/Linq/ToArrayPool.cs
- https://www.nuget.org/packages/ZLinq
- https://github.com/GlitchEnzo/NuGetForUnity (install location; no word on define symbols)
- https://docs.unity.com/en-us/engine/6000.0/manual/programming-environment/script-compilation/assembly-definition-files/includes

## Netcode for GameObjects

v4 had `RpcTargetExtensions.cs` (38 lines, one member, whole file in `#if NETCODE`) and a hard asmdef reference to `Unity.Netcode.Runtime` (F-components-editor-misc.md). Current NGO: `com.unity.netcode.gameobjects` 2.13.3 released 2026-09-14 (2.14.0 on `develop-2.0.0`), `"unity": "6000.0"`. `RpcTarget` API is unchanged for this helper: `Not(ulong)`, `Not(ulong[])`, `Not(NativeArray<ulong>)`, `Not(NativeList<ulong>)`, `Not<T>(T) where T : IEnumerable<ulong>`, all with `RpcTargetUse`, present since 1.8 (where universal `[Rpc]` arrived); 2.x adds `Authority`/`NotAuthority`. No built-in target excludes both server and sender, so the helper is still useful. `Not(...)` copies the ids (into a Temp `NativeArray`/`NativeHashSet`) and keeps no reference, so the caller can free its buffer right away. `RpcTargetUse.Temp` returns a cached target that "should not be stored" and must not be disposed. Detection: UPM package, so `versionDefines` works. Assembly `MomSesImSpcl.Utilities.Netcode` (runtime, no `.Editor`): `references: ["Unity.Netcode.Runtime"]` (asmdef in NGO `Runtime/`; add `"MomSesImSpcl.Utilities"` only if a shared helper is used, this one uses none), `versionDefines: [{ "name": "com.unity.netcode.gameobjects", "expression": "2.0.0", "define": "MOMSESIMSPCL_NETCODE" }]`, `defineConstraints: ["MOMSESIMSPCL_NETCODE"]`. Minimum: 2.0.0 (the Unity 6 line this package targets and tests); the API floor is 1.8.1 (1.8.0 had an IL2CPP compile error with `[Rpc]`). IL2CPP: no `NetworkBehaviour` or RPC in this assembly, so NGO's IL post-processor has nothing to weave (verify it skips the assembly cleanly); no reflection, nothing to strip. `NativeArray<T>` is in `UnityEngine.CoreModule`, so no `com.unity.collections` reference. MIGRATION.md lists `RpcTargetExtensions` as removed (line 40): update it when restored.

### RpcTargetExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ExcludeServerAndSender(RpcTarget, RpcParams, out ulong[], bool, bool)` | modernize | Rename `NotServerAndSender` (NGO naming: `NotServer`, `NotMe`). Reuse C-unity-objects.md: hard-coded `0` → `NetworkManager.ServerClientId` (`public const ulong ServerClientId = 0`). Since `Not` copies the ids, the `out ulong[]` and the custom pool are not needed: fill a 2-element `new NativeArray<ulong>(2, Allocator.Temp)`, call `Not(ids, RpcTargetUse.Temp)`, dispose. Drop `_LogArrayBucket`/`_ForceStopLogging` (custom pool is gone, decision 3). BUG if ported naively to `ArrayPool<T>.Shared`: `Rent(2)` returns a longer array whose extra slots (0 or stale ids) would also be excluded. Take `in RpcParams`. Doc: returned target is Temp, use it in the same call, don't store or dispose. Distributed-authority mode has no server; what `ServerClientId` means there is unclear (verify, or document "client-server only"). |

### Decide items
- **Minimum NGO version**: (a) `2.0.0` (recommended: matches the Unity 6 target, only version line tested), (b) `1.8.1` (API floor, also covers NGO 1.x users on Unity 6, untested).

### Sources
- https://raw.githubusercontent.com/Unity-Technologies/com.unity.netcode.gameobjects/develop-2.0.0/com.unity.netcode.gameobjects/package.json
- https://raw.githubusercontent.com/Unity-Technologies/com.unity.netcode.gameobjects/develop-2.0.0/com.unity.netcode.gameobjects/CHANGELOG.md
- https://raw.githubusercontent.com/Unity-Technologies/com.unity.netcode.gameobjects/develop-2.0.0/com.unity.netcode.gameobjects/Runtime/Messaging/RpcTargets/RpcTarget.cs
- https://raw.githubusercontent.com/Unity-Technologies/com.unity.netcode.gameobjects/develop-2.0.0/com.unity.netcode.gameobjects/Runtime/Messaging/RpcParams.cs
- https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/tree/develop-2.0.0/com.unity.netcode.gameobjects/Runtime (asmdef `Unity.Netcode.Runtime.asmdef`)
- https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@1.8/api/Unity.Netcode.RpcTarget.html
- https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.5/api/Unity.Netcode.NetworkManager.html
- https://github.com/Unity-Technologies/com.unity.netcode.gameobjects/blob/release/1.8.0/com.unity.netcode.gameobjects/CHANGELOG.md (via search: 1.8.0 adds `[Rpc]`, 1.8.1 IL2CPP fix)

## Odin Inspector

v4 had five Odin-only files (RegexTester 89 lines, Title 41, Rotator 43, Test 22, SerializedSingletonMonoBehaviour 101), one Odin `#if` branch in EnumExtensions (180 lines, branch lines 168-174, plus an unconditional `using Sirenix.Utilities;` at line 5), one in IEnumerableExtensions (408 lines, `ToSerializedDictionary` at 391-406), and Odin-only attributes in SwingingLineRenderer (395 lines; `ChildGameObjectsOnly`, two `OnValueChanged` at 23-43). Current Odin: 4.1.0.1 (23 Nov 2026, patch notes). Odin ships from the Asset Store or odininspector.com as a folder plugin (`Assets/Plugins/Sirenix`) of **precompiled, auto-referenced DLLs** (`Sirenix.OdinInspector.Attributes`, `Sirenix.OdinInspector.Editor`, `Sirenix.Serialization`, `Sirenix.Serialization.Config`, `Sirenix.Utilities`, `Sirenix.Utilities.Editor`, `Sirenix.Reflection.Editor`); there is no Odin asmdef to reference, so an asmdef with `overrideReferences: false` sees them. Installing as a UPM package is possible only "from disk" with a hand-written `package.json` named `odininspector` (version set by the user), so `versionDefines` is not a reliable signal. **Detection: keep `defineConstraints: ["ODIN_INSPECTOR"]`** (current model). Odin's `EnsureOdinInspectorDefine` is an `[InitializeOnLoadMethod]` that adds `ODIN_INSPECTOR` and `ODIN_INSPECTOR_3` to the Player Settings define symbols of the selected build target on every editor load (source read in a public copy of Odin 3.0); projects on Odin 3.3 show `ODIN_INSPECTOR;ODIN_INSPECTOR_3;ODIN_INSPECTOR_3_1;ODIN_INSPECTOR_3_2;ODIN_INSPECTOR_3_3`. Odin 4.1.0 added Preferences > Scripting Defines with three modes: Player Settings (default), local `Assets/csc.rsp`, or Manual. Caveat: in the default mode the define stays in `ProjectSettings.asset` after Odin is removed, or for a teammate without Odin, so the Odin assemblies then fail to compile; that is Odin's documented behaviour and hits every Odin-dependent asset. Odin's "Editor Only Mode" adds `ODIN_INSPECTOR_EDITOR_ONLY` and leaves Odin serialization out of builds (Odin's own modules guard runtime serializer code with `#if !ODIN_INSPECTOR_EDITOR_ONLY`). Result: nothing from this list moves into an Odin assembly; `MomSesImSpcl.Utilities.Odin.Editor` keeps only `ChildLabelDrawer`, and the runtime `MomSesImSpcl.Utilities.Odin` stays gone (group D).

### Utilities/RegexTester.cs (89)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `RegexTester` (type) | drop | Already dropped (E-utilities.md: "Odin dependency; editor test UI for string extensions"). A `[Serializable]` holder of three Odin `[Button]`s that `Debug.Log` the result of `ExtractBefore/Between/After`. v5 covers these with `Tests/Editor/StringExtensionsTests.cs`. Restoring it would also need a rewrite: v5 reordered the parameters to `(pattern, occurrence, rightToLeft, length)` (MIGRATION.md, StringExtensions table), and it uses the dropped `Title` and the renamed `ConvertToTitleCase` (now `ToTitleCaseInvariant`). |

### Utilities/Title.cs (41)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Title` (type) | replace | Already dropped (E-utilities.md: "Odin-only inspector decoration"). It fakes a header with a hidden static `bool` and a `[TitleGroup("$titleName")]`. Built-ins: Odin's `[Title("...")]` on the next field, or Unity's `[Header("...")]` without Odin. BUG (verify): `titleName` is `readonly` and not serialized, and the type has no parameterless ctor, so after deserialization (domain reload, scene load) the instance may be rebuilt without the ctor and the title is empty. The static `titleField` is shared by all instances. |

### Components/Rotator.cs (43)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Rotator` (type) | drop | Already dropped (F-components-editor-misc.md: Odin-only `[Button]`, no Undo; multi-select editing of Rotation Z in the Transform inspector does the same). Additional: a null entry in `transforms` throws; the whole class body is `#if UNITY_EDITOR`, so serialized fields differ between editor and player (harmless only because `EditorComponent` destroys it in players). |

### Test.cs (22)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `Test` (type) | drop | Already dropped (F-components-editor-misc.md: scratch test MonoBehaviour; unconditional `using Sirenix.OdinInspector` did not compile without Odin). Its base `EditorMonoBehaviour` is replaced by the `EditorOnly` tag (MIGRATION.md). `ShuffleBag` has EditMode tests in v5. |

### Components/Singleton/SerializedSingletonMonoBehaviour.cs (101)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SerializedSingletonMonoBehaviour<T>` (type) | drop | v5 has no `SingletonMonoBehaviour<T>` any more (MIGRATION.md: "`SingletonMonoBehaviour<T>`, `InitializationMethod`" dropped; `CameraHelper` no longer derives from it), so the Odin twin has no plain base to mirror. It would be the only *runtime* Odin type, which brings back the runtime Odin assembly removed in group D, and it needs Odin serialization in builds: it breaks player builds in Odin's Editor Only Mode (would need `defineConstraints: ["ODIN_INSPECTOR", "!ODIN_INSPECTOR_EDITOR_ONLY"]`, verify), and IL2CPP needs Odin's AOT generation plus a `link.xml` for the Sirenix assemblies. Unused anywhere (F-components-editor-misc.md). |
| `Init` / `Instance` | drop | Same bugs as the dropped plain singleton (F-components-editor-misc.md): `Instance is not null` bypasses Unity's null check (a destroyed instance blocks every new one until `OnDestroy` runs); `OnValidate` mode can assign a prefab asset as `Instance`; a duplicate destroys its whole GameObject; `DontDestroyOnLoad` works only on root objects. Additional: the `new virtual bool DontDestroyOnLoad` property hides `Object.DontDestroyOnLoad`; the call in `Init` still binds to the method only because C# drops non-invocable members in an invocation, which reads like recursion. |

### Extensions/EnumExtensions.cs (Odin parts only)
| Member | Verdict | Reason / improvement |
|---|---|---|
| file-level `using Sirenix.Utilities;` | drop | BUG (B-collections-strings.md): unconditional, so the file failed to compile without Odin. Gone in v5. |
| `EnumTypeCheck` `#if ODIN_INSPECTOR` branch (`GetNiceName`) | drop | Only changed the error text (`int` instead of `Int32`). v5's `CheckSize<E, T>` uses `Type.Name` for everyone. Not worth an assembly; if the C# alias matters, a 10-entry switch on `Type.GetTypeCode` does it without Odin. |

### Extensions/IEnumerableExtensions.cs (Odin parts only)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ToSerializedDictionary<T,K,V>` | replace | Already decided in group D (MIGRATION.md): `SerializedDictionary` is gone; `enumerable.ToDictionary(...)` into a `[SerializeField] Dictionary<K,V>`. It was never Odin-specific (it only wrapped `ToDictionary`); the `#if ODIN_INSPECTOR` was wrong. |

### Components/SwingingLineRenderer.cs (395)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `SwingingLineRenderer` (type) | drop | Decision 6. Its Odin parts were cosmetic only (`[ChildGameObjectsOnly]`, `[OnValueChanged]` to resize the LineRenderer live); none needs an Odin assembly. Bugs for the record in F-components-editor-misc.md. |

### Decide items
1. **Stale `ODIN_INSPECTOR` after Odin removal.** Options: (a) accept and document in the README ("removing Odin: also remove `ODIN_INSPECTOR` from Player Settings, or use Odin 4.1's csc.rsp mode for teams with mixed licences"); (b) build our own detector. A detector can't help: Unity does not reload any script assembly while one assembly has compile errors, so an editor script that checks for `Sirenix.OdinInspector.Editor` never runs in exactly the broken case. Recommend (a).
2. **Constraint symbol.** `ODIN_INSPECTOR` (every Odin version) vs `ODIN_INSPECTOR_3` (3.0+). Recommend `ODIN_INSPECTOR` unless `ChildLabelDrawer` uses a 3.x-only API; verify which symbols Odin 4.x adds (`ODIN_INSPECTOR_4`?), the 4.1 notes don't list them.
3. **Anything worth an Odin assembly from this list?** All verdicts are drop/replace, so the runtime Odin assembly stays removed. Recommend no change; revisit only if a new Odin-only feature is wanted.

### Sources
- https://odininspector.com/patch-notes (4.1.0.1, Scripting Defines preference, csc.rsp mode)
- https://odininspector.com/tutorials/getting-started/install-odin-inspector-as-a-unity-package (package name `odininspector`, from disk only, `link.xml` list)
- https://github.com/JiangWZW/Realtime-GPU-Contour-Curves-from-3D-Mesh/blob/main/GPUCV_2022_EGSR/Assets/Plugins/Sirenix/Odin%20Inspector/Scripts/Editor/EnsureOdinInspectorDefine.cs (Odin's `EnsureOdinInspectorDefine` source, Odin 3.0, via `gh api`)
- https://github.com/oculus-samples/Unity-NorthStar/blob/main/ProjectSettings/ProjectSettings.asset (define list of an Odin 3.3 project, via `gh search code`)
- https://github.com/GameDevelopmentKit/GameFoundation/tree/master/Plugins/Sirenix (shipped DLL names; `ODIN_INSPECTOR_EDITOR_ONLY` guard in `Modules/Unity.Localization/Runtime/LocalizedStringFormatter.cs`)

## Roslyn / RuntimeCodeExecutor

v4 had `Utilities/RuntimeCodeExecutor.cs` (251 lines, `#if UNITY_EDITOR && ODIN_INSPECTOR`, inside the runtime asmdef), `Interfaces/ICodeGenerator.cs` (29), no `CodeGenerator` component (never in history), and 7 editor-only DLLs under `Plugins/` (13.1 MB of DLLs, 20.3 MB with the XML docs): `Microsoft.CodeAnalysis` 4.13.0 (5.05 MB), `Microsoft.CodeAnalysis.CSharp` 4.13.0 (7.07 MB), `Microsoft.CodeAnalysis.Scripting` + `.CSharp.Scripting` 4.13.0 (unused by any code), `System.Collections.Immutable` 9.0.3, `System.Reflection.Metadata` 9.0.3, `System.Runtime.CompilerServices.Unsafe` 6.1.0 (assembly versions read from the blobs). **Unity 6000.6.11f1 ships its own copies** in `Editor/Data/BCLExtensions` (runtime + targeting pack for netstandard2.1, referenced by every assembly): `System.Collections.Immutable` 8.0.0.0, `System.Reflection.Metadata` 8.0.0.0, `System.Runtime.CompilerServices.Unsafe` 6.0.0.0 (its `PackageOverrides.txt` lists package versions 8.0.0 / 8.0.1 / 6.1.2). That is why v5's `EnumExtensions` compiles `Unsafe.As` with no bundled DLL. Bundling the 9.0 copies again conflicts: Unity closed "CS1705 when BCLExtensions override higher-version NuGet dependencies" (6000.5.0a7+, 6000.6.0a2) as **As Designed**: "we cannot support the co-existence of two versions of the same package". Roslyn 4.13 itself references exactly Immutable 8.0.0.0, Metadata 8.0.0.0, Unsafe 6.0.0.0 (read from its metadata), so it runs on Unity's copies; **4.13.0 is the newest Roslyn that does**: 4.14.0 and 5.x need Immutable/Metadata 9.0 or 10.0 (UnityNuGet registry dependency lists). Roslyn 4.13 also references `System.Text.Encoding.CodePages` 7.0.0.0, which Unity provides only as a Mono facade (verify it binds). **IL2CPP**: the v4 tool was editor-only, and the Unity 6.6 editor runs Mono, so IL2CPP does not apply to it. In a player, compiling is possible but running the result is not: IL2CPP is AOT, "An AOT platform can't implement any of the methods in the System.Reflection.Emit namespace" and `dynamic` "requires JIT compilation, which is not possible with IL2CPP" (Unity manual); loading new IL needs the same JIT (exact exception of `Assembly.Load(byte[])` under IL2CPP: verify). UnityNuGet even ships Roslyn with `defineConstraints: ["UNITY_EDITOR"]`. **Detection proposal**: editor-only assembly `MomSesImSpcl.Utilities.Roslyn.Editor` with `includePlatforms: ["Editor"]`, `defineConstraints: ["MOMSESIMSPCL_ROSLYN"]`, and `versionDefines: [{ "name": "org.nuget.microsoft.codeanalysis.csharp", "expression": "4.0.0", "define": "MOMSESIMSPCL_ROSLYN" }]`. UPM users (OpenUPM UnityNuGet scoped registry, scope `org.nuget`, package `org.nuget.microsoft.codeanalysis.csharp`, use `4.13.0` on Unity 6.6) get the define automatically. NuGetForUnity installs DLLs into `Assets/Packages` (default) or one embedded `Packages/nuget-packages` folder, so no per-package name exists for `versionDefines`; those users add `MOMSESIMSPCL_ROSLYN` to the Scripting Define Symbols once (README). References: the Roslyn DLLs are precompiled; use `overrideReferences: true` with `precompiledReferences: ["Microsoft.CodeAnalysis.dll", "Microsoft.CodeAnalysis.CSharp.dll"]` (robust even if an installer turns off Auto Reference; verify UnityNuGet's DLL import settings) plus `MomSesImSpcl.Utilities` if it uses package helpers. The package ships no DLLs.

### Utilities/RuntimeCodeExecutor.cs (251)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `RuntimeCodeExecutor` (type) | decide | Drop (current v5, E-utilities.md) or keep as the editor-only Roslyn integration above. If kept: rewrite as a plain `EditorWindow` ("Run C#": usings field, code field, object context list, Run button) instead of a `[Serializable]` Odin-button holder embedded in a MonoBehaviour (decision 10: plain Unity UI where the outcome is the same). Either way no bundled DLLs. |
| `RunCode` | modernize | BUG: with `contexts == null` it passes `Array.Empty<object>()` to `Main(Object[])` → `TargetParameterCountException` (pass `new object[] { Array.Empty<Object>() }`). BUG: the generated `Main` is `async void`, so exceptions in user code never reach this `try/catch`, and `RunCode` returns before user code finishes: generate `async Task` and await it. `async void` on `RunCode` itself is fine for a UI handler. `isCompiling` is reset in `CompileScriptAsync`'s `finally`, so the button re-enables before `Invoke` runs. |
| `CompileScriptAsync` | modernize | Earlier BUGs (E-utilities.md): every run `Assembly.Load`s a new assembly that is never unloaded; a `null` returned from the `Task.Run` lambda becomes a `TaskCanceledException` used as control flow; verify `codeGenerator.Interface` (a `UnityEngine.Object` null check) off the main thread. Improvements: load with `UnityEngine.Assemblies.CurrentAssemblies.LoadFromBytes` (Unity 6.6 API, "guaranteed to work correctly with code reload", unlike `Assembly.Load`), which also "prevents assemblies with the same AssemblyName from being loaded", so the fixed name `MomSesImSpcl_Dynamic` must become unique per run (e.g. suffix a counter). Return `ImmutableArray<Diagnostic>` instead of logging inside the worker. Build the code on the main thread, compile on the worker. |
| error reporting (diagnostic loop) | modernize | BUG: line numbers are 0-based (`StartLinePosition.Line`) and point into the generated wrapper (using lines + 8 header lines + fields), not the user's code, so every reported line is off. Subtract the wrapper offset, add 1, or use `#line` directives in the wrapper. |
| `stringBuilder` field | modernize | Shared, used on a worker thread, and not cleared when an exception interrupts a build, so the next run starts with stale text. Use a local `StringBuilder` (or the pooled one from decision 3). |
| `assemblies` cache | keep | `MetadataReference.CreateFromFile` for every loaded non-dynamic assembly, built once per domain (the field is not serialized, so a domain reload clears it). Fine; document that assemblies loaded later in the session are not visible. |
| `CSharpCompilationOptions` / parse options | modernize | No `LanguageVersion`: Roslyn 4.13 defaults to C# 13 while Unity compiles C# 9, so user code can use features whose support types are missing (e.g. `init` needs `IsExternalInit`, which v5 no longer has: MIGRATION.md). Set `LanguageVersion.CSharp9`; pass `allowUnsafe` only if wanted. |
| hand-built wrapper (`_code`, padding, `TrimStart(int)`, `RemoveLast`) | replace | `Microsoft.CodeAnalysis.CSharp.Scripting` (`CSharpScript.RunAsync(code, ScriptOptions.Default.WithReferences(...).WithImports(...), globals)`) does the wrapping, usings and diagnostics itself and accepts a globals object for the contexts. Costs one more package (`org.nuget.microsoft.codeanalysis.csharp.scripting`); verify it runs on Unity's Mono (it uses its own assembly loader, which bypasses `CurrentAssemblies`). Otherwise keep the manual wrapper, fixed as above. `TrimStart(int)` is now `TrimStartMax` (MIGRATION.md). |
| `useCodeFromFile` + `codeGenerator` | drop | Needs `ICodeGenerator` (dropped, decision 6). If a file source is wanted, the window takes a `TextAsset` or file path and reads it on the main thread; no interface. |

### Interfaces/ICodeGenerator.cs (29)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `ICodeGenerator` | drop | Decision 6. Exists only for `RuntimeCodeExecutor`. If the file mode came back it would return one result type instead of two `out List<string>` (F-components-editor-misc.md); a `TextAsset` is simpler. |

### Bundled DLLs (Plugins/Microsoft/CodeAnalysis/*, Plugins/System/*)
| Member | Verdict | Reason / improvement |
|---|---|---|
| `System.Collections.Immutable` 9.0.3, `System.Reflection.Metadata` 9.0.3 | drop | Unity 6.6 provides 8.0.0.0 of both; a second, higher version gives CS1705 and Unity calls that "As Designed". Roslyn 4.13 needs only 8.0. |
| `System.Runtime.CompilerServices.Unsafe` 6.1.0 | drop | Unity 6.6 provides it (6.0.0.0, same assembly identity); duplicate names break the build ("Multiple precompiled assemblies with the same name", Unity forum reports). |
| `Microsoft.CodeAnalysis`, `.CSharp` 4.13.0 | drop (from the package) | 12 MB in a utility package, mostly unused by most users; installed by the user instead (UnityNuGet `4.13.0` or NuGetForUnity). |
| `Microsoft.CodeAnalysis.Scripting`, `.CSharp.Scripting` | drop | Never used by v4 code. |

### Decide items
1. **Keep RuntimeCodeExecutor at all?** Options: (a) drop (v5 today); (b) editor-only integration `MomSesImSpcl.Utilities.Roslyn.Editor` as an `EditorWindow`, user installs Roslyn, detection as above; (c) separate package that depends on `org.nuget.microsoft.codeanalysis.csharp` 4.13.0 (needs the OpenUPM UnityNuGet scoped registry in every user project, since a UPM `dependencies` entry can't add a registry). Recommend (a): it is a personal debug tool, every in-editor alternative (Unity's Immediate window in Rider/VS while debugging, a `[MenuItem]` script) costs the user less than a 12 MB dependency, and it pins users to Roslyn ≤ 4.13 on Unity 6.6. If Mark wants it, (b), with the bug fixes above.
2. **Detection for NuGetForUnity users** (only if 1b): the manual define `MOMSESIMSPCL_ROSLYN` (recommended: one constraint, two ways to set it) vs supporting UnityNuGet only.
3. **Player (runtime) use**: not supported. Mono backend only, and UnityNuGet excludes Roslyn from builds anyway. Recommend editor-only; say so in the README.

### Sources
- https://issuetracker.unity.com/issues/22361/cs1705-error-is-thrown-when-bclextensions-assemblies-override-higher-version-nuget-dependencies (As Designed, 6000.5.0a7+/6000.6.0a2)
- https://openupm.com/blog/registry-changes-to-conform-to-net-standard-2-1-shipped-with-unity-2021-2-1e9753d49826/ and https://issuetracker.unity3d.com/issues/using-a-net-standard-2-dot-1-dll-that-references-system-dot-runtime-dot-compilerservices-dot-unsafe-via-nuget-results-in-missingmethodexception (history: Unsafe removed from Mono in 2021.2; search summaries only)
- https://discussions.unity.com/t/com-unity-pipeline-ships-an-outdated-unsafe-dll-causing-missingmethodexception-after-collections-2-6-8/1735411 (duplicate Unsafe DLLs; search summary only)
- Unity 6000.6.11f1 editor, `Editor/Data/BCLExtensions` (`FrameworkList.xml`, `PackageOverrides.txt`, assembly versions read with `AssemblyName.GetAssemblyName`)
- https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/assemblies/currentassemblies/loadfrombytes
- https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/scripting-backends/il2cpp/scripting-restrictions
- https://raw.githubusercontent.com/xoofx/UnityNuGet/master/registry.json (Roslyn listed with `defineConstraints: ["UNITY_EDITOR"]`) and its README (scoped registry `https://unitynuget-registry.openupm.com`, scope `org.nuget`)
- https://unitynuget-registry.openupm.com/org.nuget.microsoft.codeanalysis.csharp and `.../org.nuget.microsoft.codeanalysis.common` (versions up to 5.12.0; dependency versions per release)
- https://raw.githubusercontent.com/GlitchEnzo/NuGetForUnity/master/README.md (install locations `Assets/Packages`, `Packages/nuget-packages`)
