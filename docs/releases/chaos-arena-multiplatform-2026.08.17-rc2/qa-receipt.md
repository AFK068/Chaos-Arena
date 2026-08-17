# Chaos Arena multiplatform RC2 QA receipt

Artifact source commit: `74203a047782b87f3f3ce497730579769df1488f`

## Automated and build evidence

| Check | Result |
|---|---|
| Project-owned EditMode suite | VERIFIED PASS — 155/155, 0 failed, Unity `6000.3.1f1` |
| Neutral build | VERIFIED Succeeded — 28,410,021 bytes, 0 errors, 2 warnings |
| Playgama build | VERIFIED Succeeded — 28,736,802 bytes, 0 errors, 62 warnings |
| GamePix build | VERIFIED official Plugin 6.3 `Build Finished, Result: Success`; GPX created |
| GameMonetize build | VERIFIED Succeeded — 29,902,097 bytes, 0 errors, 85 warnings |
| CrazyGames build | VERIFIED Succeeded — SDK `5.31.0`, Custom Build `1.4.0`, mobile variants on, 867.652157 s |
| ZIP integrity | VERIFIED PASS for neutral, CrazyGames, Playgama and GameMonetize |
| GPX copy | VERIFIED byte-identical SHA-256 to official builder output |

The complete all-package EditMode discovery contains third-party Unity-MCP test
assemblies; the bounded project assembly `ChaosArena.YandexPlatform.Tests` is the
release regression authority for this wave.

## Desktop browser matrix

Browser: Codex in-app Chromium/WebKit renderer, WebGL 2.0. Local server supplied
correct Brotli `Content-Encoding`, MIME, no-store and cross-origin isolation
headers. No physical mobile device was used.

| Profile | Local result | Console/result notes |
|---|---|---|
| Neutral | VERIFIED PASS | Responsive 422x238 canvas at 422x237 viewport, no scroll; main menu, New Run/tutorial, pause and resume visible; 0 browser errors, 0 browser warnings, 0 Unity exceptions after interaction. |
| Playgama | VERIFIED PASS for local startup | Bridge `2.0.0` initialized; responsive main menu; 0 errors, 1 Unity persistentDataPath deprecation warning. Real destination SDKs/ads/storage remain UNKNOWN. |
| GamePix raw build | VERIFIED PASS for local startup | Responsive main menu; 0 browser errors/warnings/exceptions. Expected host marker: `Do not forget to call gpx()->sys->main(...)`. The packaged GPX still requires GamePix-host QA. |
| GameMonetize | VERIFIED PASS for local unconfigured startup | Responsive main menu; 0 errors/exceptions. One expected warning states `LOCAL_UNCONFIGURED_NOT_UPLOADABLE; SDK traffic is disabled.` |
| CrazyGames | UNKNOWN local runtime smoke | Local server delivered all first-party HTML/CSS/data/framework/wasm files, but browser control timed out while the official runtime waited/initialized. The adapter loads external `https://sdk.crazygames.com/crazygames-sdk-v3.js`; host-side QA is required. Build success remains VERIFIED. |

Known cross-profile Unity log messages on successful startup:

- two hidden SRP shaders are reported unsupported by the local WebGL renderer;
- nine early `Trying to get length of sound which is not loaded yet` messages;
- no reproduced visual/audio failure was observed in the bounded smoke.

## Load and memory evidence

- VERIFIED — neutral static local boot payload is 28,410,021 bytes. Archive size,
  decoded sizes and runtime memory are kept separate in the manifest.
- VERIFIED — cold-origin local server received HTML, loader, framework, wasm and
  data requests within the same one-second server timestamp bucket.
- VERIFIED — Unity console interval from first engine log to data-cache-stored
  message was 313 ms on this local run.
- UNKNOWN — exact navigation-to-first-frame time was not instrumented; the local
  loopback result is not a hosted CDN benchmark.
- UNKNOWN — runtime heap high-water mark. Loader/configured maximum memory is a
  ceiling, not measured runtime use.

## Future acceptance criteria

1. Rebuild from the exact source tag with no manual archive patching; compare
   archive bytes, unpacked bytes, individual WebGL files and SHA-256.
2. Measure hosted cold navigation-to-first-frame and repeat warm-cache timing on
   desktop and supported mobile browsers.
3. Capture runtime memory/heap high-water mark separately from transfer and
   decoded file size.
4. Require clean browser console review plus main menu, gameplay, pause/resume,
   language, save and natural-break interstitial smoke on each actual host.
5. Run visual and audio regression checks after any font, texture, audio or
   shader optimization.
6. Do not call the release accepted until the relevant platform records an
   upload/verification/moderation result under a separate OWNER GO.
