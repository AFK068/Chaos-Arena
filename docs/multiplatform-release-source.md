# Chaos Arena multiplatform source profile

Release ID: `chaos-arena-multiplatform-2026.08.17-rc2`

Local tag: `chaos-arena-multiplatform-2026.08.17-rc2-source`

This source supersedes the local RC1 candidate after browser QA found that the
Unity Minimal template kept a fixed `960x600` desktop canvas. RC1 and its local
tag remain immutable; RC2 uses a neutral responsive template for NeutralWebGL,
GamePix and GameMonetize.

The release manifest resolves the exact commit behind this tag. The tag and
commit are prepared locally only; publishing either one requires a separate
OWNER GO. Platform archives are release assets and must not be committed to
ordinary Git history.

Chaos Arena remains one game in one private repository; all platform profiles
share this source line. The RC2 tag and closed release assets are prepared
locally for a private GitHub Release or equivalent private artifact storage,
but publication requires a separate OWNER GO.

## Integration pins

| Profile | Official source | Exact local baseline |
|---|---|---|
| CrazyGames | `https://sdk.crazygames.com/UnityCrazySDK.unitypackage` | SHA-256 `e853a69684ccb270d972f018d54d25798c9b7f35129c8bf7542d935002e13900`; runtime `5.31.0`; three cache-independent downloads matched. The public changelog announces `5.32.0`. The canonical package's bundled changelog ends at Custom Build `1.3.0`, while its build-report source constant and generated report identify Custom Build `1.4.0`. Vendor constants are not patched; recheck before an upload-ready build. |
| Playgama | `https://github.com/playgama/bridge-unity.git#v2.0.0` | Package `2.0.0`, commit/fingerprint `fa34e39fcde5100ccc7f8d963adea543f536d515`; embedded for reproducible Unity resolution. |
| GamePix | `https://integration.gamepix.com/sdk/plugins/unity/6.3/gamepix-unity%5B2023.2-6000.4%5D-plugin-6.3.zip` | Plugin `6.3` for Unity `2023.2-6000.4`; SHA-256 `ea8af522c516cf1d2ed505c5018cb6e3a7ded847ff2c10080859ebcc6ab1d0a8`. |
| GameMonetize | `https://github.com/GameMonetize-com/game-monetize-sdk`; package URL `https://drive.usercontent.google.com/download?id=1bUobjZohH6CusVFwnHmNbYeZJiIjLMai&export=download&confirm=t` | Repository commit `5b1c13f897c117bee3913d4ef2efa12c39859aa1`; package retrieved `2026-08-16`; SHA-256 `a8ce9140cd6bbe8abae10e3eda89569ddc25aa32e6c6d90c85c81f8d35c54211`. No public semver. |

## Release policy

- Playgama targets its portal plus all technically compatible partner destinations.
- GamePix uses `Allow Distribution=on`; the field is platform configuration, not source code.
- GameMonetize network distribution is accepted, but the local artifact remains
  `LOCAL_UNCONFIGURED_NOT_UPLOADABLE` until an owner-approved Game ID exists.
- Known direct/network overlaps are recorded in the release manifest and do not
  block local artifacts. Destination-specific builds are made only for a proven
  technical incompatibility.
- CrazyGames is a Basic profile: interstitial, rewarded and banner calls are off.
- Rewarded and persistent banners are off in all four profiles in this wave.
- No analytics, auth, leaderboards, IAP, social features or outbound links are added.

## Build contract

`ChaosMultiplatformBuild` selects mutually exclusive SDK defines and applies the
release WebGL settings: Brotli, no decompression fallback, data caching on,
debug symbols off, explicitly-thrown exceptions only, engine stripping on and
managed stripping `Low`. The default checked-in profile remains Yandex; foreign
profiles are deterministic build-time transformations and never modify the
frozen submitted Yandex artifact or Console.

Generated output under `Builds/`, Unity cache/log folders and exact ZIP/GPX
artifacts are intentionally excluded from Git. The closed release packet holds
the immutable archives, checksums, QA receipt and size evidence.
