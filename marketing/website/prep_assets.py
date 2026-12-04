"""One-off asset preparation: fonts (subset woff2), images (webp), OG image, favicons. Run from website/."""
import os, shutil, subprocess, sys
from PIL import Image, ImageDraw, ImageFont, ImageEnhance
HERE=os.path.dirname(os.path.abspath(__file__)); S=HERE+'/src/assets'
FONTDIR='C:/Users/vikto/.cache/brand-identity/fonts/google/ofl/'
# ---- fonts: Latin + Cyrillic subset, woff2
uni='U+0020-007E,U+00A0-00FF,U+0400-045F,U+0490-0491,U+2010-2015,U+2018-201E,U+2022,U+2026,U+20AC,U+2116,U+2192'
for src,out,var in (('alegreyasc/AlegreyaSC-Bold.ttf','AlegreyaSC-Bold.woff2',None),('alegreya/Alegreya[wght].ttf','Alegreya-var.woff2',None)):
    subprocess.run([sys.executable,'-m','fontTools.subset',FONTDIR+src,f'--unicodes={uni}','--flavor=woff2','--layout-features=*',f'--output-file={S}/fonts/{out}'],check=True)
# ---- images
M='C:/Sticker/marketing/references/user-repo/docmedia/word/media/'
names={'image1':'menu','image2':'hub','image3':'shipka','image4':'treasure','image5':'ww2','image6':'rescue'}
for k,v in names.items():
    im=Image.open(M+k+'.jpeg').convert('RGB')
    for w in (600,1200):
        r=im.resize((w,round(im.height*w/im.width)),Image.LANCZOS) if w<im.width else im
        r.save(f'{S}/img/{v}-{w}.webp',quality=82,method=6)
    im.save(f'{S}/img/{v}-full.jpg',quality=88)   # kept for OG/preview use only
# hero: treasure hall (chandeliers), wide crop kept from the original frame
# ---- OG image 1200x630
bg=Image.new('RGB',(1200,630),(10,14,12))
hero=Image.open(M+'image4.jpeg').convert('RGB').resize((1200,675),Image.LANCZOS).crop((0,22,1200,652)).resize((1200,630))
hero=ImageEnhance.Brightness(hero).enhance(0.55); bg.paste(hero,(0,0))
d=ImageDraw.Draw(bg,'RGBA'); d.rectangle((0,0,720,630),fill=(10,14,12,215))
sc=ImageFont.truetype(FONTDIR+'alegreyasc/AlegreyaSC-Bold.ttf',70); sm=ImageFont.truetype(FONTDIR+'alegreyasc/AlegreyaSC-Bold.ttf',34)
d.text((64,170),'Виртуален музей',font=sc,fill=(242,241,236)); d.text((64,250),'България',font=sc,fill=(242,241,236))
d.rectangle((64,350,64+90,353),fill=(182,141,44))
d.text((64,380),'Virtual Museum Bulgaria',font=sm,fill=(170,179,173))
d.text((64,430),'Преживей българската история във VR',font=ImageFont.truetype(FONTDIR+'alegreya/Alegreya[wght].ttf',30),fill=(242,241,236))
bg.save(S+'/img/og-image.jpg',quality=88)
# ---- favicons
shutil.copy('C:/Sticker/marketing/brand/final-B/logo-en/app-icon-512.png',S+'/apple-touch-icon.png')
Image.open('C:/Sticker/marketing/brand/final-B/logo-en/app-icon-512.png').resize((180,180),Image.LANCZOS).save(S+'/apple-touch-icon.png')
Image.open('C:/Sticker/marketing/brand/final-B/logo-en/app-icon-512.png').resize((192,192),Image.LANCZOS).save(S+'/icon-192.png')
print(os.listdir(S+'/img'),os.listdir(S+'/fonts'))
