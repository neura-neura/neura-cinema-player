# Neura Cinema subtitle fonts

Original Noto Sans CJK Regular OpenType fonts, JP / Simplified Chinese / Traditional Chinese, downloaded from https://github.com/notofonts/noto-cjk/tree/main/Sans/OTF on 2026-11-15. Unmodified font binaries retain their embedded copyright notices. Distributed under SIL Open Font License 1.1; see OFL.txt. Noto CJK is the joint Adobe/Google Source Han family.

Primary TMP assets bake Latin characters from the same regional family as the dynamic CJK fallback. All use Regular, face scale 1, SDF16 sampling 80, padding 8. CJK uses 1024px multi-atlas textures and Clear Dynamic Data On Build, retaining the embedded source font. This allows new subtitle text without relying on fonts installed on a spectator's computer. Supported glyphs are those in the original Noto font; full Unicode is not guaranteed.

White text, black outline, half-opacity black shadow, no background rectangle follow VLC 3.0 default text-renderer settings. TMP outlines are centered on the glyph boundary; FaceDilate equals OutlineWidth to compensate the inward half and preserve Regular white strokes. Both world and cinema overlay use identical font/material settings.

The SDK does not expose TMP font assignment to Udon. Three preconfigured text pairs are selected with SetActive instead. Auto defaults to SC, detects kana in displayed captions and keeps JP for the remaining track. Han-only Japanese captions cannot be reliably distinguished from Chinese; use the Glyphs button to choose JP, SC or TC explicitly. The choice is shared and follows the player's existing control lock. It resets only when changed by a controller, while kana detection resets on each loaded track.
