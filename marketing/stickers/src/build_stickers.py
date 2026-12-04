import sys, re, math, os, json
sys.stdout.reconfigure(encoding='utf8')
from shapely.geometry import Polygon, box, Point
from shapely.ops import unary_union
from shapely import affinity
import uharfbuzz as hb
from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.pens.transformPen import TransformPen
from reportlab.pdfgen import canvas
from reportlab.lib.colors import CMYKColor, CMYKColorSep
import pikepdf

OUT='C:/Sticker/marketing/stickers'
FONT='C:/Users/vikto/.cache/brand-identity/fonts/google/ofl/'
BLEED=3.0; BORDER=2.0; PT=72/25.4

# ---------- colour (naive RGB->CMYK; NOT colour-managed, see README) ----------
def cmyk(hexs):
    h=hexs.lstrip('#'); r,g,b=[int(h[i:i+2],16)/255 for i in (0,2,4)]
    k=1-max(r,g,b)
    if k>=1: return (0,0,0,1)
    return tuple(round(v,3) for v in ((1-r-k)/(1-k),(1-g-k)/(1-k),(1-b-k)/(1-k),k))
GREEN=(0.80,0.50,0.60,0.70); GOLD=(0.0,0.30,0.95,0.40); PAPER=(0.04,0.02,0.04,0.02); SOFT=(0.14,0.04,0.10,0.04); WHITE=(0,0,0,0)  # tuned vs pdfium screen match; not a press profile

# ---------- path utils (absolute M L H V C Q Z only, y-down mm) ----------
def parse(d):
    toks=re.findall(r'[MLHVCQZ]|-?\d*\.?\d+(?:e-?\d+)?',d); i=0; cmds=[]; cur=(0,0); start=(0,0); op=None
    def num(): 
        nonlocal i; v=float(toks[i]); i+=1; return v
    while i<len(toks):
        if re.match(r'[MLHVCQZ]',toks[i]): op=toks[i]; i+=1
        if op=='M': p=(num(),num()); cmds.append(('M',p)); cur=start=p; op='L'
        elif op=='L': p=(num(),num()); cmds.append(('L',p)); cur=p
        elif op=='H': p=(num(),cur[1]); cmds.append(('L',p)); cur=p
        elif op=='V': p=(cur[0],num()); cmds.append(('L',p)); cur=p
        elif op=='C': a=(num(),num());b=(num(),num());c=(num(),num()); cmds.append(('C',a,b,c)); cur=c
        elif op=='Q':
            q=(num(),num());e=(num(),num())
            a=(cur[0]+2/3*(q[0]-cur[0]),cur[1]+2/3*(q[1]-cur[1])); b=(e[0]+2/3*(q[0]-e[0]),e[1]+2/3*(q[1]-e[1]))
            cmds.append(('C',a,b,e)); cur=e
        elif op=='Z': cmds.append(('Z',)); cur=start; op=None
    return cmds
def tf_cmds(cmds,f):
    o=[]
    for c in cmds:
        o.append((c[0],)+tuple(f(p) for p in c[1:]))
    return o
def polys_of(cmds,n=24):
    rings=[];ring=[];cur=None
    for c in cmds:
        if c[0]=='M':
            if ring: rings.append(ring)
            ring=[c[1]];cur=c[1]
        elif c[0]=='L': ring.append(c[1]);cur=c[1]
        elif c[0]=='C':
            p0=cur;_,a,b,e=c
            for t in range(1,n+1):
                u=t/n;ring.append(tuple((1-u)**3*p0[k]+3*(1-u)**2*u*a[k]+3*(1-u)*u*u*b[k]+u**3*e[k] for k in (0,1)));cur=e
        elif c[0]=='Z':
            if ring: rings.append(ring);ring=[]
    if ring: rings.append(ring)
    return rings
def shape_to_cmds(g):
    cmds=[]
    geoms=list(g.geoms) if hasattr(g,'geoms') else [g]
    for p in geoms:
        for r in [p.exterior]+list(p.interiors):
            pts=list(r.coords)[:-1]
            cmds.append(('M',pts[0])); cmds+= [('L',q) for q in pts[1:]]; cmds.append(('Z',))
    return cmds
