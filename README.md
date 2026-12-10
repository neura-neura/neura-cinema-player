# Neura Cinema Player

A portable **VRChat Windows PC video player prefab with synchronized bilingual subtitles**. Drop it into another world without rebuilding or manually wiring its UI. The screen, USharpVideo controls, subtitle controls, regional fonts and desktop overlay are all inside one root prefab.

**[Download the installable Unity package](https://github.com/neura-neura/neura-cinema-player/releases/latest)** · **[Complete room + player](https://github.com/neura-neura/neura-cinema-world)**

## Install in your world

1. Open your VRChat Worlds project (tested with **Unity2022.3.22f1 / Worlds SDK3.10.6**).
2. Import `NeuraCinemaPlayer-1.1.0.unitypackage` from Releases, keeping its dependencies selected.
3. Choose **Tools > Neura Cinema > Add Player to Current Scene**. Move the selected root where you want the screen.
4. Choose **Tools > Neura Cinema > Validate Player Setup**, then build/test with the VRChat SDK.

That is the Unity integration. Your world descriptor, spawn, lighting and upload identity stay in your own scene. The player package does not include the example room. [Full installation notes](Documentation/INSTALL.md) cover EventSystem, existing USharpVideo installs and placement.

For a standalone development project, extract `NeuraCinemaPlayer-1.1.0-project.zip`, restore the pinned SDK dependencies with the official Package Resolver, and open `Assets/NeuraCinema/Demo/PlayerDemo.unity`.

## Included features

- Shared video URL, play/pause/seek and lock permissions through USharpVideo.
- Native Topaz Chat RTSPT/RTSP/RTSPU playback routing: paste a viewer URL and AVPro is selected automatically. No extra Topaz Player prefab is required.
- Text subtitles prepared from SRT, ASS/SSA and VTT; multiline bilingual cues and overlapping dialogue.
- Shared subtitle URL, visibility, offset and regional glyph selection; local hide option.
- Embedded **Noto Sans CJK Regular** JP/SC/TC, including Latin accents, with matching caption materials.
- White bottom-centred captions, black outline and soft shadow, without an opaque subtitle box.
- **F11** desktop cinema overlay with subtitles; **Esc** exits. No forced overlay in VR.
- Portable prefab, installer menu and scene validation.
- Optional Python subtitle converter and synthetic bilingual examples.

![Editor preview with Spanish and Chinese test subtitles](Documentation/player-preview.png)

## Topaz Chat live streams

Paste `rtspt://topaz.chat/live/YOUR_PLAYBACK_KEY` into the existing **Video URL** field. Start the broadcast first. The player automatically selects its native AVPro backend; the same room screen, audio controls and F11 desktop view are used. To reconnect, use **Reload** (local reconnect). A later file URL restores the standard Video backend.

Use the playback URL, not the OBS `rtmp://topaz.chat/live` publishing address. Live streams have no DVR pause/seek or guaranteed frame-accurate synchronization between viewers. External timed subtitle files are suspended while live; burn bilingual subtitles into your outgoing OBS video if needed. They become available again when you return to a file.

[Topaz setup and test checklist](Documentation/TOPAZ.md). Windows VRChat playback needs a real-client test; this Mac can verify routing and Udon behavior but cannot decode a live AVPro stream.

## Media and limits

The Unity player does not host or upload videos. Every viewer needs a reachable media URL and a prepared subtitle JSON URL. Your existing Neura Cinema service can provide these, or you can use your own host. [Media preparation](Documentation/MEDIA.md) explains the format and optional converter. No personal server address or tunnel account is baked in.

ASS is converted to plain timed text: karaoke, drawing commands, embedded fonts and original ASS styling are not reproduced. Auto glyph selection cannot distinguish Han-only Japanese from Chinese; select Japanese manually when needed. Fonts cover Noto's supported glyphs, not all Unicode. Use one active player per scene. Windows PC / Built-in pipeline is the tested target; Quest, mobile and other render pipelines are not claimed as supported.

Editor/ClientSim checks are documented in [Validation](Documentation/VALIDATION.md). A two-person test in actual Windows VRChat is still required before relying on network synchronization for an event. Editor verification is not a replacement for that client test.

## Source, releases and licensing

`Assets`, `Packages` and `ProjectSettings` form a Unity project. Generated caches, SDK binaries, credentials and personal media are excluded. Releases provide `.unitypackage` installers and full source-project ZIPs. Use the project ZIP when you want a complete editable project; use the player package when adding it to your own world.

Original Neura Cinema additions: [MIT](LICENSE). USharpVideo, Noto fonts, Unity resources and VRChat tooling retain their own notices: [Third-party notices](THIRD_PARTY_NOTICES.md).

See [Controls](Documentation/CONTROLS.md) and [Installation](Documentation/INSTALL.md).
