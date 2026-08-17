# Chaos Arena platform follow-up receipt — 2026-08-17

## Scope and source

- VERIFIED: local-only follow-up on branch `codex/chaos-multiplatform-release`.
- VERIFIED: parent source state before this follow-up was
  `6b44d18ba113d7e786dc22ef70d067238aacf2e9`.
- VERIFIED: Unity `6000.3.1f1`.
- VERIFIED: the immutable RC2 packet was not rebuilt or edited. This receipt
  is not a new release packet and does not make any artifact upload-ready.
- VERIFIED: the first foreign localization wave remains exactly `en`, `ru`,
  and `tr`; manual selection remains persisted and overrides auto selection.

## Changes

- VERIFIED: `ChaosMultiplatformBuild` enables WebGL Decompression Fallback
  only when the exact profile is `playgama`. Every other profile evaluates to
  `false`, so configuring another profile resets the setting.
- VERIFIED: GameMonetize's imported SDK source exposes no locale/language API.
  Both configured and `LOCAL_UNCONFIGURED_NOT_UPLOADABLE` startup paths now
  resolve `Application.systemLanguage` through the shared
  `LocalizationLanguagePolicy`: Russian/Belarusian/Ukrainian -> `ru`, Turkish
  -> `tr`, and every other or unknown language -> `en`.
- VERIFIED: no gameplay, advertising, analytics, rewarded, banner, save, or
  platform capability contract was changed.

## Deterministic evidence

- VERIFIED PASS: project-owned EditMode suite under the existing neutral
  source profile: `163/163`, failed `0`, skipped `0`.
  Result: `/private/tmp/chaos-arena-followup-editmode.xml`.
- VERIFIED PASS: `playgama` configuration compiled and serialized
  `webGLDecompressionFallback: 1`.
- VERIFIED PASS: immediately configuring `neutral` compiled the Playgama
  source profile and serialized `webGLDecompressionFallback: 0`, proving the
  setting is reset rather than leaked.
- VERIFIED PASS: project-owned EditMode suite after configuring the
  `CHAOS_PLATFORM_GAMEMONETIZE` source profile: `163/163`, failed `0`, skipped
  `0`. Result:
  `/private/tmp/chaos-arena-followup-gamemonetize-editmode.xml`.
- VERIFIED: deterministic source contracts require the exact Playgama-only
  predicate, forbid unconditional fallback, require shared GameMonetize system
  locale resolution, and forbid the former forced-English initialization.
- VERIFIED: temporary Unity changes to tracked `ProjectSettings` and the TMP
  fallback asset were restored after the proof runs.

## Final rebuild gates

No final release ID, source tag, or artifact rebuild is created in this
follow-up. A new exact-source full rebuild needs owner-provided live record and
configuration evidence:

- OWNER GATE — CrazyGames: created game record/project configuration for the
  Basic profile, plus a fresh canonical SDK artifact/version recheck before
  the upload-ready rebuild and hosted SDK QA afterward.
- OWNER GATE — Playgama: created project/record configuration and the exact
  enabled compatible-destination matrix. The former Decompression Fallback
  source gate is resolved by this follow-up.
- OWNER GATE — GamePix: created game record/platform configuration with
  `Allow Distribution=on`; host processing/acceptance remains separate QA.
- OWNER GATE — GameMonetize: exact production Game ID supplied through the
  build-time `Assets/Resources/Platform/GameMonetizeGameId.txt` configuration.
  Until then its artifact remains `LOCAL_UNCONFIGURED_NOT_UPLOADABLE`.
- OWNER GATE — assign the new release ID/tag, then rebuild all variants from
  one exact commit and regenerate manifest, checksums, size evidence, browser
  QA, and platform-host QA. Upload, preview, Verify/Activation, submission,
  publication, push, and tag publication remain separately forbidden.

## Remaining unknowns

- UNKNOWN: live hosted behavior and acceptance for the future configured
  artifacts; local compilation and tests are not platform acceptance.
- UNKNOWN: final artifact bytes, hashes, cold-load timing, and runtime memory
  until the ID/config-driven full rebuild is performed.