def circle_cmds(cx,cy,r):
    k=0.5522847498*r
    return [('M',(cx+r,cy)),('C',(cx+r,cy+k),(cx+k,cy+r),(cx,cy+r)),('C',(cx-k,cy+r),(cx-r,cy+k),(cx-r,cy)),('C',(cx-r,cy-k),(cx-k,cy-r),(cx,cy-r)),('C',(cx+k,cy-r),(cx+r,cy-k),(cx+r,cy)),('Z',)]
def rrect_cmds(x,y,w,h,r):
    k=0.5522847498*r
    return [('M',(x+r,y)),('L',(x+w-r,y)),('C',(x+w-r+k,y),(x+w,y+r-k),(x+w,y+r)),('L',(x+w,y+h-r)),('C',(x+w,y+h-r+k),(x+w-r+k,y+h),(x+w-r,y+h)),('L',(x+r,y+h)),('C',(x+r-k,y+h),(x,y+h-r+k),(x,y+h-r)),('L',(x,y+r)),('C',(x,y+r-k),(x+r-k,y),(x+r,y)),('Z',)]
def rect_cmds(x,y,w,h): return [('M',(x,y)),('L',(x+w,y)),('L',(x+w,y+h)),('L',(x,y+h)),('Z',)]
def cmds_svg(cmds):
    s=[]
    for c in cmds:
        if c[0]=='Z': s.append('Z')
        elif c[0]=='C': s.append('C'+' '.join(f'{p[0]:.3f} {p[1]:.3f}' for p in c[1:]))
        else: s.append(c[0]+f'{c[1][0]:.3f} {c[1][1]:.3f}')
    return ''.join(s)

# ---------- text (outlined) ----------
_fonts={}
def font(file,wght=None):
    key=(file,wght)
    if key not in _fonts:
        blob=hb.Blob.from_file_path(FONT+file); face=hb.Face(blob); f=hb.Font(face)
        if wght: f.set_variations({'wght':wght})
        _fonts[key]=(f,face.upem)
    return _fonts[key]
def text_cmds(txt,file,wght,size_mm,x,y_base,anchor='start',lang='en',track=0.0,measure=False):
    f,upem=font(file,wght); buf=hb.Buffer(); buf.add_str(txt); buf.guess_segment_properties(); buf.language=lang
    hb.shape(f,buf,{'kern':True,'liga':True}); s=size_mm/upem
    adv=sum(p.x_advance for p in buf.glyph_positions)*s+track*size_mm*(len(txt)-1)
    if measure: return adv
    x0=x if anchor=='start' else (x-adv/2 if anchor=='middle' else x-adv)
    cmds=[];pen_x=x0
    for info,pos in zip(buf.glyph_infos,buf.glyph_positions):
        sp=SVGPathPen(None)
        tp=TransformPen(sp,(s,0,0,-s,pen_x+pos.x_offset*s,y_base-pos.y_offset*s))
        f.draw_glyph_with_pen(info.codepoint,tp)
        cmds+=parse(sp.getCommands()) if sp.getCommands() else []
        pen_x+=pos.x_advance*s+track*size_mm
    return cmds

# ---------- vessel geometry (brand master, 100-unit grid) ----------
VES="M34 6H66L61 13C57 18 56 27 62 36C78 44 80 66 70 80C66 86 63 88 61 90L65 95H35L39 90C37 88 34 86 30 80C20 66 22 44 38 36C44 27 43 18 39 13Z"
HR="M55 14C82 5 92 31 72 47L64 40C75 30 71 21 54 23Z"
HL="M45 14C18 5 8 31 28 47L36 40C25 30 29 21 46 23Z"
def vessel_cmds(k,ox,oy): # unit->mm: x=ox+u*k, y=oy+(v-5)*k (top of vessel at oy)
    f=lambda p:(ox+p[0]*k,oy+(p[1]-5)*k)
    return [tf_cmds(parse(d),f) for d in (VES,HR,HL)]
def shape_from(cmdlists):
    return unary_union([Polygon(r) for cl in cmdlists for r in polys_of(cl) if len(r)>2])

