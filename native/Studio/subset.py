"""Regenerate the offline UI typeface from the published OFL variable font."""
from pathlib import Path
from hashlib import sha256
import sys
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont
# https://raw.githubusercontent.com/google/fonts/main/ofl/notosanssc/NotoSansSC%5Bwght%5D.ttf
inp=Path(sys.argv[1]); root=Path(__file__).resolve().parents[2]
if sha256(inp.read_bytes()).hexdigest()!='a3041811a78c361b1de50f953c805e0244951c21c5bd412f7232ef0d899af0da':
    raise SystemExit("Unexpected NotoSansSC[wght].ttf version")
chars=set(range(32,127))|set(range(0xa0,0x180))|set(range(0x2000,0x2070))|set(range(0x3000,0x3040))
# Include common names and nickname characters even in headless Linux
# packages, where Skia's system font fallback may be unavailable.
for hi in range(0xb0,0xf8):
    row=b"".join(bytes((hi,lo)) for lo in range(0xa1,0xff))
    chars.update(map(ord,row.decode("gb2312","ignore")))
chars.update(range(0x3040,0x3100))
for pattern in ('src/**/*.cs','tools/animals/**/*.cs','tools/animals/grove/*.json','native/Studio/*.cs','tools/animals/recipes/*.json'):
    for file in root.glob(pattern):
        chars.update(map(ord,file.read_text(encoding='utf-8-sig')))
font=TTFont(inp,recalcTimestamp=False)
opt=subset.Options()
opt.layout_features=[]
opt.name_IDs=['*']
opt.name_languages=['*']
opt.hinting=False
sel=subset.Subsetter(options=opt)
sel.populate(unicodes=chars.intersection(font.getBestCmap()))
sel.subset(font)
instantiateVariableFont(font,{'wght':440},inplace=True)
for r in font['name'].names:
    names={1:"PawCursor Studio SC",2:"Regular",3:"PawCursor Studio SC 1.0",4:"PawCursor Studio SC",6:"PawCursorStudioSC",16:"PawCursor Studio SC",17:"Regular"}
    if r.nameID in names:
        r.string=names[r.nameID].encode(r.getEncoding())
font.save(Path(__file__).with_name("StudioSC.ttf"))
print(len(font.getBestCmap()),"code points")
