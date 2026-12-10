# Validation and known limits

Release1.0.1 uses Unity2022.3.22f1, VRChat Worlds SDK3.10.6 and TextMeshPro3.0.6.

## Checks performed for this distribution

- Ran100 ClientSim assertions on the imported English player using a synthetic MP4 and a Spanish/Chinese track, including actual SDK raycast/pointer clicks, pause, offset, hide/retry, fullscreen and regional glyph selection.
- Imported and compiled both Unity projects and compiled their UdonSharp programs.
- Extracted the existing integrated player using Unity Editor APIs; included inactive cinema overlay children.
- Checked every serialized object reference in the player prefab: no external scene object reference and no missing script.
- Checked player, subtitle input, world/fullscreen caption arrays, embedded fonts, UIShape/collider/raycaster and button callback wiring.
- Created a clean world scene with the installer; ran it twice and confirmed one player and one EventSystem.
- Verified no published owner's blueprint ID or private subtitle URL remains.
- Verified the JP/SC/TC font stacks resolve Latin accents, Chinese and Japanese samples.
- Moved/scaled the root and checked that video and subtitle references remain inside it.
- Built the integrated world successfully through the VRChat SDK for Windows PC (41,248,228-byte asset bundle).
- Exported installable .unitypackage artifacts and source project archives; inspected package contents, filenames and checksums.
- Ran the optional converter on synthetic bilingual subtitle samples.
- Scanned public source for the original server hostname/IP, media capability URLs, credentials and local paths.

The originating world previously passed100 ClientSim assertions with real video and139 timed captions, plus226 font/layout checks. Those checks are historical evidence for the shared runtime; they are not presented as a new two-client test of these source distributions.

## Required real-client checks

This Mac does not run the Windows VRChat client. Test in a private instance with two Windows viewers: load a compatible MP4 and prepared track, pause/resume/seek, change track/offset/glyph variant, toggle permissions, join late, and check local F11/Esc. Do not assume ClientSim reproduces network behavior or every codec/provider. No Quest/mobile claim is made. Camera framing in documentation is an Editor render with synthetic bilingual text, not a screenshot of two live clients.

The public player has no world descriptor or upload identity. Its optional demo scene includes a fresh descriptor; the world project has its own detached descriptor. Video delivery, HTTPS and storage are separate services.

## Native stream update (1.1.0, 2026-12-10)

Native RTSP/RTSPT/RTSPU routing and Topaz host recognition were verified in the Udon VM through the existing URL input. The exact playback URL and transport are preserved. Confirmed live mode before decoder readiness, native AVPro selection, synchronized mode/auto-selection state, rejection of the OBS publishing endpoint, automatic return to file mode, restored caption status and manual AVPro for other sources. The test targets an offline loopback RTSP endpoint and does not claim successful Topaz decoding on macOS. See TOPAZ-TESTS.txt. The owner will test live playback in Windows VRChat. No private Topaz URL is bundled.

The updated integrated world also passed the VRChat SDK Windows PC asset-bundle build (41,251,064 bytes). The1.1.0 player unitypackage was reimported and the clean-scene installer/reference checks passed.
