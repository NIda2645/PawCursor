"""Compile validated anatomy + palettes to immutable C# data for the native preview."""
import argparse
import json
import re
import sys
from pathlib import Path

CHOICES={
    'gait':('stride','bound','waddle','scurry','pear','slither','creep','leap','bee','butterfly','ladybird'),
    'ears':('point','round','long','lop','tuft','none'),
    'mask':('cheeks','blaze','bib','plain'),
    'muzzle':('point','button','split','beak','mouse','smooth'),
    'tail':('plume','curl','bob','none','nub','thread'),
    'wear':('none','scarf','bell','leaf'),
}
RANGES={
    'length':(0,62), 'fluff':(1,13), 'bands':(0,7),
    'ear':(4,34),'spread':(-.3,1.25), 'step':(20,53), 'dash':(42,110),
    'drop':(-3,9), 'cheek':(0,4.5), 'wag':(0,1.3),'eye':(4,6.7),
    'socks':(0,22),'bounce':(0,16),'nose':(0,6.5),
}
COLORS=('coat','cream','ink','detail','inner','iris','accent','edge','sole')
LINE_KEYS=('id','label','english')+COLORS
DESIGNS=('blaze','tips','saddle','splash','wingmark','socks','freckles','domino','cap','cheeks','bib','ring','belt','dapple','brows')
PAINT={name:i for i,name in enumerate(COLORS)}
# Each entry selects a body plan. Only the named, implemented surface
# layouts can be assigned to it. New colours never consume a new layout.
LAYOUTS={
    'pear':('hold','calm','lemon','shorts'),
    'slither':('vine','corn','king'),
    'creep':('leopard','tangerine','lagoon'),
    'leap':('tree','dart','pond'),
    'bee':('honey',),'butterfly':('morpho',),'ladybird':('seven',),
}
# A separate recording is required for every biological voice. Fur, clothing
# and the two colour morphs of a leopard gecko never change the taxonomy.
CALLS={
    'mustelid':{'ferret':'ferret','weasel':'weasel'},
    'birds':{'duck':'duck','parrot':'parrot','sparrow':'sparrow','crow':'crow'},
    'shiba':'dog', 'rabbit':'rabbit', 'fox':'fox', 'chick':'chick',
    'raccoon':'raccoon', 'penguin':'penguin', 'milkfrog':'milk',
    'hamster':{'syrian':'mouse','winter':'winter','campbell':'campbell','robo':'robo','chinese':'chinese'},
    'gecko':{'leopard':'gecko','tangerine':'gecko','lagoon':'wall'},
    'frog':{'tree':'frog','dart':'dart','pond':'pond'},
    'snake':{'vine':'snake','corn':'corn','king':'king'},
    'insects':{'honey':'bee','morpho':'butterfly','seven':'ladybird'},
}

def sound_family(group,line,layout):
    call=CALLS.get(group)
    if isinstance(call,dict):
        call=call.get(line if group=='hamster' else layout)
    ensure(call and (Path(__file__).parent/'sounds'/('pal-'+call+'.wav')).is_file(),
           f'no matching call for {group} {line or layout or ""}')
    return call

def ensure(test,message):
    if not test: raise ValueError(message)
def number(x,lo,hi,at):
    ensure(type(x) in (int,float) and lo<=x<=hi, f'{at} must be a number in [{lo}, {hi}]')
    return str(x)
def string(s,at,limit=22):
    ensure(isinstance(s,str) and 0<len(s)<=limit and all(c.isprintable() for c in s),at+' must be short printable text')
    return json.dumps(s,ensure_ascii=False)
def unique(pairs):
    out={}
    for k,v in pairs:
        ensure(k not in out,'duplicate key '+k);out[k]=v
    return out
