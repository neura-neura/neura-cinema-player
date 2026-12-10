# Topaz Chat native streams (1.1.0)

## View in Neura Cinema

1. Start your stream in OBS or TopazChat Streamer.
2. In the world, paste the viewer URL `rtspt://topaz.chat/live/YOUR_PLAYBACK_KEY` into **Video URL** and submit it. Do not paste the OBS publishing endpoint.
3. AVPro is selected automatically. The input is preserved exactly: RTSPT requests TCP; RTSP/RTSPU keep their original transport.
4. Use the existing volume, local Reload and F11 cinema controls. With a blank screen or stale audio after restarting OBS, press Reload. Check VRChat's video URL settings if blocked.
5. Loading a file after an automatically selected native stream restores Unity Video. Manually selected AVPro remains available for other URL types.

The runtime uses VRChat's built-in VRCAVProVideoPlayer already included by USharpVideo. No separate TopazChat Player download, account, runtime package, new server or relay is introduced. The video stream travels from Topaz to each viewer, not through the original user's temporary media server.

## Live timing and subtitles

The stream has no shared file timeline. A zero or finite placeholder duration from the decoder must not trigger file-style seeking, automatic end-of-playlist handling or time correction. The URL and AVPro selection are shared through USharpVideo's synchronized state. This does not promise identical network/decode latency across viewers. Live pause acts as stop/reconnect through the existing USharpVideo stream controls, not DVR. Reload is local.

External SRT/ASS/VTT tracks rely on a video clock and are suspended while native live playback is selected, to avoid stale file captions or false synchronization. The panel says so. Send subtitles as part of the outgoing video (e.g. an OBS caption overlay) when broadcasting; they travel with the picture. Returning to a file restores timed-text rendering with the existing shared subtitle offset.

## OBS guidance from Topaz's maintainer

The official player listing uses `rtspt://topaz.chat/live/StreamKey` for playback and `rtmp://topaz.chat/live` for publishing. It recommends video at or below2Mbps, audio at or below320kbps, and warns that a combined stream above3Mbps is disconnected. The listing describes video delivery as experimental. Follow the current service documentation rather than treating these values as a guarantee. Do not put a real playback/publishing key in source code, prefabs or public issues.

## What is and is not tested

Automated checks cover the RTSP scheme classifier, genuine Topaz host versus lookalikes, native AVPro component availability, synchronized mode state, existing URL input dispatch, automatic return to file mode, rejection of the Topaz publishing endpoint, and the visible live-caption limitation. Udon compilation and Windows SDK asset-bundle build are checked separately.

AVPro RTSP decoding cannot be validated on this Mac. The owner will test the actual Topaz URL in Windows VRChat. The stream may be stopped/reconfigured during that test. No private stream key is included in this repository or its releases. Android/Quest support is not added or claimed by this release, even though Topaz's own current player listing supports additional platforms.

## Real Windows VRChat test

- Open a fresh private world instance with this release.
- Start OBS and paste your RTSPT playback URL without selecting Stream manually.
- Confirm video and audio, volume, F11/Esc and local Reload.
- Stop/restart OBS, press Reload, and check recovery.
- Join with another viewer; confirm the shared URL/backend and compare latency.
- Check the existing lock permissions.
- Load a normal prepared MP4 and subtitle JSON; confirm automatic Video mode and timed captions.

Sources: https://booth.pm/ja/items/1752066 ; https://github.com/TopazChat/TopazChat ; https://creators.vrchat.com/worlds/udon/video-players/
