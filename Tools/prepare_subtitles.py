"""Convert SRT, ASS/SSA or VTT into Neura Cinema timed-text JSON."""
import argparse,json
from pathlib import Path
from subtitle_conversion import subtitles

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('input',type=Path)
    parser.add_argument('output',type=Path)
    args=parser.parse_args()
    if args.input.resolve()==args.output.resolve():parser.error('Input and output must be different files')
    data=subtitles(args.input.read_bytes(),args.input.name)
    args.output.write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8')
    print(f"Prepared {len(data['cues'])} cues: {args.output}")
if __name__=='__main__':main()