# ---------- sticker definitions: each returns dict(w,h, art=[(cmds,cmyk,clip|None)], cut=geom) in mm, origin top-left of trim box ----------
def st1():
    k=58/90.0   # vessel height 58 mm + 2*2 border = 62 mm
    cl=vessel_cmds(k,0,0)
    g=shape_from(cl); minx,miny,maxx,maxy=g.bounds
    ox=BORDER-minx; oy=BORDER
    cl=vessel_cmds(k,ox,oy); g=shape_from(cl)
    cut=g.buffer(BORDER,resolution=32); cut=Polygon(cut.exterior)  # fill handle holes
    art=[(c,GREEN,None) for c in cl]
    # gold band: y 56..65 units, clipped to the body
    bandy=oy+(56-5)*k; bandh=9*k
    art.append((rect_cmds(-50,bandy,300,bandh),GOLD,cl[0]))
    return dict(name='01-vessel-diecut',title='Sticker 1 - Vessel die-cut',art=art,cut=cut,base=cut)
def st2():
    W,H=84.0,20.0
    cut=box(0,0,W,H).buffer(0)
    inner=rrect_cmds(BORDER,BORDER,W-2*BORDER,H-2*BORDER,(H-2*BORDER)/2)
    art=[(inner,GREEN,None)]
    k=11.2/90; vcl=vessel_cmds(k,0,0); vg=shape_from(vcl); vx0=vg.bounds[0]
    ox=BORDER+4.0-vx0; oy=(H-90*k)/2
    vcl=vessel_cmds(k,ox,oy)
    art+= [(c,PAPER,None) for c in vcl]
    art.append((rect_cmds(-50,oy+51*k,300,9*k),GOLD,vcl[0]))
    size=3.9; tx=BORDER+4.0+ (shape_from(vcl).bounds[2]-shape_from(vcl).bounds[0]) +4.0
    avail=W-BORDER-3.5-tx
    adv=text_cmds('Virtual Museum Bulgaria','alegreyasc/AlegreyaSC-Bold.ttf',None,1.0,0,0,measure=True)
    size=min(avail/adv,4.6)
    art.append((text_cmds('Virtual Museum Bulgaria','alegreyasc/AlegreyaSC-Bold.ttf',None,size,tx,H/2+size*0.28),PAPER,None))
    cutg=Polygon(shape_from([rrect_cmds(0,0,W,H,H/2)]).exterior)
    return dict(name='02-wordmark-pill',title='Sticker 2 - Wordmark pill',art=art,cut=cutg,base=cutg)
def st3():
    W,H=70.0,30.0
    cutg=Polygon(shape_from([rrect_cmds(0,0,W,H,3.5)]).exterior)
    art=[(rrect_cmds(BORDER,BORDER,W-2*BORDER,H-2*BORDER,2.0),PAPER,None)]
    art.append((rect_cmds(BORDER,19.2,W-2*BORDER,2.2),GOLD,rrect_cmds(BORDER,BORDER,W-2*BORDER,H-2*BORDER,2.0)))
    SC='alegreyasc/AlegreyaSC-Bold.ttf'
    s1=5.6
    art.append((text_cmds('Step inside',SC,None,s1,BORDER+3.5,BORDER+3.5+s1*0.72),GREEN,None))
    art.append((text_cmds('Bulgarian history',SC,None,s1,BORDER+3.5,BORDER+3.5+s1*0.72+s1*1.12),GREEN,None))
    s2=3.6
    art.append((text_cmds('Влез в българската история','alegreya/Alegreya[wght].ttf',400,s2,BORDER+3.5,25.3,lang='bg'),GREEN,None))
    return dict(name='03-slogan',title='Sticker 3 - Slogan',art=art,cut=cutg,base=cutg)
