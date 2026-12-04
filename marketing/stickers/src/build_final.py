import sys,shutil,os; sys.path.insert(0,'C:/Sticker/marketing/stickers/src')
from build_stickers import *
import pypdfium2 as pdfium
sts={s['name']:s for s in (st1(),st2(),st3(),st4a())}
V,P,S,B=sts['01-vessel-diecut'],sts['02-wordmark-pill'],sts['03-slogan'],sts['04a-panagyurishte-badge']
GAP=4.0; M=6.0; items=[]; maxx=0
def put(st,x,y):
    it=dict(st); b=st['cut'].bounds; it['dx']=x-b[0]; it['dy']=y-b[1]; items.append(it); return b[2]-b[0], b[3]-b[1]
def row(seq,y):
    global maxx
    x=M; h=0
    for st in seq:
        w,hh=put(st,x,y); x+=w+GAP; h=max(h,hh)
    maxx=max(maxx,x-GAP); return h
y=M
for seq in ([V]*5,[B]*5+[S],[S]*3,[P]*3,[P]*2+[S]):
    y+=row(seq,y)+GAP
y-=GAP
print('count',len(items),'right edge',round(maxx,1),'of 297; bottom',round(y,1),'of 210')
assert len(items)==20 and maxx<=297-5 and y<=210-5
out='C:/Sticker/marketing/FLASH-DRIVE/stickers'; os.makedirs(out,exist_ok=True)
a=out+'/VMB-stickers-A4-PRINT-with-cutguides.pdf'; b=out+'/VMB-stickers-A4-artwork-only.pdf'
pdf_for(items,a,297,210,(0,0,297,210),'VMB stickers x20 A4 (with cut guides)',True)
pdf_for(items,b,297,210,(0,0,297,210),'VMB stickers x20 A4 (artwork only)',False)
for f in (a,b):
    pdfium.PdfDocument(f)[0].render(scale=300/72).to_pil().save(f[:-4]+'-preview.png')
