# Changelog

## [Unreleased]

### Added

- `LayerMaskExtensions.Contains(int)`: whether a layer index is in a `LayerMask`; `false` for a layer outside `0` to `31`.

## [5.0.0] - 2026-12-06

v5 is a breaking rebuild. [MIGRATION.md](MIGRATION.md) lists every removed, renamed and changed API, with the upgrade steps in its *Summary*.

### Changed

- The library is now the UPM package `com.momsesimspcl.utilities`, installed from its git URL instead of a `.unitypackage`. It requires Unity 6000.6 or newer and only `com.unity.mathematics`.
- The main assemblies are `MomSesImSpcl.Utilities` and `MomSesImSpcl.Utilities.Editor`, with the namespaces of the same names.
- Hand-set scripting defines are gone, except `FMOD` for a folder install of FMOD. Code for optional Unity packages compiles when the package is installed.
- Each area was reviewed and modernized: helpers the platform already has were removed, and names, signatures and behaviour were cleaned up. Many bugs were fixed along the way.

### Added

- `MomSesImSpcl.Utilities.Netcode`: Netcode for GameObjects 2.11.0+ integration (`RpcTarget.NotServerAndSender`).
- `MomSesImSpcl.Utilities.FMOD`: FMOD for Unity 2.03+ integration (`EventReference.PlayOneShot` with parameters, `BankReference`). FMOD installed as a folder in `Assets` needs the `FMOD` scripting define.
- `[AsEnum]` works on Anti-Cheat Toolkit's ObscuredXxx integer fields.
- Tests for the runtime, editor and integration code.

### Removed

- Wrappers around third-party plugins that were not brought back (DOTween, Rewired, Steamworks.NET, UniTask, ZLinq and others). MIGRATION.md names what to use instead.