def st4a():
    D=38.0; R=D/2
    cutg=Point(R,R).buffer(R,resolution=64)
    art=[(circle_cmds(R,R,R-BORDER),GREEN,None)]
    k=19.5/90; vg=shape_from(vessel_cmds(k,0,0)); vw=vg.bounds[2]-vg.bounds[0]
    ox=R-vw/2-vg.bounds[0]; oy=R-15.5
    vcl=vessel_cmds(k,ox,oy)
    art+=[(c,PAPER,None) for c in vcl]
    art.append((rect_cmds(-50,oy+51*k,300,9*k),GOLD,vcl[0]))
    art.append((text_cmds('ПАНАГЮРИЩЕ','alegreyasc/AlegreyaSC-Bold.ttf',None,3.0,R,R+8.1,anchor='middle',lang='bg',track=0.02),PAPER,None))
    art.append((text_cmds('PANAGYURISHTE','alegreya/Alegreya[wght].ttf',700,2.45,R,R+12.0,anchor='middle',track=0.06),SOFT,None))
    return dict(name='04a-panagyurishte-badge',title='Sticker 4a - Panagyurishte badge',art=art,cut=cutg,base=cutg)

# ---------- PDF writer ----------
CUT=CMYKColorSep(0,1,0,0,spotName='CutContour',density=1)
def draw_cmds(c,cmds):
    p=c.beginPath()
    for cm in cmds:
        if cm[0]=='M': p.moveTo(*cm[1])
        elif cm[0]=='L': p.lineTo(*cm[1])
        elif cm[0]=='C': p.curveTo(*cm[1],*cm[2],*cm[3])
        elif cm[0]=='Z': p.close()
    return p
def pdf_for(items,path,page_w,page_h,trim,title,showcut=True):
    """items: list of dicts with art/cut/base and offset (dx,dy) mm. coords y-down; page origin top-left."""
    c=canvas.Canvas(path,pagesize=(page_w*PT,page_h*PT)); c.setTitle(title); c.setAuthor('Virtual Museum Bulgaria'); c.setCreator('build_stickers.py')
    c.translate(0,page_h*PT); c.scale(PT,-PT)
    def tr(cmds,dx,dy): return tf_cmds(cmds,lambda p:(p[0]+dx,p[1]+dy))
    # layer 1: artwork (bleed + art)
    c._code.append('/OC /LayerArt BDC')
    for it in items:
        dx,dy=it['dx'],it['dy']
        bl=it['cut'].buffer(BLEED,resolution=32); 
        c.setFillColor(CMYKColor(*WHITE)); c.drawPath(draw_cmds(c,tr(shape_to_cmds(bl),dx,dy)),stroke=0,fill=1)
        c.setFillColor(CMYKColor(*WHITE)); c.drawPath(draw_cmds(c,tr(shape_to_cmds(it['cut']),dx,dy)),stroke=0,fill=1)
        for cmds,col,clip in it['art']:
            c.saveState()
            if clip is not None:
                c.clipPath(draw_cmds(c,tr(clip,dx,dy)),stroke=0,fill=0)
            c.setFillColor(CMYKColor(*col)); c.drawPath(draw_cmds(c,tr(cmds,dx,dy)),stroke=0,fill=1)
            c.restoreState()
    c._code.append('EMC')
    # layer 2: cut contour (spot colour CutContour, 0.25pt equivalent hairline)
    c._code.append('/OC /LayerCut BDC')
    for it in (items if showcut else []):
        c.setStrokeColor(CUT); c.setLineWidth(0.25/PT*1.0)
        c.drawPath(draw_cmds(c,tr(shape_to_cmds(it['cut']),it['dx'],it['dy'])),stroke=1,fill=0)
    c._code.append('EMC')
    c.showPage(); c.save()
    # add optional content groups + boxes
    pdf=pikepdf.open(path,allow_overwriting_input=True)
    ocg1=pdf.make_indirect(pikepdf.Dictionary(Type=pikepdf.Name.OCG,Name=pikepdf.String('Artwork')))
    ocg2=pdf.make_indirect(pikepdf.Dictionary(Type=pikepdf.Name.OCG,Name=pikepdf.String('CutContour')))
    pdf.Root.OCProperties=pikepdf.Dictionary(OCGs=[ocg1,ocg2],D=pikepdf.Dictionary(Order=[ocg1,ocg2],ON=[ocg1,ocg2]))
    pg=pdf.pages[0]
    res=pg.Resources
    res.Properties=pikepdf.Dictionary(LayerArt=ocg1,LayerCut=ocg2)
    x0,y0,x1,y1=trim  # mm, y-down
    H=page_h
    rect=lambda a,b,cc,d:[a*PT,(H-d)*PT,cc*PT,(H-b)*PT]
    pg.TrimBox=pikepdf.Array(rect(x0,y0,x1,y1))
    pg.BleedBox=pikepdf.Array(rect(max(0,x0-BLEED),max(0,y0-BLEED),min(page_w,x1+BLEED),min(page_h,y1+BLEED)))
    pdf.save(path)

