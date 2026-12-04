import sys; sys.path.insert(0,'C:/Sticker/marketing/stickers/src')
from build_stickers import *
import pypdfium2 as pdfium
sts={s['name']:s for s in (st1(),st2(),st3(),st4a())}
V,P,S,B=sts['01-vessel-diecut'],sts['02-wordmark-pill'],sts['03-slogan'],sts['04a-panagyurishte-badge']
GAP=4.0; M=6.0; items=[]
def put(st,x,y):
    it=dict(st); b=st['cut'].bounds; it['dx']=x-b[0]; it['dy']=y-b[1]; items.append(it); return b[2]-b[0], b[3]-b[1]
y=M
def row(seq,y):
    x=M; h=0
    for st in seq:
        w,hh=put(st,x,y); x+=w+GAP; h=max(h,hh)
    return h
y+=row([V]*5,y)+GAP
y+=row([B]*5+[S],y)+GAP
y+=row([S]*3,y)+GAP
y+=row([P]*3,y)+GAP
y+=row([P]*2+[S],y)
print('count',len(items),'used height',round(y,1),'of 210; bottom margin',round(210-y,1))
out='C:/Sticker/marketing/stickers/draft-layout/A4-sticker-sheet-DRAFT.pdf'
pdf_for(items,out,297,210,(0,0,297,210),'DRAFT A4 layout (20 stickers)')
im=pdfium.PdfDocument(out)[0].render(scale=200/72).to_pil(); im.save(out[:-4]+'-preview.png'); print(im.size)
