// Rebuild PNGs, actual Windows icons and portable SVGs from the same paths.
// The renderer is a design-time dependency only (Node, @resvg/resvg-js 2.6.2).
const fs = require('node:fs')
const path = require('node:path')
const {Resvg} = require('@resvg/resvg-js')
const repo = path.resolve(__dirname, '..')
const dist = path.resolve(process.argv[2] || path.join(repo, 'bin', 'identity'))
const shared = path.join(repo, 'assets', 'brand')
for (const d of [dist,shared]) fs.mkdirSync(d,{recursive:true})
const save=(dir,name,body)=>fs.writeFileSync(path.join(dir,name),body)
const ink='#292536', orange='#F45B2A', cream='#FFF7EB', glow='#FF8754'
const svg=(w,h,body)=>'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 '+w+' '+h+'" width="'+w+'" height="'+h+'" role="img" aria-label="PawCursor">\n'+body+'\n</svg>\n'
const transform=(what,s)=>'<g transform="'+s+'">'+what+'</g>'
const pane=(x,y,w,h,c,r=0)=>'<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" rx="'+r+'" fill="'+c+'"/>'
const png=(s,width)=>new Resvg(s,{fitTo:{mode:'width',value:width}}).render()
const pointer='M48.5 70 Q47.5 65.3 52 67.2 L85.4 82.3 Q89.1 84.1 85.4 85.8 L74.6 89.3 L84.2 103.1 Q85.8 105.4 83.5 107.1 L77.9 110.9 Q75.9 112.2 74.3 110 L64.5 95.5 L57.3 103.4 Q54.5 106.2 53.8 102.2 Z'
const pointerS='M46 63 L91 84 L76 89 L88 106 L75 115 L63 97 L52 109 Z'
// Closely spaced toes need more room at small sizes. The pointer notch
// also widens, otherwise its stem merges into the large central pad.
function mark(paint=orange,punch='#fff',small=false) {
  const toes=small ? [[15,57,12,14,-36],[38,30,14.5,18,-24],[76,23,15,19,21],[111,47,12.5,16,41]]
    : [[16.4,60,12.8,14,-39],[37.2,30.5,14.8,17.8,-23],[74.8,24.2,15.1,19.2,21],[108,46.7,13.8,17.6,39]]
  const core=small?'M65 49 C82 49 88 63 100 77 C122 102 105 127 85 125 C76 125 70 120 63 120 C56 120 49 126 38 126 C12 126 9 102 25 82 C38 66 43 49 65 49Z':
    'M65 50 C82 50 91 64 103 77 C111 86 114 94 112 103 C109 118 94 125 82 122 C74 120 70 116 64 116 C56 116 50 124 37 124 C17 124 9 106 21 88 C26 79 32 73 38 65 C45 55 52 50 65 50Z'
  const cut=small?pointerS:pointer
  return '<g fill="'+paint+'">\n'+toes.map(([x,y,a,b,d])=>'<ellipse cx="'+x+'" cy="'+y+'" rx="'+a+'" ry="'+b+'" transform="rotate('+d+' '+x+' '+y+')"/>').join('\n')+'\n<path fill-rule="evenodd" d="'+core+(punch?'':cut)+'"/>'+(punch?'<path fill="'+punch+'" d="'+cut+'"/>':'')+'\n</g>'
}
// Custom single-line lettering with a rounded, slightly raised w and
// circular counters. No font files or live text in the distributed marks.
function nameplate(color) {
  const letters = [
    'M6 66V7 H26 C53 7 53 44 26 44 H6',
    'M93 25V66 M92 45.5 A19.5 20.5 0 1 0 53 45.5 A19.5 20.5 0 1 0 92 45.5',
    'M111 25L123 65 Q124 68 126 65L139 31L152 65 Q154 68 155 65L167 25',
    'M225 14 C206 -4 178 7 178 36 C178 65 207 76 226 58',
    'M243 25 V49 C243 73 279 72 279 48 V25 M279 44 V66',
    'M299 25V66 M299 44 Q300 25 319 25',
    'M364 29 C355 21 331 22 332 35 C333 48 365 41 365 55 C365 69 341 70 331 61',
    'M421 45.5 A21 21 0 1 0 379 45.5 A21 21 0 1 0 421 45.5',
    'M438 25V66 M438 44 Q439 25 458 25'
  ]
  return '<g fill="none" stroke="'+color+'" stroke-linecap="round" stroke-linejoin="round" stroke-width="11.6">'+letters.map((d,i)=>'<path transform="translate('+[0,6,6,12,14,13,16,20,21][i]+' 0)" d="'+d+'"/>').join('')+'</g>'
}
const lock=(fg=ink,accent=orange,hole='#fff')=>mark(accent,hole)+transform(nameplate(fg),'translate(139 28) scale(.965 1)')
const app='<defs><linearGradient id="tile" x1=".25" x2=".70" y1="0" y2="1"><stop stop-color="#FF9550"/><stop offset="0.6" stop-color="#F65F2D"/><stop offset="1" stop-color="#EB4925"/></linearGradient></defs>'+pane(8,8,112,112,'url(#tile)',26)+transform(mark('#fff',''),'translate(20.8 19.5) scale(.688)')
const marks = {
 'pawcursor':svg(128,128,mark()),
 'pawcursor-ink':svg(128,128,mark(ink,'')),
 'pawcursor-white':svg(128,128,mark('#fff','')),
 'pawcursor-micro':svg(128,128,mark(orange,'#fff',true)),
 'pawcursor-app':svg(128,128,app),
 'pawcursor-horizontal':svg(612,128,lock()),
 'pawcursor-horizontal-dark':svg(612,128,lock(cream,glow)),
 'pawcursor-horizontal-ink':svg(612,128,lock(ink,ink,'')),
 'pawcursor-horizontal-white':svg(612,128,lock('#fff','#fff',''))
}
for(const [k,v] of Object.entries(marks)){
  save(dist,k+'.svg',v)
  save(dist,k+'.png',png(v,k.includes('horizontal')?2448:1024).asPng())
  save(shared,k+'.svg',v)
}
for(const k of ['pawcursor-horizontal','pawcursor-horizontal-dark'])
  save(shared,k+'.png',png(marks[k],612).asPng())
