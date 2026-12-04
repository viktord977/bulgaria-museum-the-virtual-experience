import sys,json,os; sys.path.insert(0,'C:/Sticker/marketing/stickers/src')
from build_stickers import *
from shapely.affinity import rotate as srot, translate as _tr
import pypdfium2 as pdfium
sts={'V':st1(),'P':st2(),'S':st3(),'B':st4a()}
for s_ in sts.values(): s_['cut']=s_['cut'].buffer(1.0,resolution=32)  # 2 mm -> 3 mm white border, artwork untouched
def rotated(st):
    f=lambda p:(-p[1],p[0])   # 90 deg
    it=dict(st); it['cut']=srot(st['cut'],90,origin=(0,0))
    # verify mapping matches shapely (x,y)->(-y,x)
    it['art']=[(tf_cmds(c,f),col,(tf_cmds(cl,f) if cl is not None else None)) for c,col,cl in st['art']]
    return it
lay=json.load(open('C:/Sticker/marketing/stickers/src/layout.json'))
M=5.5; items=[]
for k,x,y,w,h,r in lay:
    it=rotated(sts[k]) if r else dict(sts[k]); b=it['cut'].bounds
    it['dx']=M+x-b[0]; it['dy']=M+y-b[1]; items.append(it)
bs=[(it['cut'].bounds[0]+it['dx'],it['cut'].bounds[1]+it['dy'],it['cut'].bounds[2]+it['dx'],it['cut'].bounds[3]+it['dy']) for it in items]
print(len(items),'min x',round(min(b[0] for b in bs),1),'max x',round(max(b[2] for b in bs),1),'min y',round(min(b[1] for b in bs),1),'max y',round(max(b[3] for b in bs),1))
from itertools import combinations
print('min gap',round(min(_tr(items[i]['cut'],items[i]['dx'],items[i]['dy']).distance(_tr(items[j]['cut'],items[j]['dx'],items[j]['dy'])) for i,j in combinations(range(20),2)),2))
out='C:/Sticker/marketing/FLASH-DRIVE/stickers-3mm-border'; os.makedirs(out,exist_ok=True)
a=out+'/VMB-stickers-A4-PRINT-with-cutguides.pdf'; b=out+'/VMB-stickers-A4-artwork-only.pdf'
pdf_for(items,a,297,210,(0,0,297,210),'VMB stickers x20 A4 (with cut guides)',True)
pdf_for(items,b,297,210,(0,0,297,210),'VMB stickers x20 A4 (artwork only)',False)
for f in (a,b): pdfium.PdfDocument(f)[0].render(scale=300/72).to_pil().save(f[:-4]+'-preview.png')
