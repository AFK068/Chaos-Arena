# Chaos Arena multiplatform RC2 manifest

Release ID: `chaos-arena-multiplatform-2026.08.17-rc2`

## Source provenance

- VERIFIED — owner baseline: `78a360385ce1af6b3e8bc5728dde6692d18bbb32`.
- VERIFIED — artifact source commit: `74203a047782b87f3f3ce497730579769df1488f`.
- VERIFIED — local annotated source tag:
  `chaos-arena-multiplatform-2026.08.17-rc2-source`.
- VERIFIED — Unity: `6000.3.1f1`; branch:
  `codex/chaos-multiplatform-release`.
- VERIFIED — RC1 remains intact and is superseded only because responsive browser
  QA found a fixed `960x600` neutral canvas.
- UNKNOWN — the exact submitted Yandex commit remains unproven. The frozen Yandex
  artifact, draft and Console were not read, rebuilt, overwritten or changed.
- VERIFIED — all commits, tags and release assets remain local. Nothing was
  pushed, uploaded, verified, activated, submitted or published.

## Immutable artifacts

All byte counts are decimal bytes. `Archive unpacked` is the sum recorded by
`unzip -l`; it is not runtime memory. `Local boot candidate` counts local files
needed by the generated page and is not a hosted-platform network measurement.

| Profile | Artifact | Archive bytes | Archive unpacked | Regular files | Local boot candidate | SHA-256 | State |
|---|---|---:|---:|---:|---:|---|---|
| NeutralWebGL | `neutral/game.zip` | 28,183,528 | 28,410,021 | 5 | 28,410,021 | `d4285e1d14517dfd8a31ec8f2a8a16d3cf4c7e235675106909d46f0b364260ab` | VERIFIED local candidate |
| CrazyGames Basic | `crazygames/game.zip` | 67,087,546 | 67,347,942 | 21 | 29,344,303 first-party upper bound; external SDK bytes UNKNOWN | `6952707dfdda8cc4c4854a4afaf294386d376af15dc941ec3c5300995c53a463` | VERIFIED build; not uploaded |
| Playgama | `playgama/game.zip` | 28,278,364 | 28,736,802 | 8 | 28,736,802 local upper bound; destination SDK bytes UNKNOWN | `fe616d340b6306a7c6029f747164dfd5dfd82fb832d23295dfaf0fefedfb0858` | VERIFIED build; not uploaded |
| GamePix | `gamepix/game.gpx` | 38,860,651 | 182,734,325 in one inner GPX payload | 1 outer payload | 155,647,155 raw local page; hosted bytes UNKNOWN | `ffd2a5d206d4f39a6fb83b96d2555fb24f32ae5792830e908b887bef145b0ca8` | VERIFIED official GPX; not uploaded |
| GameMonetize | `gamemonetize/game.zip` | 29,789,870 | 29,902,097 | 5 | 29,902,097 | `9a00b87c8f8391655aa464b7493b7208211087a2089563fcdd79e88eb8088eaa` | VERIFIED `LOCAL_UNCONFIGURED_NOT_UPLOADABLE` |

ZIP integrity checks passed for all four ZIP files. The copied GamePix GPX hash
matches the official builder output byte-for-byte.

## SDK provenance

| Adapter | Provenance | Verified deviation |
|---|---|---|
| CrazyGames | canonical `https://sdk.crazygames.com/UnityCrazySDK.unitypackage`; SHA-256 `e853a69684ccb270d972f018d54d25798c9b7f35129c8bf7542d935002e13900` | Public changelog announces `5.32.0`, but three cache-independent canonical downloads, runtime constant and final report are `5.31.0`. Bundled changelog ends at Custom Build `1.3.0`; source constant and report are `1.4.0`. Vendor code was not patched; recheck before upload-ready use. |
| Playgama | Bridge `2.0.0`; commit/fingerprint `fa34e39fcde5100ccc7f8d963adea543f536d515` | None observed. |
| GamePix | official Plugin `6.3` for Unity `2023.2-6000.4`; SHA-256 `ea8af522c516cf1d2ed505c5018cb6e3a7ded847ff2c10080859ebcc6ab1d0a8` | Vendor safe mode intentionally emits an uncompressed raw build with external symbols before GPX packaging. |
| GameMonetize | official repo commit `5b1c13f897c117bee3913d4ef2efa12c39859aa1`; package retrieved `2026-08-16`; SHA-256 `a8ce9140cd6bbe8abae10e3eda89569ddc25aa32e6c6d90c85c81f8d35c54211` | No semver and no production Game ID. SDK traffic remains disabled. |

## Capability and distribution contract

| Profile | Lifecycle/audio/pause | Ads | Save | Language | Distribution |
|---|---|---|---|---|---|
| Neutral | fail-open local lifecycle | off | local repository only | system, English fallback | neutral host candidate |
| CrazyGames Basic | SDK gameplay start/stop | interstitial/rewarded/banner off | Crazy Data guest document | SDK locale, English fallback | direct CrazyGames |
| Playgama | Bridge audio/pause/lifecycle | run-end interstitial, 60 s minimum; rewarded/banner off | Bridge storage | Bridge language, English fallback | Portal plus technically compatible partner destinations |
| GamePix | fail-open adapter | run-end interstitial; rewarded/banner off | local repository only | GamePix/system language, English fallback | `Allow Distribution=on` is an owner-controlled portal setting |
| GameMonetize | adapter remains unconfigured | no SDK traffic; all ads off locally | local repository only | English fallback | network distribution allowed only after owner-approved configuration |