def read(folder):
    records={}
    species={}
    for path in sorted(folder.glob('*.json')):
        a=json.loads(path.read_text(encoding='utf-8-sig'),object_pairs_hook=unique)
        name=path.stem
        ensure(re.fullmatch(r'[a-z][a-z-]{1,26}',name),name+' invalid filename')
        ensure(set(a)-{'rodent'}==set(CHOICES)|set(RANGES)|{'marks','skins','species'},name+' check shape fields')
        group=a['species']
        ensure(isinstance(group,list) and 4<=len(group)<=7,name+' requires [group, Chinese, English, one to four patterns]')
        ensure(re.fullmatch(r'[a-z][a-z-]{1,24}',group[0]),name+' invalid group')
        ensure(len(set(group[3:]))==len(group)-3 and all(k in DESIGNS for k in group[3:]),name+' requires distinct known patterns')
        ensure('wingmark' not in group[3:] or (group[0]=='milkfrog' and a['gait']=='pear'),name+' belly sigils are reserved for Milk Frog')
        ensure(species.setdefault(group[0],group)==group,name+' inconsistent species names or designs')
        fields=['Kind='+string(name,name,27),'Group='+string(group[0],name,25),
                'Zh='+string(group[1],name,6),'En='+string(group[2],name,12),
                'Designs=new PrintType[]{PrintType.Natural,'+','.join('PrintType.'+k.capitalize() for k in group[3:])+'}']
        hamster=group[0]=='hamster'
        ensure(hamster==('rodent' in a)==(a['gait']=='scurry')==(a['muzzle']=='mouse')==(a['tail'] in ('nub','thread')), name+' hamster anatomy mismatch')
        unusual=a['gait'] in LAYOUTS
        ensure(unusual==(a['muzzle']=='smooth'),name+' mismatch in facial plan')
        if unusual:
            ensure(a['ears']=='none' and not a['marks'],name+' this head does not use ear joints or muzzle stamps')
            ensure((a['gait']=='creep')==(a['tail']!='none'),name+' tail member incompatible with body')
        if hamster:
            rodent=a['rodent']
            ensure(isinstance(rodent,list) and len(rodent)==9,name+' rodent shape needs 9 values')
            line,zh,en,frame=rodent[:4]
            ensure(frame in ('large','medium','small') and a['ears']=='round',name+' invalid hamster frame or ears')
            numbers=[number(n,lo,hi,name+'.rodent') for n,(lo,hi) in zip(rodent[4:],[(.65,1.15),(14,23),(.83,1.1),(0,5),(.6,2.2)])]
            fields.append('Ham=new HamsterShape('+','.join([string(line,name,18),string(zh,name,9),string(en,name,14),'HamSize.'+frame.capitalize()]+numbers)+')')
        for k,values in CHOICES.items():
            ensure(a[k] in values,name+'.'+k+' should be one of '+str(values))
            fields.append(k.capitalize()+'='+k.capitalize()+'Type.'+a[k].capitalize())
        for k,(lo,hi) in RANGES.items():
            fields.append(k.capitalize()+'='+number(a[k],lo,hi,name+'.'+k))
        ensure(isinstance(a['bands'],int) and a['step']<=a['dash'],name+' band count or stride range')
        ensure((a['tail']=='none')==(a['length']==0), name+' use length 0 only for no tail')
        ensure((a['gait']=='waddle')==(a['muzzle']=='beak'),name+' waddle requires a beak')
        ensure(0<=len(a['marks'])<=12,name+' at most 12 face marks')
        stamps=[]
        for row in a['marks']:
            ensure(len(row)==6 and row[5] in PAINT, name+' invalid mark')
            vals=[number(n,lo,hi,name+'.mark') for n,(lo,hi) in zip(row,[(0,25),(-18,18),(.1,30),(.1,22),(-1.58,1.58)])]
            stamps.append('new Patch('+','.join(vals)+','+str(PAINT[row[5]])+')')
        fields.append('Marks=new Patch[]{'+','.join(stamps)+'}')
        ensure(a['skins'], name+' missing skin')
        for skin in a['skins']:
            extra={'print','hat','collar'} | ({'map','hair'} if hamster else {'layout'} if unusual else set())
            ensure(set(skin)-extra==set(LINE_KEYS), name+' check skin keys')
            paint=skin.get('print','natural')
            ensure(paint=='natural' or paint in group[3:],name+' unsupported default print')
            hat=skin.get('hat','leaf' if a['wear']=='leaf' else 'none')
            neck=skin.get('collar',a['wear'] if a['wear'] in ('scarf','bell') else 'none')
            ensure(hat in ('none','leaf','beret','knit','ribbon'),name+' unknown headwear')
            ensure(neck in ('none','scarf','bell','bow','bandana'),name+' unknown neckwear')
            uid=skin['id']
            ensure(type(uid)==int and 0<=uid<128 and uid not in records, name+' stable skin id invalid or duplicated')
            voice=sound_family(group[0],line if hamster else None,
                               name if group[0] in ('mustelid','birds') else skin.get('layout'))
            values=fields+['Voice='+string(voice,name,18),'Label='+string(skin['label'],name,10),'English='+string(skin['english'],name,17)]
            values.extend(['DefaultPrint=PrintType.'+paint.capitalize(),'Hat=HatType.'+hat.capitalize(),'Collar=CollarType.'+neck.capitalize()])
            if hamster:
                fur=skin.get('map','standard')
                ensure(fur in ('standard','solid','belt','splash','pearl','brows','whiteface','dapple','whiteback'),name+' unknown hamster markings')
                hair=skin.get('hair','short')
                ensure(hair in ('short','long'),name+' invalid hair length')
                values.extend(['Stock=HamCoat.'+fur.capitalize(),'Plush='+str(hair=='long').lower()])
            if unusual:
                layout=skin['layout']
                ensure(layout in LAYOUTS[a['gait']],name+' unsupported layout')
                values.append('Layout=SurfaceLayout.'+layout.capitalize())
            for k in COLORS:
                ensure(re.fullmatch('#[0-9a-fA-F]{6}',skin[k]), name+'.'+k+' requires #RRGGBB')
                values.append(k.capitalize()+'=unchecked((int)0xff'+skin[k][1:]+')')
            records[uid]='new Creature { '+', '.join(values)+' }'
    ensure(not {'cat','panda'}.intersection(species),'cat and panda are reserved families')
    ensure(records and sorted(records)==list(range(len(records))), 'keep skin ids consecutive, starting at 0')
    return records,species