save(shared,'AppIcon.png',png(marks['pawcursor-app'],1024).asPng())
save(shared,'TrayTemplate.png',png(svg(128,128,mark('#000','',true)),64).asPng())
const sizes=[16,20,24,32,40,48,64,96,128,256]
function dib(r,n) {
  const pixels=r.pixels
  const argb=Buffer.alloc(40+n*n*4+Math.ceil(n/32)*4*n)
  for(const [i,v] of [[0,40],[4,n],[8,n*2],[20,n*n*4]])argb.writeUInt32LE(v,i)
  argb.writeUInt16LE(1,12);argb.writeUInt16LE(32,14)
  for(let y=0;y<n;y++) for(let x=0;x<n;x++){
    const src=((n-y-1)*n+x)*4, dest=40+4*(y*n+x)
    const a=pixels[src+3]
    if(a>0)for(let k=0;k<3;k++)argb[dest+k]=Math.min(255,Math.round(pixels[src+2-k]*255/a))
    else argb[40+4*n*n+Math.ceil(n/32)*4*y+(x>>3)]|=128>>(x&7)
    argb[dest+3]=a
  }
  return argb
}
const directory=Buffer.alloc(6+16*sizes.length)
directory.writeUInt16LE(1,2);directory.writeUInt16LE(sizes.length,4)
let offset=directory.length
const frames=sizes.map((n,i)=>{
  const r=png(marks[n<=24?'pawcursor-micro':'pawcursor'],n)
  const data=n>=96?r.asPng():dib(r,n)
  save(dist,'pawcursor-'+n+'.png',r.asPng())
  const h=6+i*16
  directory[h]=directory[h+1]=n&255
  directory.writeUInt16LE(1,h+4);directory.writeUInt16LE(32,h+6)
  directory.writeUInt32LE(data.length,h+8);directory.writeUInt32LE(offset,h+12)
  offset+=data.length
  return data
})
const ico=Buffer.concat([directory,...frames])
save(dist,'PawCursor.ico',ico)
save(path.join(repo,'src'),'cat.ico',ico)
function label(x,y,text,c,size=18,bold=600){
  return '<text x="'+x+'" y="'+y+'" fill="'+c+'" font-size="'+size+'" font-weight="'+bold+'" font-family="Segoe UI">'+text+'</text>'
}
let sheet=pane(0,0,1440,938,'#F3F0EB')+pane(36,36,1368,335,'#fff',28)
  +transform(lock(),'translate(218 98) scale(1.64)')
  +pane(36,395,864,238,ink,28)+transform(lock(cream,glow),'translate(127 445) scale(1.1)')
  +pane(924,395,480,238,cream,28)+transform(app,'translate(1061 413) scale(1.6)')
  +pane(36,657,864,245,'#fff',28)+pane(924,657,480,245,orange,28)
  +label(80,711,'DESKTOP   /   PIXELS',ink,15)
for(let [x,n] of [[88,16],[150,24],[222,32],[313,48],[426,64],[561,96],[723,128]]){
  sheet+=transform(mark(orange,'#fff',n<=24),'translate('+x+' '+(788-n/2)+') scale('+(n/128)+')')+label(x+n/2-8,873,String(n),ink,15)
}
sheet+=transform(mark('#fff',''),'translate(1083 689) scale(1.3)')
save(dist,'PawCursor-Identity.png',png(svg(1440,938,sheet),1440).asPng())