- VERIFIED — no analytics, auth, leaderboards, IAP, social features or outbound
  gameplay links were added.
- VERIFIED — known Playgama/GamePix/GameMonetize network overlap with direct
  releases is accepted and non-blocking. No destination-specific artifact was
  created because no technical incompatibility was proven.
- VERIFIED — one game remains one private-repository source line; all platform
  profiles derive from the same source tag.
- UNKNOWN — private GitHub remote visibility, recovery access and release-asset
  publication have not been verified; all require a separate OWNER GO.

## SIZE

### Compression and decoded payloads

| Profile/file | Transfer or package bytes | Decoded bytes |
|---|---:|---:|
| Neutral `.data.br` | 20,388,322 | 31,146,118 |
| Neutral `.framework.js.br` | 76,453 | 439,145 |
| Neutral `.wasm.br` | 7,914,811 | 36,637,457 |
| Playgama `.data.br` | 20,416,225 | 31,180,076 |
| Playgama `.framework.js.br` | 78,410 | 455,144 |
| Playgama `.wasm.br` | 7,914,551 | 36,673,128 |
| GameMonetize `.data.br` | 20,398,130 | 31,116,232 |
| GameMonetize `.framework.js.br` | 84,508 | 420,491 |
| GameMonetize `.wasm.br` | 9,389,004 | 38,031,411 |

CrazyGames' official report records base DXT `.data.br` 20,429,270,
`.framework.js.br` 83,790, loader 27,221 and base `.wasm.br` 8,784,428.
It also records an ASTC data variant and 512/1024 MiB wasm variants, which
explain why the upload archive is much larger than initial first-party load.

GamePix vendor output is deliberately different: raw core data/framework/loader/
wasm is 155,643,661 bytes, raw build tree excluding outer GPX is 182,733,923
bytes across 12 files, and official outer GPX is 38,860,651 bytes. Its captured
settings show compression disabled, data caching off, external symbols, managed
stripping High, safe-mode exceptions, initial memory 128 MiB and maximum memory
2 GiB. These are vendor defaults, not a measured 2 GiB runtime footprint.

### Largest contributors and optimization decisions

- VERIFIED — final neutral build report: Textures 95.1 MiB (88.6% of user
  assets), Sounds 8.6 MiB (8.0%), Shaders 881.3 KiB, Total User Assets
  107.4 MiB, complete compressed build 27.1 MiB.
- VERIFIED — largest uncompressed contributors include `BoldPixels Font.asset`
  16.0 MiB, `Door12.png` 6.4 MiB, `Door11.png` 6.4 MiB, `Sum2.png` 4.0 MiB,
  `Press Start 2P Font.asset` 4.0 MiB and `Coins Gems Chests.png` 3.6 MiB.
- VERIFIED — low-risk A/B moving BoldPixels out of `Resources` reduced decoded
  data by 122,390 bytes but increased Brotli data by 5,189 bytes. It was rejected
  and reverted; no quality/import settings were degraded.
- P0 safe future experiment — A/B the 2.7 MiB uncompressed built-in Unity splash
  only after confirming licensing/branding policy; compare compressed bytes and
  startup visuals before keeping it. Expected compressed saving UNKNOWN.
- P0 safe future experiment — trace reference chains for the two door textures,
  duplicate fonts and SDK resources per profile; remove nothing without scene/
  Resources evidence. Expected saving UNKNOWN.
- P1 quality-risk experiment — font-atlas subsetting, texture max-size/compression
  and audio quality/streaming A/B. Risks: glyph loss, sprite blur/banding, audio
  artifacts, higher decode CPU and mobile instability. Expected saving UNKNOWN.
- P2 structural experiment — split later scenes/audio with Addressables or
  bundles only if hosted cold-load data justifies extra requests, caching and
  failure modes. Expected saving UNKNOWN.

### Budgets

- VERIFIED — CrazyGames first-party boot candidate is below the documented
  50 MB hard initial limit and total local artifact content is below 250 MB; it
  is above the 20 MB mobile recommendation. External SDK bytes remain UNKNOWN.
- VERIFIED — Playgama ZIP is below the documented 300 MB limit.
- UNKNOWN — current official numerical GamePix and GameMonetize limits were not
  established by the local evidence, so 28-39 MB is not declared a platform
  problem.
- INFERENCE — practical internal budgets for the next wave: Neutral <=30 MB ZIP;
  Playgama/GameMonetize <=35 MB ZIP; CrazyGames <=50 MB first-party boot and
  <=75 MB multi-variant ZIP; GamePix <=45 MB outer GPX. RC2 meets these budgets.

## Owner gates and UNKNOWN

- OWNER GO — create/change platform records, IDs, credentials, Terms, KYC,
  payout or destination settings.
- OWNER GO — upload, Verify, Activation, submission, moderation or publication.
- OWNER GO — push commits, publish either local tag, create a GitHub Release or
  upload exact ZIP/GPX assets to private storage.
- OWNER GO — merge/rebase/push the implementation branch.
- UNKNOWN — physical mobile-device QA, real provider ad lifecycle, save behavior
  against production storage, portal-side language/device detection and platform
  acceptance.
- UNKNOWN — exact hosted cold first-frame time, CDN compression/caching and
  runtime memory. Local byte counts and browser smoke are not substitutes.