def build_single(st):
    g=st['cut']; minx,miny,maxx,maxy=g.bounds
    margin=BLEED+2
    pw=maxx-minx+2*margin; ph=maxy-miny+2*margin
    st['dx']=margin-minx; st['dy']=margin-miny
    d=f"{OUT}/{st['name']}"; os.makedirs(d,exist_ok=True)
    pdf_for([st],f"{d}/{st['name']}.pdf",pw,ph,(margin,margin,margin+maxx-minx,margin+maxy-miny),st['title'])
    # SVG (artwork + cut) for editing
    svg=[f'<svg xmlns="http://www.w3.org/2000/svg" width="{pw:.2f}mm" height="{ph:.2f}mm" viewBox="0 0 {pw:.3f} {ph:.3f}"><title>{st["title"]}</title>']
    svg.append(f'<g id="Artwork" transform="translate({st["dx"]:.3f} {st["dy"]:.3f})">')
    svg.append(f'<path fill="#fff" d="{cmds_svg(shape_to_cmds(g.buffer(BLEED,resolution=32)))}"/><path fill="#fff" d="{cmds_svg(shape_to_cmds(g))}"/>')
    def rgb(col):
        c,m,y,k=col; return '#%02x%02x%02x'%tuple(round(255*(1-v)*(1-k)) for v in (c,m,y))
    for i,(cmds,col,clip) in enumerate(st['art']):
        if clip is not None:
            svg.append(f'<clipPath id="c{i}"><path d="{cmds_svg(clip)}"/></clipPath><path clip-path="url(#c{i})" fill="{rgb(col)}" d="{cmds_svg(cmds)}"/>')
        else: svg.append(f'<path fill="{rgb(col)}" d="{cmds_svg(cmds)}"/>')
    svg.append('</g>')
    svg.append(f'<g id="CutContour" transform="translate({st["dx"]:.3f} {st["dy"]:.3f})"><path fill="none" stroke="#ff00ff" stroke-width="0.25" d="{cmds_svg(shape_to_cmds(g))}"/></g></svg>')
    open(f"{d}/{st['name']}.svg",'w',encoding='utf8').write(''.join(svg))
    return dict(name=st['name'],w=maxx-minx,h=maxy-miny,pdf=f"{d}/{st['name']}.pdf")

def build_sheet(sts,copies=5):
    items=[];gap=6.0;margin=BLEED+5;maxw=250.0
    x=margin;y=margin;rowh=0
    for st in sts:
        for n in range(copies):
            minx,miny,maxx,maxy=st['cut'].bounds; w=maxx-minx; h=maxy-miny
            if x+w+margin>maxw: x=margin;y+=rowh+gap;rowh=0
            it=dict(st); it['dx']=x-minx; it['dy']=y-miny; items.append(it)
            x+=w+gap; rowh=max(rowh,h)
    ph=y+rowh+margin; pw=maxw
    os.makedirs(f'{OUT}/sheet',exist_ok=True)
    pdf_for(items,f'{OUT}/sheet/sticker-sheet-20.pdf',pw,ph,(0,0,pw,ph),'Sticker sheet - 20 pcs')
    return pw,ph,len(items)
if __name__=='__main__':
    sts=[st1(),st2(),st3(),st4a()]
    info=[build_single(s) for s in sts]
    for i in info: print(f"{i['name']}: cut size {i['w']:.1f} x {i['h']:.1f} mm")
    pw,ph,n=build_sheet(sts); print(f'sheet {pw:.0f} x {ph:.0f} mm, {n} stickers; area {pw*ph/1e6:.3f} m2')
    print('CMYK',json.dumps(dict(green=GREEN,gold=GOLD,paper=PAPER,soft=SOFT)))
