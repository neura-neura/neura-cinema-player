import re
from pathlib import Path
import pysubs2

def subtitles(data, filename):
    ext = Path(filename).suffix.lower().lstrip('.')
    if ext not in ('srt','ass','ssa','vtt','sub','txt'): raise ValueError('Unsupported subtitle format')
    text = None
    for encoding in (('utf-16',) if data.startswith((b'\xff\xfe', b'\xfe\xff')) else ('utf-8-sig','cp1252')):
        try: text = data.decode(encoding); break
        except UnicodeError: pass
    if text is None: raise ValueError('Could not decode subtitle text')
    subs = pysubs2.SSAFile.from_string(text, format_=None if ext == 'txt' else ext)
    cues = []
    for s in subs:
        if s.is_comment or s.end <= s.start: continue
        # Text support, no ASS drawing commands; rich text disabled in Unity.
        if re.search(r'\\p[1-9]', s.text): continue
        clean = s.plaintext.replace('\u00a0',' ').strip()
        if clean: cues.append([s.start / 1000, s.end / 1000, clean])
    cues.sort(key=lambda x: (x[0],x[1]))
    if len(cues) > 20000: raise ValueError('Maximum 20,000 subtitle cues')
    return {'version':1,'name':Path(filename).name,'cues':cues}
