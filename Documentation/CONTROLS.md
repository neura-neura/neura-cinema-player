# Player controls

| Control | Behavior |
| --- | --- |
| Video URL | Load an HTTP(S) video or supported provider URL. Use a prepared H.264/AAC MP4 for the most predictable behavior. |
| Play, pause, seek | Shared video state through USharpVideo. |
| Lock | Instance master/owner chooses shared or administrator control. The subtitle controls follow the same permission check. |
| Subtitle URL + Load subtitles | Download the prepared UTF-8 JSON track. The URL and track choice are shared. |
| Earlier / Later | Shared subtitle offset in 0.25-second steps, within ±120 seconds. |
| Toggle subtitles | Shared track visibility. |
| Hide for me | Local visibility only. |
| Retry | Retry the current track download. VRChat rate-limits text downloads. |
| Glyphs | Shared Auto / Japanese / Simplified Chinese / Traditional Chinese choice. Auto selects Japanese after kana appears; Han-only Japanese needs a manual choice. |
| F11 / Cinema view | Local desktop overlay with video and subtitles. Esc exits. Does not change the OS fullscreen setting. Disabled for VR users. |

Captions are white Regular Noto Sans CJK with black outline and a soft shadow, bottom-centred without a background box. Regional faces use matching sampling/padding to avoid arbitrary fallback weight changes. Font licenses and source notes are in `Assets/NeuraCinema/Fonts`.

Subtitle files are converted to plain timed text. ASS karaoke, vector drawings, embedded fonts, per-word animation and original styling are not preserved. This is not a libass renderer. Dual subtitles should be a single track with both languages in each cue, separated by a newline. Overlapping cues are displayed together.

Each viewer must allow untrusted URLs when using a host outside VRChat's allowlist. Every viewer downloads the media from the supplied address. A browser-selected local file is not directly available to remote viewers. VRChat controls buffering; network quality and provider availability still matter.
