import sys
sys.stdout.reconfigure(encoding='utf8')
G='#12302a'; GOLD='#a77a14'; PAPER='#eef2ef'; INK='#0d221d'
VES="M34 6H66L61 13C57 18 56 27 62 36C78 44 80 66 70 80C66 86 63 88 61 90L65 95H35L39 90C37 88 34 86 30 80C20 66 22 44 38 36C44 27 43 18 39 13Z"
HR="M55 14C82 5 92 31 72 47L64 40C75 30 71 21 54 23Z"
HL="M45 14C18 5 8 31 28 47L36 40C25 30 29 21 46 23Z"
BAND='<clipPath id="vc{n}"><path d="%s"/></clipPath><rect x="0" y="56" width="100" height="9" fill="%s" clip-path="url(#vc{n})"/>'%(VES,GOLD)
def vessel(fill,n,band=True,x=0,y=0,s=1):
    return f'<g transform="translate({x} {y}) scale({s})"><path d="{VES}" fill="{fill}"/><path d="{HR}" fill="{fill}"/><path d="{HL}" fill="{fill}"/>'+(BAND.replace('{n}',str(n)) if band else '')+'</g>'
def card(inner,w,h,label,sub):
    return f'<div class="c"><svg width="{w}" height="{h}" viewBox="0 0 {w} {h}">{inner}</svg><div class="l"><b>{label}</b><br>{sub}</div></div>'
# border helper: white die-cut border via thick white stroke below shape
def bordered(path_d,fill,bw=9,extra=''):
    return f'<path d="{path_d}" fill="#fff" stroke="#fff" stroke-width="{bw*2}" stroke-linejoin="round"/><path d="{path_d}" fill="{fill}"/>'+extra
out=[]
# S1 vessel die cut (viewBox 130x140)
s1=f'<g transform="translate(15 10) scale(1.1)"><path d="{VES}" fill="#fff" stroke="#fff" stroke-width="16" stroke-linejoin="round"/><path d="{HR}" fill="#fff" stroke="#fff" stroke-width="16" stroke-linejoin="round"/><path d="{HL}" fill="#fff" stroke="#fff" stroke-width="16" stroke-linejoin="round"/></g>'+vessel(G,1,True,15,10,1.1)
out.append(card(s1,130,135,'1 · Vessel die-cut','Hero. Silhouette contour, ~60 mm tall'))
# S2 wordmark pill
s2=f'<rect x="4" y="4" width="412" height="92" rx="46" fill="#fff"/><rect x="12" y="12" width="396" height="76" rx="38" fill="{G}"/>'+vessel('#eef2ef',2,True,36,22,.56)+'<text x="106" y="63" font-family="Alegreya SC" font-weight="700" font-size="24" fill="#eef2ef" letter-spacing=".3">Virtual Museum Bulgaria</text>'
out.append(card(s2,420,100,'2 · Wordmark pill','Kiss-cut, laptop/phone, ~80 × 22 mm'))
# S3 slogan bilingual
s3=f'<rect x="4" y="4" width="312" height="132" rx="14" fill="#fff"/><rect x="10" y="10" width="300" height="120" rx="9" fill="{PAPER}"/><rect x="10" y="94" width="300" height="9" fill="{GOLD}"/>'+'<text x="26" y="48" font-family="Alegreya SC" font-weight="700" font-size="25" fill="%s">Step inside</text><text x="26" y="77" font-family="Alegreya SC" font-weight="700" font-size="25" fill="%s">Bulgarian history</text>'%(G,G)+f'<text x="26" y="122" font-family="Alegreya" font-weight="400" font-size="16" fill="{G}">Влез в българската история</text>'
out.append(card(s3,320,140,'3 · Slogan','Type-led, bilingual, rounded rectangle ~70 × 30 mm'))
# S4 hall badges
def badge(inner,lab,sub,n):
    return f'<circle cx="62" cy="62" r="60" fill="#fff"/><circle cx="62" cy="62" r="54" fill="{G}"/><circle cx="62" cy="62" r="48" fill="none" stroke="{GOLD}" stroke-width="2"/>{inner}<text x="62" y="97" text-anchor="middle" font-family="Alegreya SC" font-weight="700" font-size="9" fill="{PAPER}" letter-spacing=".6">{lab}</text><text x="62" y="108" text-anchor="middle" font-family="Alegreya" font-size="6.5" fill="#b9c7bf">{sub}</text>'