def compile_to(folder,output):
    records,species=read(folder)
    lines=['// Local artwork data, generated by catalog.py. Edit recipes/*.json.']
    for key,choices in CHOICES.items():
        lines.append('internal enum '+key.capitalize()+'Type {'+', '.join(k.capitalize() for k in choices)+'}')
    lines.append('internal enum SurfaceLayout {Plain, '+', '.join(name.capitalize() for group in LAYOUTS.values() for name in group)+'}')
    lines+=['internal sealed class Creature {','public SurfaceLayout Layout=SurfaceLayout.Plain;','public string Kind,Label,English,Group,Zh,En,Voice;', 'public PrintType[] Designs;']
    lines.append('internal GroveKind Guest=GroveKind.None;')
    lines.append('public PrintType DefaultPrint; public HatType Hat; public CollarType Collar;')
    lines.append('public HamsterShape Ham; public HamCoat Stock; public bool Plush;')
    for key in CHOICES:
        lines.append('public '+key.capitalize()+'Type '+key.capitalize()+';')
    lines.append('public double '+','.join(k.capitalize() for k in RANGES)+';')
    lines.append('public int '+','.join(k.capitalize() for k in COLORS)+';')
    lines+=['public Patch[] Marks;', 'public int Paint(int index) {switch(index){']
    lines.extend('case '+str(i)+':return '+key.capitalize()+';' for i,key in enumerate(COLORS))
    lines+=['default:return Coat;}}','}','internal static partial class AnimalBook {',
            'public const int Count='+str(len(records))+';','internal static readonly Creature[] Items={']
    lines.extend('    '+records[i]+',' for i in sorted(records))
    lines+=['};','}']
    output.parent.mkdir(parents=True,exist_ok=True)
    output.write_text('\n'.join(lines)+'\n',encoding='utf-8')
    print(f'{len(species)} recipe groups, {len(records)} skins -> {output}')
if __name__=='__main__':
    cli=argparse.ArgumentParser()
    cli.add_argument('output',type=Path)
    cli.add_argument('--recipes',type=Path,default=Path(__file__).resolve().parent/'recipes')
    args=cli.parse_args()
    try:compile_to(args.recipes,args.output)
    except (ValueError,KeyError,TypeError) as exc:
        print('Invalid recipe: ',exc,file=sys.stderr)
        raise SystemExit(2)
