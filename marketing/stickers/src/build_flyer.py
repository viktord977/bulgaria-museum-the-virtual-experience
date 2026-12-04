import sys,os; sys.path.insert(0,'C:/Sticker/marketing/stickers/src')
from build_stickers import *
import qrcode, pypdfium2 as pdfium
URL='https://github.com/viktord977/bulgaria-museum-the-virtual-experience'
SC='alegreyasc/AlegreyaSC-Bold.ttf'; AL='alegreya/Alegreya[wght].ttf'
DARK=GREEN; INK=(0,0,0,1)
art=[]   # (cmds,color,clip)
def T(txt,file,w,size,x,y,anchor='start',lang='en',col=DARK,track=0.0,maxw=None):
    if maxw:
        adv=text_cmds(txt,file,w,size,0,0,lang=lang,track=track,measure=True)
        if adv>maxw: size*=maxw/adv
    art.append((text_cmds(txt,file,w,size,x,y,anchor=anchor,lang=lang,track=track),col,None)); return size
def wrap(txt,file,w,size,width,lang):
    words=txt.split(); lines=[]; cur=''
    for wd in words:
        t=(cur+' '+wd).strip()
        if text_cmds(t,file,w,size,0,0,lang=lang,measure=True)<=width: cur=t
        else: lines.append(cur); cur=wd
    lines.append(cur); return lines
def P(txt,file,w,size,x,y,width,lang,lead=1.38,col=DARK):
    for i,l in enumerate(wrap(txt,file,w,size,width,lang)): T(l,file,w,size,x,y+i*size*lead,lang=lang,col=col)
    return len(wrap(txt,file,w,size,width,lang))
# ---- header block
art.append((rrect_cmds(10,10,190,88,4),DARK,None))
k=34/90; vg=shape_from(vessel_cmds(k,0,0)); vw=vg.bounds[2]-vg.bounds[0]
vcl=vessel_cmds(k,105-vw/2-vg.bounds[0],19)
art+=[(c,PAPER,None) for c in vcl]
art.append((rect_cmds(0,19+51*k,300,9*k),GOLD,vcl[0]))
T('Virtual Museum Bulgaria',SC,None,12,105,73,'middle',col=PAPER,maxw=165)
T('Виртуален музей България',SC,None,8,105,85,'middle','bg',col=SOFT,maxw=150)
art.append((rect_cmds(85,89,40,0.9),GOLD,None))
# ---- headline
T('Step inside',SC,None,14,12,121)
T('Bulgarian history.',SC,None,14,12,136)
T('Влез в българската история.',AL,700,8.6,12,148,lang='bg')
# ---- description
n=P('An interactive VR museum of Bulgarian history for Meta Quest 2, with narration in Bulgarian and English.',AL,400,4.4,12,160,186,'en')
P('Интерактивен VR музей на българската история за Meta Quest 2, с разказ на български и английски.',AL,400,4.1,12,160+n*4.4*1.38+2.5,186,'bg',col=(0.65,0.35,0.5,0.55))
# ---- halls
halls=[('The Defence of Shipka Peak','Защитата на връх Шипка'),('The Panagyurishte Treasure','Панагюрското съкровище'),('Bulgaria in the Second World War','България през Втората световна война')]
cw=(190-2*4)/3
for i,(en,bg) in enumerate(halls):
    x=10+i*(cw+4); y=188
    art.append((rrect_cmds(x,y,cw,34,3),SOFT,None))
    art.append((circle_cmds(x+8,y+8,4.2),GOLD,None))
    T(str(i+1),AL,700,5,x+8,y+9.9,'middle',col=PAPER)
    T('Hall %d · Зала %d'%(i+1,i+1),SC,None,3.4,x+14,y+9.2,col=DARK,lang='bg')
    ln=P(en,AL,700,4.4,x+4,y+17.5,cw-8,'en')
    P(bg,AL,400,3.9,x+4,y+17.5+ln*4.4*1.3+1.2,cw-8,'bg')
# ---- CTA
q=qrcode.QRCode(error_correction=qrcode.constants.ERROR_CORRECT_M,border=0,box_size=1); q.add_data(URL); q.make(fit=True)
m=q.get_matrix(); N=len(m); qs=34.0; mod=qs/N; qx,qy=17,232
art.append((rrect_cmds(10,228,190,56,4),PAPER,None))
art.append((rect_cmds(qx-3,qy-3+1,qs+6,qs+6),WHITE,None))
sq=unary_union([box(qx+c*mod,qy+1+r*mod,qx+(c+1)*mod,qy+1+(r+1)*mod) for r in range(N) for c in range(N) if m[r][c]])
art.append((shape_to_cmds(sq),INK,None))
tx=qx+qs+10
T('Find it on GitHub',SC,None,7.2,tx,243,maxw=200-tx-6)
T('Намери го в GitHub',SC,None,5.4,tx,252,lang='bg',col=GREEN,maxw=200-tx-6)
art.append((rect_cmds(tx,255,24,0.8),GOLD,None))
n2=P('Open source. Runs on a Windows PC with a Meta Quest 2 (Quest Link or Air Link).',AL,400,3.7,tx,261,200-tx-6,'en')
P('С отворен код. За Windows компютър и Meta Quest 2 (Quest Link или Air Link).',AL,400,3.5,tx,261+n2*3.7*1.38+1.5,200-tx-6,'bg')
# ---- footer
T('ЧПГДН „СофтУни Будител“  ·  Yavor Yavorov Nikolov  ·  Viktor Ramakrishna Devanathan',AL,400,3.2,105,290,'middle','bg',maxw=186)
def write(path,scale,w,h,title):
    c=canvas.Canvas(path,pagesize=(w*PT,h*PT)); c.setTitle(title); c.setAuthor('Virtual Museum Bulgaria')
    c.translate(0,h*PT); c.scale(PT*scale,-PT*scale)
    for cmds,col,clip in art:
        c.saveState()
        if clip is not None: c.clipPath(draw_cmds(c,clip),stroke=0,fill=0)
        c.setFillColor(CMYKColor(*col)); c.drawPath(draw_cmds(c,cmds),stroke=0,fill=1); c.restoreState()
    c.showPage(); c.save()
OUTD='C:/Sticker/marketing/flyer'
write(OUTD+'/VMB-flyer-A4.pdf',1,210,297,'VMB flyer A4')
write(OUTD+'/VMB-flyer-A3.pdf',2**0.5,297,420,'VMB flyer A3')
for n_ in ('A4','A3'):
    pdfium.PdfDocument(f'{OUTD}/VMB-flyer-{n_}.pdf')[0].render(scale=(150 if n_=='A3' else 200)/72).to_pil().save(f'{OUTD}/VMB-flyer-{n_}-preview.png')
print('QR modules',N)
