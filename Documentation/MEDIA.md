# Prepare local media

The Unity player is independent of a particular server or tunnel. It does not upload files, run a server, or install a launcher on viewers' computers. Your existing Neura Cinema hosting workflow continues to work with both distributions.

For a new installation, put a compatible video and its subtitle JSON on an HTTP(S) server reachable by every viewer. Public HTTPS is recommended. The MP4 server should support byte ranges (HTTP206), correct video/mp4 content type, and a valid certificate. Do not put private credentials in shared video URLs. Hosts, bandwidth and any tunnel are separate from this Unity package.

## Convert subtitles

Install Python3.9+ and the pinned dependency:

```sh
python3 -m venv .venv
# macOS/Linux; on Windows use .venv\Scripts\activate
. .venv/bin/activate
python -m pip install -r Tools/requirements.txt
python Tools/prepare_subtitles.py Examples/dual-es-zh.srt subtitles.json
```

Upload `subtitles.json` next to the video and paste its HTTPS URL into Subtitle URL. SRT, ASS/SSA and VTT plain timed text are supported. Save CJK source files as UTF-8 or UTF-16 with a BOM. Legacy GBK/Shift-JIS files should be converted to UTF-8 first.

## Prepare video without unnecessary re-encoding

With FFmpeg installed:

```sh
ffmpeg -i input.mkv -map 0:v:0 -map '0:a:0?' -c:v libx264 -preset fast -crf 20 -pix_fmt yuv420p -c:a aac -b:a 128k -movflags +faststart video.mp4
```

If the source already has compatible H.264 video and AAC audio, try `-c copy` instead of encoding. FastStart moves MP4 metadata to the beginning so viewers can start before downloading the whole file. Test the resulting URL in the actual Windows VRChat client. Quest/mobile is not a tested target for this release.

JSON format (seconds):

```json
{"version":1,"name":"Bilingual","cues":[[1.0,5.0,"Hello!\n你好！"]]}
```

Cues must be ordered by start time and have end > start. The player accepts up to20,000 cues. No media from the original user's server is bundled.
