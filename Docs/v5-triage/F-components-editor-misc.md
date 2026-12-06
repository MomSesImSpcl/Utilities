# Triage F: Components, Attributes, Editor, Interfaces, root files, Shaders, Textures, text files, CustomScriptTemplates, asmdefs

Scope: `Assets/Plugins/MomSesImSpcl/Scripts/{Components,Attributes,Editor,Interfaces}`, `AssemblyInfo.cs`, `IsExternalInit.cs`, `Test.cs`, `Shaders/`, `Textures/`, root `.txt` files, `Assets/Plugins/CustomScriptTemplates/`, both MomSesImSpcl `.asmdef` files.
Verdicts: keep / modernize / replace / drop / decide. The first row of each section is the file- or type-level verdict (counted in the Summary). Rows below it are member notes.

## MomSesImSpcl.asmdef (runtime)
GUIDs resolved by matching `.asmdef.meta` files in the Unity package cache and in local installs of the third-party assets. None of the third-party assemblies are in this repo, so the repo does not compile standalone.

| Member | Verdict | Reason / improvement |
|---|---|---|
| MomSesImSpcl.asmdef | modernize | Rename to `MomSesImSpcl.Utilities` (name, `rootNamespace`). Remove every third-party reference. Put optional Unity packages behind `versionDefines`, not hand-set scripting defines. |
| `GUID:db2875c6bc6e11c4fb8730f4afcd8265` | drop | `ACTk.Runtime` (Anti-Cheat Toolkit, Code Stage). Third-party. |
| `GUID:1491147abca9d7d4bb7105af628b223e` | drop | `Unity.Netcode.Runtime` (com.unity.netcode.gameobjects). It is a Unity package, but a general helper package should not hard-reference it; put NGO helpers behind a `versionDefines` define, or drop them. |
| `GUID:0c752da273b17c547ae705acf0f2adf2` | drop | `FMODUnity`. Third-party. |
| `GUID:2a0d1602c4d48c643bc5f848459f18a7` | drop | `Rewired`. Third-party. |
| `GUID:f51ebe6a0ceec4240a699833d6309b23` | drop | `UniTask` (Cysharp). Third-party. |
| `GUID:2665a8d13d1b3f18800f46e256720795` | decide | `Unity.Burst`. Unity package. In this triage only SwingingLineRenderer uses it; other triages decide whether jobs/Burst code stays. If it stays, it is a hard `package.json` dependency. |
| `GUID:e0cd26848372d4e5c891c569017e11f1` | decide | `Unity.Collections`. Same as Burst (NativeArray itself is in UnityEngine; Collections is needed only for the package's own types). |
| `GUID:d8b63aba1907145bea998dd612889d6b` | decide | `Unity.Mathematics`. Used widely (`math`, `float3`); probably a hard dependency. |
| `GUID:6055be8ebefd69e48b49212b09b47b2f` | modernize | `Unity.TextMeshPro`, which is in `com.unity.ugui` 2.0 in Unity 6. Gate it with `versionDefines` on `com.unity.ugui` instead of the manual `TMP` define that FPS.cs needs. |
| `allowUnsafeCode: true` | decide | Keep only if a kept file uses `unsafe` (other triages). |

## MomSesImSpclEditor.asmdef
| Member | Verdict | Reason / improvement |
|---|---|---|
| MomSesImSpclEditor.asmdef | modernize | Rename to `MomSesImSpcl.Utilities.Editor`, Editor platform only. Keep only the runtime reference. |
| `GUID:db2875c6bc6e11c4fb8730f4afcd8265` | drop | `ACTk.Runtime` (used only by the ACTk cases in AsEnumDrawer). |
| `GUID:0c752da273b17c547ae705acf0f2adf2` | drop | `FMODUnity`. |
| `GUID:aab3caaf43456d6449a3e035348ff798` | drop | `FMODUnityEditor`. |
| `GUID:682192562fa5113408a38b895f98338f` | keep | The runtime `MomSesImSpcl.asmdef` in this repo. The only GUID that resolves inside the repo. |
| `GUID:2a0d1602c4d48c643bc5f848459f18a7` | drop | `Rewired` (used only by CustomRewiredStandaloneInputModuleEditor). |

## AssemblyInfo.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| AssemblyInfo | modernize | Keep the `[assembly: InternalsVisibleTo]` attribute, but point it at the new editor and test assembly names. The empty `AssemblyInfo` class can go. |

## IsExternalInit.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| IsExternalInit | modernize | Needed for `init` (used in Pooling wrappers). Make it `internal`: a `public` polyfill collides with the same type from other libraries in user assemblies. Verify whether Unity 6000.6's BCL already ships the type; if it does, drop this file. |

## Test.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Test | drop | A scratch test MonoBehaviour in the runtime assembly. Depends on Odin `[Button]`, which does not compile without Odin. |

## AngleFinder.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| AngleFinder | decide | Editor debug tool (mouse angle gizmo). Keep only as an editor-only debug helper with the fixes below; otherwise drop. |
| `OnGUI` | — | BUG: passes `Event.mousePosition` (GUI space, y down, in points) straight to `ScreenToWorldPoint` (screen space, y up, in pixels). The target is mirrored about the screen's horizontal centre line, so angle and radius are wrong unless the object is vertically centred on screen. HiDPI scaling also skews it (verify). |
| `OnEnable` / `OnDestroy` | — | BUG: every `OnEnable` adds a new `InspectorComment`, but `OnDestroy` removes only the last one. Toggling the component, or each domain reload under `[ExecuteAlways]`, stacks duplicate comments. |
| `camera is not null` | — | Bypasses Unity's null check; a destroyed main camera passes the check. Use the implicit bool (core rule). |

## CameraHelper.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CameraHelper | drop | Built on `SingletonMonoBehaviour` (decided: drop). It silently adds a Canvas to a camera child just to receive `OnRectTransformDimensionsChange`. Dropping it breaks CameraShake and Letterbox (`OnAspectRatioChanged`). decide: if a resize event is wanted, add a small non-singleton `ScreenSizeWatcher` (one `Screen.width/height` comparison per frame, 0 B/frame). |
| `OnAspectRatioChanged` (static event) | — | Survives Enter Play Mode without domain reload. It is never reset, so a subscriber that did not unsubscribe leaks into the next session. Any replacement must reset it in `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`. |
| `Camera` (static) | — | `Instance!.camera` throws NullReferenceException when there is no instance; there is no `TryGet` path. |
| field initializers `Screen.width/height` | — | Unity API called from the MonoBehaviour constructor. Verify that this is allowed in 6000.6; if not, move it to `Awake`. |
| `Invoke(nameof(DestroyThis), float.Epsilon)` | — | Runs under `[ExecuteInEditMode]`. Verify that `Invoke` fires in edit mode; if it does not, the misplaced component is never removed. |

## CameraShake.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CameraShake | decide | Needs DOTween (third-party), UniTask (optional), the dropped singleton and CameraHelper. Choice: drop, or rewrite dependency-free as an additive offset applied in `LateUpdate` that does not overwrite the camera position. Note that Cinemachine Impulse already covers this for Cinemachine users. |
| `Shake(...)` async | — | BUG: forces `Time.timeScale = 1f` after the freeze. Shaking while the game is paused (0) or in slow motion (0.5) unpauses or resets it. Restore the previous value instead. |
| `_FreezeTime` | — | Frames with UniTask, milliseconds without it: the same argument means different units depending on a define. |
| `KillTween` / `originPosition` | — | Snaps the camera back to the position it had when the shake started, so it fights any follow script. |
| `static originPosition`, `static shakeTween` | — | Survive Enter Play Mode without domain reload. If the tween reference is not cleared at play exit (verify whether DOTween fires `OnFinish` on teardown), the next session restores a stale position. |

## CustomEventTrigger.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomEventTrigger | drop | Game-specific: `EventTrigger` plus a comment and an `IFlag` tag. `EventTrigger` handles every pointer, drag and scroll interface, so it swallows events that parent `ScrollRect`s need. A helper package should not encourage it. |
| `Flag` | — | `?.` on `Interface`, which is usually a `UnityEngine.Object`, bypasses the destroyed-object check (core rule). |

## DevelopmentMonoBehaviour.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| DevelopmentMonoBehaviour | modernize | Strip at build time instead: an `IProcessSceneWithReport` that removes the objects in non-development builds. That costs nothing at runtime and avoids an Awake-then-Destroy pass. Trade-off: scene stripping does not cover prefabs instantiated at runtime, so keep the runtime check as a fallback. `!Application.isEditor` is redundant because `Debug.isDebugBuild` is already true in the editor. |

## EditorComponent.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| EditorComponent | modernize | Base class for editor-only components that calls `Destroy(this)` in player `Awake`, so the component still ships and costs an Awake. Strip it at build time instead: `hideFlags = HideFlags.DontSaveInBuild` set in `Reset`/`OnValidate` (verify that this strips scene components), or the `IProcessSceneWithReport` pass above. Inactive objects never run Awake, so the runtime path misses them. |

## EditorMonoBehaviour.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| EditorMonoBehaviour | replace | Unity's built-in `EditorOnly` tag already strips such GameObjects from player builds at build time. Only users are Test.cs (dropped). |

## FPS.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| FPS | modernize | General debug helper. Gate it with `versionDefines` (com.unity.ugui) instead of the manual `TMP` define; when the define is missing, scenes get a Missing Script. |
| `Update` | — | Allocates a string every frame (`int.ToString`) and sets `text` every frame, which forces a TMP mesh rebuild each frame. Use `TMP_Text.SetText("{0}", value)` (0 B) and only when the shown integer changes. Trade-off: one int compare per frame. |
| `fpsCounter` (FPSCounter, other triage) | — | The first frames show about 10× the real FPS because the smoothed delta starts at 0, and the EMA weight is per frame, so it depends on frame rate. Flag for the FPSCounter owner. |

## InspectorComment.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| InspectorComment | modernize | General and useful. Same editor-only stripping as EditorComponent, and XML docs per the rules. `Comment` exists only in the editor, so callers must `#if UNITY_EDITOR`; document that. |

## Letterbox.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Letterbox | decide | Pillarbox bars for screens wider than a maximum aspect ratio. A general idea, but it depends on CameraHelper (dropped) and has the bugs below. Choice: rewrite on a resize watcher, or drop. A built-in alternative is `Camera.rect` viewport pillarboxing (verify how URP and HDRP clear the area outside the viewport). |
| file compile | — | BUG: uses `[TupleLabels]`, which exists only under `#if ODIN_INSPECTOR`, while Letterbox itself is not conditional. Without Odin the assembly fails to compile. |
| `AdjustLetterBoxBars` | — | BUG: indexes `borders[0..3]` unchecked. Adding the component with an empty array (the default) throws IndexOutOfRangeException in Start. |
| `AdjustLetterBoxBars` | — | BUG: writes screen pixels into `sizeDelta`, which is in canvas units. With a Canvas Scaler factor other than 1, the bars are the wrong width. |
| top/bottom bars | — | Never shown (always deactivated), so tall screens get no letterbox. Either the name or the feature is wrong. |
| `OnValidate` | — | `EditorApplication.delayCall += AdjustLetterBoxBars` runs after the object may be destroyed (MissingReferenceException). Image colour changes are not recorded with `Undo`/`SetDirty`, so they may not be saved (verify). |

## LightFlicker.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| LightFlicker | decide | Generic effect that needs DOTween. Choice: drop, or rewrite dependency-free (per-frame lerp to a random target; O(1), 0 B/frame). With many lights, a single manager updating them all beats one Update per component. |
| `OnEnable` → `Flicker` chain | — | BUG: the tween chain is never killed. A disabled light keeps flickering, and each re-enable starts another concurrent chain. Kill in OnDisable and OnDestroy. |
| `[Range(0, float.MaxValue)]` | — | Produces an unusable slider; use `[Min(0)]`. `minIntensityMultiplier > 1` gives a negative target intensity (verify whether `Light.intensity` clamps it). |
| HDRP | — | Verify that writing `Light.intensity` is the right path for HDRP's physical light units in 6000.6. |

## PositionViewer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PositionViewer | modernize | Useful editor debug view. Merge it with RotationViewer into one editor-only `TransformViewer` that has no serialized fields: let its editor compute and draw the values read-only. Today live values are written into serialized fields, which leaves stale data in scene files and adds VCS noise. |
| `Center` | — | Odin-only button. No `Undo.RecordObject`, and a null `_Transform` throws. |
| `[Header("Rect Transform")]` ×2 | — | Duplicate headers in the non-Odin layout. |

## RotationViewer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| RotationViewer | modernize | Merge into `TransformViewer` (see PositionViewer). |
| property XML docs | — | Every property's doc says `<see cref="eulerAngles"/>` (copy-paste); fix in the rewrite. |

## Rotator.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| Rotator | drop | Odin-only `[Button]`. It sets Z rotation on children with no Undo. Multi-select editing in the Transform inspector already does this. |

## Singleton/InitializationMethod.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| InitializationMethod | drop | Used only by the singleton bases and by CameraHelper and CameraShake (all dropped or decided). |

## Singleton/SingletonMonoBehaviour.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| SingletonMonoBehaviour<T> | drop | Already decided. What breaks: CameraHelper and CameraShake (direct), Letterbox (through `CameraHelper.OnAspectRatioChanged`). Nothing else in the repo uses it. For the record: `Instance is not null` bypasses Unity's null check; the OnValidate path can assign a prefab asset as Instance; a duplicate destroys the whole GameObject; `DontDestroyOnLoad` only works on root objects. |

## Singleton/SerializedSingletonMonoBehaviour.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| SerializedSingletonMonoBehaviour<T> | drop | Already decided. Odin-only (`SerializedMonoBehaviour`) and unused anywhere. |

## SwingingLineRenderer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| SwingingLineRenderer | decide | A game or demo component (pendulum rope); probably not a helper. If kept, fix the bugs below. It is the only component here that needs Burst/Collections. |
| `Reset` | — | BUG: dereferences `lineRenderer` before it is assigned (it is set only in `Awake`, which does not run in edit mode). Add Component throws NullReferenceException. |
| `LineRendererJob.Execute` | — | BUG: the loop runs to `i = segments-1` with `t = i/segments`, overwriting the last point (the attached object) with a point at t = (n-1)/n, so the line never reaches the object. Use `t = i/(n-1)` and stop at `n-2`. |
| `Update` | — | BUG: reads `attachedObject` position before the job that moves it, so the line end lags one frame. The job dependency adds nothing, because the second job does not read the first job's output. |
| `InvokeEvent` | — | BUG: detection is frame-rate dependent (`|angle| < 1°` window). Example: swingSpeed 5, swingAngle 30 at 30 fps steps about 5° per frame near the origin and can skip the window. Detect a sign change of the angle or of its derivative instead. |
| jobs for 1 transform and ≤255 points | — | Under these conditions scheduling overhead likely exceeds the work. Jobs pay off only when many instances are batched (the TODO's "static update"); measure before keeping them. Ladder: L0 first. |
| `swingTime` | — | An unbounded float accumulator loses precision in long sessions. Wrap it by the period (`2π / swingSpeed`). |
| edit-mode `Populate(() => Vector3.zero)` | — | Redundant: `NativeArray` is zero-cleared by default. |

## Attributes/AsEnumAttribute.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| AsEnumAttribute | keep | A general, small attribute; `[Conditional("UNITY_EDITOR")]` is correct. Add XML docs per the rules. Validate that `EnumType` is an enum (the drawer currently throws). |

## Attributes/ChildLabelAttribute.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ChildLabelAttribute | drop | Odin-only and unused anywhere. A plain PropertyDrawer version would need its own child-iteration drawer; not worth it. |

## Attributes/ElementNameAttribute.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ElementNameAttribute | keep | General. Fix the drawer (below). |

## Attributes/ElementNamesAttribute.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ElementNamesAttribute | keep | General. Fix the drawer (below). Doc comments on the constructors say `ElementNameAttribute`. |

## Attributes/TupleLabelsAttribute.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| TupleLabelsAttribute | decide | Keep it only if `SerializedTuple` survives the Data triage. If so, remove the `#if ODIN_INSPECTOR` and add a plain PropertyDrawer that draws both items on one line with the labels (worth it: small, and today non-Odin users get nothing). |
| `#if ODIN_INSPECTOR` | — | BUG: Letterbox (unconditional) and LightFlicker use it, so non-Odin projects fail to compile (see Letterbox). |

## Editor/CustomEditors/CustomEventTriggerEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomEventTriggerEditor | drop | Goes with CustomEventTrigger. |

## Editor/CustomEditors/CustomRewiredStandaloneInputModuleEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomRewiredStandaloneInputModuleEditor | drop | Rewired (third-party). |

## Editor/CustomEditors/PositionViewerEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PositionViewerEditor | modernize | Becomes the `TransformViewer` editor. Draw computed values read-only (`EditorGUI.DisabledScope`) instead of writing them into serialized fields. Drop the Odin base-class switch. |
| `EditorApplication.update += Repaint` | — | Repaints at editor tick rate even when nothing moves. Override the built-in `Editor.RequiresConstantRepaint()`, or repaint only when `transform.hasChanged`. |
| `OnInspectorGUI` order | — | Draws the inspector before updating the values, so it always shows the previous frame's values. |
| `_rectTransform?.ToWorld(...)` | — | `?.` on a `UnityEngine.Object` (core rule), plus a lambda allocated per repaint (editor-only, minor). |

## Editor/CustomEditors/RotationViewerEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| RotationViewerEditor | modernize | Same as PositionViewerEditor; merge into one editor. |

## Editor/ProgressBar.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ProgressBar | replace | Odin-only and unused. Built-ins: `UnityEditor.Progress` (background tasks), `EditorUtility.DisplayProgressBar` (modal), `EditorGUI.ProgressBar` (inspector). `Hide => true` means `remainingTime` is never shown (dead code). |

## Editor/PropertyDrawers/AsEnumDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| AsEnumDrawer | modernize | Replace the `dynamic` and `boxedValue` type switch with `SerializedProperty.longValue`/`ulongValue` plus `Enum.ToObject`. That means no `dynamic` (verify that `Microsoft.CSharp` is even available under .NET Standard 2.1) and no ACTk cases. |
| non-integer field | — | Throws `NotSupportedException` on every repaint. Draw a HelpBox and fall back to the default field instead. |
| `[Flags]` enums | — | `EnumPopup` cannot edit flags; use `EnumFlagsField` when the enum has `[Flags]`. |
| multi-object editing | — | No `EditorGUI.showMixedValue`, so mixed values show the first target's value. |

## Editor/PropertyDrawers/ChildLabelDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ChildLabelDrawer | drop | Odin-only drawer for an unused attribute. |

## Editor/PropertyDrawers/ElementNameDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ElementNameDrawer | modernize | Parse the last `[n]` in the property path without exceptions. Override `GetPropertyHeight`. Replace the catch-all `try/catch`. |
| `GetPropertyHeight` missing | — | BUG: the default height is one line, so expanded struct or class elements draw on top of the following elements. Return `EditorGUI.GetPropertyHeight(property, label, true)`. |
| `Split('[',']')[1]` | — | BUG: for nested arrays (`a.Array.data[2].b.Array.data[3]`) it takes the outer index, so inner elements are labelled with the wrong number. |
| `catch` (all) | — | Exceptions are used for flow control on every repaint. It also swallows `ExitGUIException` (for example from an object picker) and then draws the field a second time (verify the visible effect). |

## Editor/PropertyDrawers/ElementNamesDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ElementNamesDrawer | modernize | Same fixes as ElementNameDrawer: height BUG, nested-index BUG, catch-all. An index past the end of the names array should fall back without an exception. Consider merging both attributes into one drawer. |

## Editor/PropertyDrawers/ReadonlySelectableEntryDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ReadonlySelectableEntryDrawer | decide | Follows the Data triage's decision on `ReadonlySelectableEntry`. It is a plain PropertyDrawer, yet wrapped in `#if ODIN_INSPECTOR`, so non-Odin users get no drawer; remove the `#if` if kept. |
| `GUI.enabled = false … = true` | — | BUG: forces `GUI.enabled = true` afterwards, which re-enables controls when the drawer runs inside a disabled scope. Use `EditorGUI.DisabledScope`. |

## Editor/PropertyDrawers/SerializedTupleDrawer.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| SerializedTupleDrawer<T> | decide | Odin-only. If `SerializedTuple` stays, replace it with a plain PropertyDrawer (see TupleLabelsAttribute). It also stores label strings inside the data value, which is a design smell. |

## Editor/Updater/Updater.cs (+ Updater.asset)
| Member | Verdict | Reason / improvement |
|---|---|---|
| Updater | drop | Already decided. Nothing else depends on it. Only `Version.txt` and `Updater.asset` (which references its script GUID) go with it. The `Italic`, `Bold` and `ToHyperlink` string extensions lose one caller; check in the Extensions triage whether they are still used. |

## Interfaces/ICodeGenerator.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ICodeGenerator | decide | Exists only for `RuntimeCodeExecutor` (Utilities triage). Drop it together with that. If kept, return one result type instead of two `out List<string>` parameters. |

## Interfaces/IEventNotifier.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| IEventNotifier | drop | A generic `Action OnEvent` with no meaning. Its only user is SwingingLineRenderer, which should expose named events. |

## Interfaces/IFlag.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| IFlag | drop | Only CustomEventTrigger (dropped) uses it. |

## Interfaces/IInit.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| IInit<P> | drop | Unused anywhere. A one-method interface users can write themselves. |

## Shaders/Front Face Only.shader
| Member | Verdict | Reason / improvement |
|---|---|---|
| Front Face Only | decide | A URP-only sprite unlit shader with `Cull Back`. Including `Packages/com.unity.render-pipelines.universal/...` fails to import in Built-in RP and HDRP projects. If kept: wrap it in a ShaderLab `PackageRequirements { "com.unity.render-pipelines.universal" }` block (2022.2+) and put `_Color` in a `UnityPerMaterial` CBUFFER. Verify whether URP's Sprite-Unlit shaders or a Shader Graph sprite target already expose culling. |
| `_Color` instancing macros | — | `multi_compile_instancing` is commented out, so `_Color` falls back to a plain uniform outside `UnityPerMaterial`, which is not SRP Batcher compatible. That only matters for non-SpriteRenderer meshes; SpriteRenderers batch differently (verify). |

## Shaders/Sprite Shadow.shader
| Member | Verdict | Reason / improvement |
|---|---|---|
| Sprite Shadow | decide | A URP Lit sprite that casts and receives 3D shadows (a 2.5D game look). It is game-specific; if kept, add `PackageRequirements` and fix the bugs below. |
| `_LightIntensity` | — | BUG: used only in the `#else` branch for URP < 12, which is dead in Unity 6. The property has no effect. Delete the fallback branch or apply the intensity in the PBR path. |
| ShadowCaster `vert` | — | BUG: always biases with `_LightDirection`, although it declares `_CASTING_PUNCTUAL_LIGHT_SHADOW`. Spot and point shadows get the wrong bias; URP's own pass uses `_LightPosition` in that case. |
| ShadowCaster uv | — | BUG: uses raw `texcoord` while the forward pass uses `TRANSFORM_TEX`. With non-default tiling or offset the shadow cutout does not match the sprite. |
| `_NORMALMAP` keyword | — | Declared but never used (the code branches on the `_UseNormalMap` float). Pick one: the keyword saves the branch, the float saves variants. |
| missing DepthOnly/DepthNormals passes | — | The sprite is missing from the depth texture (SSAO, depth priming, soft particles); verify which URP features need it. |
| `_CLUSTER_LIGHT_LOOP` | — | Verify that this is the right keyword name for URP 17.x in 6000.6 (the Forward+ keyword was renamed). |

## Shaders/StencilReader.shader
| Member | Verdict | Reason / improvement |
|---|---|---|
| StencilReader | replace | For sprites: the built-in `SpriteMask` plus `SpriteRenderer.maskInteraction`, which works in every pipeline. For meshes in URP: the Render Objects renderer feature with a stencil override. If kept: expose `_StencilRef`, `ReadMask` and `WriteMask` (the hard-coded `Ref 1` can clash with UI Mask and with pipeline stencil bits), and port it to HLSL. |
| `CBUFFER_START(UnityPerMaterial);` | — | Trailing `;` after the macro, and UnityCG built-ins: verify that it compiles cleanly and whether it is SRP Batcher compatible. Verify that HDRP renders the untagged pass at all. |

## Shaders/StencilWriter.shader
| Member | Verdict | Reason / improvement |
|---|---|---|
| StencilWriter | replace | Pairs with StencilReader; same replacement and same notes. It also renders colour; offer a `ColorMask 0` option if it only needs to write the mask. Correctness depends on queue order (`Transparent-100` vs `Transparent`). |

## Textures/White Pixel.jpg
| Member | Verdict | Reason / improvement |
|---|---|---|
| White Pixel.jpg | replace | Referenced by no code. Built-ins: `Texture2D.whiteTexture` (runtime), a uGUI `Image` with no sprite (draws a solid colour), or the 2D "Square" sprite. |

## DOTween Ease Effects.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| DOTween Ease Effects.txt | drop | DOTween-specific reference text (an `Ease` enum with docs). Third-party; not package content. |

## NetworkCallbacksOrder.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| NetworkCallbacksOrder.txt | drop | NGO-version-specific notes, including internal methods. If wanted, move them to the docs of the project that uses NGO. |

## RuntimeInitializeOnLoadOrder.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| RuntimeInitializeOnLoadOrder.txt | decide | Move it to `Documentation~` or drop it. It is inaccurate as written: static constructors run lazily on first access, not first, and the default `RuntimeInitializeOnLoadMethod` is the same slot as `AfterSceneLoad`, not a later step. Verify against the 6000.6 docs before publishing. |

## Version.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| Version.txt | drop | Read only by Updater (dropped). `package.json` `version` is the single source of truth. |

## CustomScriptTemplates (whole tool)
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomScriptTemplates | decide | A separate editor tool with no reference to MomSesImSpcl. Choice: its own package, or drop it in favour of built-ins: project `Assets/ScriptTemplates/` templates with `#ROOTNAMESPACEBEGIN#`/`#ROOTNAMESPACEEND#`, and `ProjectWindowUtil.CreateScriptAssetFromTemplateFile`. Its unique value is folder-based namespaces and reading Rider's DotSettings exclusions. As written it cannot work from a UPM package: it rewrites its own `.cs` file and creates assets inside its own folder, and `Packages/` is read-only and outside the `Assets`-only searches. |

## CustomScriptTemplates/CustomScriptTemplates.asmdef
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomScriptTemplates.asmdef | modernize | Editor-only with no references, which is good. Set `allowUnsafeCode` to false (no `unsafe` code found) and rename to the package's naming if kept. |

## CustomScriptTemplates/Scripts/ScriptTemplates.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ScriptTemplates | modernize | If kept: use `CompilationPipeline.GetAssemblyRootNamespaceFromScriptPath` instead of parsing `.asmdef` files with regex, and `ProjectWindowUtil.CreateScriptAssetFromTemplateFile` instead of the custom `EndNameEditAction`. |
| `GetAssemblyDefinitionNamespace` (.asmref) | — | BUG: the regex yields `GUID:xxxx`, which goes to `GUIDToAssetPath` unstripped. With Unity's default "Use GUIDs" asmrefs (and with name-based ones) this never resolves, so folders under an asmref silently get the wrong namespace. |
| `GetNamespaceFromAssemblyDefinition` | — | Greedy `".+"` regex mis-parses a single-line asmdef. Use `JsonUtility.FromJson`. |
| `CSharpFile.Action` | — | A missing template throws `FileNotFoundException` from inside a UI callback; log an error instead (no silent and no crashing UI). |

## CustomScriptTemplates/Scripts/ScriptTemplatesSettings.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ScriptTemplatesSettings | modernize | If kept: a `ScriptableSingleton<T>` with `[FilePath("ProjectSettings/...", Location.ProjectFolder)]` plus a `SettingsProvider`, instead of an asset in the plugin folder found with `FindAssets`. |
| `ValidateListEntries` | — | BUG: two empty (null) list slots compare equal, and `this.templates[j].name` then throws NullReferenceException in OnValidate (add two empty elements in the inspector). |
| `CompileMenuItems` | — | BUG: generates method names from template file names unchecked. A template named `My-Template.txt` produces `CreateMy-Template()`, which breaks compilation of the whole editor assembly. Also `FindAssets(..., new[]{ "Assets" })[0]` throws when the tool lives in `Packages/`. |
| `CompileMenuItems` exception text | — | BUG: `"$\"Could not find...{REGION_NAME.Bold()}...\""` is a plain literal, so the message prints the raw placeholders. |
| `OnScriptsRecompiled` | — | Empty `catch (Exception)` hides real errors (no silent errors rule). |
| `[CallerFilePath]` paths | — | Depend on the compile-time source path. Verify the behaviour under Unity's compiler path mapping; use `PackageInfo.FindForAssembly` or `AssetDatabase` paths instead. |

## CustomScriptTemplates/Scripts/ScriptTemplatesMenuItems.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ScriptTemplatesMenuItems | replace | Self-rewritten generated code; impossible inside an immutable package. Built-in `Assets/ScriptTemplates/` files create the menu entries without codegen (verify whether new templates need an editor restart). Otherwise generate the file into the user's `Assets/`. |

## CustomScriptTemplates/Scripts/ScriptTemplatesSettingsEditor.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| ScriptTemplatesSettingsEditor | modernize | Moves into the `SettingsProvider` UI if kept. Element width uses `Screen.width - 50`; use the given `_Rect.width`. |

## CustomScriptTemplates/Scripts/Import/PackageImporter.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| PackageImporter | replace | `AssetDatabase.importPackageCompleted` fires only for `.unitypackage` imports, never for a UPM install, so the settings asset is never created from UPM. Replace with a `ScriptableSingleton` created lazily on first access, with default templates read from the package path. |

## CustomScriptTemplates/Scripts/Extensions/CustomScriptTemplateExtensions.cs
| Member | Verdict | Reason / improvement |
|---|---|---|
| CustomScriptTemplateExtensions | modernize | `ExtractBetween` builds three `Regex` objects per call to parse JSON. Replace those callers with `JsonUtility` and delete it. `IsEmptyOrWhitespace` duplicates `string.IsNullOrWhiteSpace`, except that it ignores tabs. |

## CustomScriptTemplates/Templates/Resources/*.txt and Scripts/Import/DefaultTemplates/*.txt
| Member | Verdict | Reason / improvement |
|---|---|---|
| templates | modernize | The 6 default templates exist twice (DefaultTemplates and Templates/Resources); keep one copy. |
| `Templates/Resources/` | — | BUG: editor-only templates live in a `Resources` folder outside any `Editor` folder, so every player build ships them as TextAssets. Move them out of `Resources`. |

## CustomScriptTemplates/Settings.asset
| Member | Verdict | Reason / improvement |
|---|---|---|
| Settings.asset | drop | Per-project user state committed into the tool's folder. It becomes `ProjectSettings/` data via `ScriptableSingleton` if the tool is kept. |

## CustomScriptTemplates/Readme.html + Images/
| Member | Verdict | Reason / improvement |
|---|---|---|
| Readme.html + Images | modernize | If kept: convert to `Documentation~/` Markdown (UPM convention). The PNGs then stop being imported as project textures. |

---

**Summary** (file- and type-level verdicts, 64 rows): keep 3 · modernize 22 · replace 7 · drop 19 · decide 13 (the asmdef GUID rows are counted inside their asmdef's verdict). 23 BUG findings.

Top 5 most valuable improvements:
1. Remove the third-party and hand-set define coupling. Drop the ACTk, FMOD, Rewired, UniTask and Netcode asmdef references and the `TMP`/`DOTWEEN`/`ODIN_INSPECTOR` gates; use `versionDefines` for Unity packages. This also fixes the compile BUG where Letterbox uses the Odin-only `TupleLabelsAttribute`.
2. Fix the general property drawers, the most reusable part of this slice. ElementName(s): add `GetPropertyHeight` (overlap BUG), use the last path index (nested-array BUG), remove the exception-driven catch-all. AsEnum: `longValue`/`ulongValue`, `[Flags]` support, mixed values, no `dynamic`, no throw. ReadonlySelectableEntry: use `DisabledScope`.
3. Strip editor-only and development components at build time (`EditorOnly` tag, `HideFlags.DontSaveInBuild` (verify), `IProcessSceneWithReport`) instead of a runtime `Destroy` in Awake. Merge the Position and Rotation viewers into one stateless `TransformViewer` using `RequiresConstantRepaint`, which removes stale serialized values in scene files.
4. Make the shaders safe for a pipeline-agnostic package. Add `PackageRequirements` to the URP shaders, fix the Sprite Shadow BUGs (dead `_LightIntensity`, punctual shadow bias, shadow UV tiling), and replace the stencil pair with `SpriteMask`.
5. FPS: `TMP_Text.SetText("{0}", fps)` only when the value changes. That removes a per-frame string allocation and TMP mesh rebuild; the cost is one int compare per frame.

Not checked here: other triages' types I only touched (FPSCounter, InterfaceReference, SerializedTuple, ReadonlySelectableEntry, RuntimeCodeExecutor, Extensions). No code was compiled or run, so every "verify" item is unconfirmed.