peak='<path d="M30 76 L52 40 L62 54 L74 34 L94 76Z" fill="#eef2ef"/><rect x="71.5" y="22" width="5" height="14" fill="#eef2ef"/><rect x="69.5" y="20" width="9" height="3" fill="#eef2ef"/><rect x="30" y="76" width="64" height="2.5" fill="%s"/>'%GOLD
frame='<g fill="none" stroke="#eef2ef" stroke-width="3"><path d="M36 38v-8h8M88 38v-8h-8M36 72v8h8M88 72v8h-8"/></g><rect x="46" y="42" width="32" height="26" fill="#eef2ef" opacity=".9"/><rect x="46" y="58" width="32" height="2.5" fill="%s"/>'%GOLD
b1=badge(vessel('#eef2ef',3,True,44,22,.4),'ПАНАГЮРИЩЕ','PANAGYURISHTE',3)
b2=badge(peak,'ШИПКА','SHIPKA',4)
b3=badge(frame,'ЗАЛА III','ROOM III · ARCHIVE',5)
out.append(card(b1,124,124,'4a · Hall badge','Panagyurishte'))
out.append(card(b2,124,124,'4b · Hall badge','Shipka (tower on the peak, abstracted)'))
out.append(card(b3,124,124,'4c · Hall badge','WWII hall as an archive frame — no weapons. Your call.'))
# S5 VR visor
s5=f'<rect x="4" y="14" width="272" height="112" rx="48" fill="#fff"/><rect x="12" y="22" width="256" height="96" rx="40" fill="{G}"/><rect x="34" y="38" width="212" height="64" rx="28" fill="{PAPER}"/>'+vessel(G,6,True,110,38,.64)+f'<rect x="12" y="22" width="256" height="6" rx="3" fill="{GOLD}" opacity="0"/>'
out.append(card(s5,280,140,'5 · Headset','Vessel seen through a VR visor. Die-cut, ~75 × 38 mm'))
# S6 visitor pass
s6=f'<rect x="4" y="4" width="212" height="300" rx="14" fill="#fff"/><path d="M12 12h196a4 4 0 0 1 4 4v276a4 4 0 0 1-4 4H12a4 4 0 0 1-4-4V16a4 4 0 0 1 4-4Z" fill="{PAPER}"/><circle cx="110" cy="38" r="10" fill="#fff" stroke="{G}" stroke-width="2"/><rect x="8" y="196" width="204" height="10" fill="{GOLD}"/>'+vessel(G,7,True,70,66,1.0)+f'<text x="110" y="240" text-anchor="middle" font-family="Alegreya SC" font-weight="700" font-size="21" fill="{G}">Visitor pass</text><text x="110" y="262" text-anchor="middle" font-family="Alegreya" font-size="16" fill="{G}">Пропуск за посетител</text><text x="110" y="284" text-anchor="middle" font-family="Alegreya" font-size="12" fill="{G}" letter-spacing="2">№ 001 · VR</text>'
out.append(card(s6,220,308,'6 · Visitor pass','Museum-ticket sticker, ~55 × 78 mm'))
html=f'''<html><head><meta charset="utf8"><style>@font-face{{font-family:'Alegreya SC';font-weight:700;src:url('file:///C:/Users/vikto/.cache/brand-identity/fonts/google/ofl/alegreyasc/AlegreyaSC-Bold.ttf')}}@font-face{{font-family:'Alegreya';font-weight:100 900;src:url('file:///C:/Users/vikto/.cache/brand-identity/fonts/google/ofl/alegreya/Alegreya[wght].ttf')}}.c svg{{zoom:1.5}}body{{margin:0;background:#d6dbd7;width:1700px;font:13px system-ui;color:#12302a}}h1{{font:700 26px 'Alegreya SC';margin:22px 36px 2px}}p{{margin:0 36px 14px;color:#445}}.g{{display:flex;flex-wrap:wrap;gap:30px 40px;padding:10px 36px;align-items:flex-end}}.c svg{{filter:drop-shadow(0 3px 5px rgba(0,0,0,.28));display:block}}.l{{margin-top:8px;max-width:420px;line-height:1.35}}.dark{{background:#20262b;margin:14px 36px;border-radius:18px;padding:20px;display:flex;gap:40px;align-items:center}}.dark .l{{color:#c6ccd0}}</style></head><body>
<h1>Sticker collection — concept preview (direction B, Vessel)</h1><p>Previews only: white die-cut border is shown; sizes are proposed, not final. Text will be outlined for production.</p><div class="g">{''.join(out[:3])}</div><div class="g">{''.join(out[3:6])}</div><div class="g">{''.join(out[6:])}</div></body></html>'''
open('concepts.html','w',encoding='utf8').write(html)
