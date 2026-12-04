import qrcode, io, sys
sys.stdout.reconfigure(encoding='utf8')
URL='https://github.com/viktord977/bulgaria-museum-the-virtual-experience'
q=qrcode.QRCode(error_correction=qrcode.constants.ERROR_CORRECT_M,border=0,box_size=1); q.add_data(URL); q.make(fit=True)
m=q.get_matrix(); N=len(m)
runs=[]
for r,row in enumerate(m):
    c=0
    while c<N:
        if row[c]:
            s=c
            while c<N and row[c]: c+=1
            runs.append(f'M{s} {r}h{c-s}v1h-{c-s}z')
        else: c+=1
qr_path=''.join(runs)
F='file:///C:/Users/vikto/.cache/brand-identity/fonts/google/ofl/'
VES="M34 6H66L61 13C57 18 56 27 62 36C78 44 80 66 70 80C66 86 63 88 61 90L65 95H35L39 90C37 88 34 86 30 80C20 66 22 44 38 36C44 27 43 18 39 13Z"
HR="M55 14C82 5 92 31 72 47L64 40C75 30 71 21 54 23Z"
HL="M45 14C18 5 8 31 28 47L36 40C25 30 29 21 46 23Z"
html=f'''<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><title>Virtual Museum Bulgaria - flyer A4</title>
<style>
@font-face{{font-family:"AlegreyaSC";src:url("{F}alegreyasc/AlegreyaSC-Bold.ttf");font-weight:700}}
@font-face{{font-family:"Alegreya";src:url("{F}alegreya/Alegreya[wght].ttf");font-weight:400 900}}
@page{{size:210mm 297mm;margin:0}}
:root{{--green:#142A24;--green2:#1B362E;--cream:#FAF8F3;--parch:#F5F2EA;--gold:#B68D2C;--gold2:#C69B35;--ink:#121A17}}
*{{box-sizing:border-box;margin:0;padding:0}}
html,body{{background:#d8d6cf}}
.page{{position:relative;width:210mm;height:297mm;background:var(--cream);overflow:hidden;font-family:"Alegreya",serif;color:var(--ink);font-variant-numeric:lining-nums}}
.abs{{position:absolute}}
.panel{{left:9mm;top:9mm;width:192mm;height:161mm;background:var(--green);overflow:hidden}}
.panel svg.art{{position:absolute;left:0;top:0}}
.sc{{font-family:"AlegreyaSC",serif;font-weight:700}}
.lock{{left:25.5mm;top:12.2mm;color:var(--cream)}}
.lock .en{{font-size:4.9mm;line-height:1}}
.lock .bg{{font-size:3.7mm;line-height:1;margin-top:1.6mm;color:var(--gold2);font-weight:500}}
h1{{left:12mm;top:30mm;font-size:18.6mm;line-height:.98;color:var(--cream);letter-spacing:.002em}}
.hbg{{left:12mm;top:112mm;font-size:8.6mm;font-weight:700;color:var(--cream);line-height:1.1}}
.sub{{left:12mm;width:132mm;color:var(--cream)}}
.sub.en{{top:125.5mm;font-size:4.35mm;line-height:1.36}}
.sub.bg{{top:141.2mm;font-size:3.95mm;line-height:1.36;color:#CFCCBD}}
.halls{{left:9mm;top:179mm;width:192mm;display:flex}}
.hall{{width:64mm;padding:0 6mm 0 6mm;border-left:.25mm solid var(--gold)}}
.hall:first-child{{border-left:0;padding-left:3mm}}
.hall .n{{font-size:15mm;line-height:.8;color:var(--gold);font-weight:700}}
.hall .lab{{font-size:3.1mm;line-height:1;margin-top:2.2mm;color:#4a5550}}
.hall .e{{font-size:5.1mm;line-height:1.14;font-weight:700;margin-top:2mm;color:var(--green)}}
.hall .b{{font-size:4.3mm;line-height:1.2;margin-top:1.4mm;color:#2c3833}}
.rule{{left:12mm;width:186mm;height:.25mm;background:var(--gold)}}
.qr{{left:12mm;top:230mm;width:40.5mm;height:40.5mm;background:#fff;border:.25mm solid var(--gold);padding:4.2mm}}
.qr svg{{display:block;width:100%;height:100%;shape-rendering:crispEdges}}
.qcap{{left:12mm;top:271.2mm;width:40.5mm;text-align:center;font-size:2.9mm;line-height:1.2;color:#2c3833}}
.cta{{left:60mm;top:229.5mm;width:138mm}}
.cta .h{{font-size:8mm;line-height:1;color:var(--green)}}
.cta .h2{{font-size:5.6mm;line-height:1;margin-top:2.2mm;color:var(--green2)}}
.cta .g{{width:22mm;height:.5mm;background:var(--gold);margin:3.6mm 0 3.2mm}}
.cta .p{{font-size:4mm;line-height:1.32;color:var(--ink)}}
.cta .pb{{font-size:3.7mm;line-height:1.32;color:#2c3833;margin-top:1.6mm}}
.foot{{left:12mm;width:186mm;top:285.6mm;text-align:center;font-size:3mm;line-height:1;color:#2c3833}}
</style></head><body><div class="page">
<div class="abs panel">
 <svg class="art" width="192mm" height="161mm" viewBox="0 0 192 161" xmlns="http://www.w3.org/2000/svg">
  <defs><clipPath id="body"><path d="{VES}" transform="translate(40 6) scale(1.7) translate(0 -5)"/></clipPath></defs>
  <g transform="translate(40 6) scale(1.7) translate(0 -5)" fill="#1B362E"><path d="{VES}"/><path d="{HR}"/><path d="{HL}"/></g>
  <rect x="0" y="99.9" width="192" height=".5" fill="#C69B35"/>
  <rect x="0" y="92.7" width="192" height="15.3" fill="#B68D2C" clip-path="url(#body)"/>
  <rect x="3.6" y="3.6" width="184.8" height="153.8" fill="none" stroke="#C69B35" stroke-width=".25" opacity=".85"/>
  <g transform="translate(12 11.2) scale(.13) translate(-8 -5)"><g fill="#FAF8F3"><path d="{VES}"/><path d="{HR}"/><path d="{HL}"/></g><rect x="0" y="56" width="100" height="9" fill="#B68D2C" clip-path="url(#sb)"/></g>
  <defs><clipPath id="sb"><path d="{VES}"/></clipPath></defs>
 </svg>
 <div class="abs lock"><div class="en sc">Virtual Museum Bulgaria</div><div class="bg sc">Виртуален музей България</div></div>
 <h1 class="abs sc">Step inside<br>Bulgarian<br>history.</h1>
 <div class="abs hbg" lang="bg">Влез в българската история.</div>
 <p class="abs sub en" lang="en">An interactive VR museum for Meta Quest 2. Walk three halls, lift a vessel in your hands and hear the story in Bulgarian or English.</p>
 <p class="abs sub bg" lang="bg">Интерактивен VR музей за Meta Quest 2. Обиколи три зали, повдигни съд в ръцете си и чуй разказа на български или английски.</p>
</div>
<div class="abs halls">
 <div class="hall"><div class="n">1</div><div class="lab" lang="bg">Hall 1 · Зала 1</div><div class="e">The Defence of Shipka Peak</div><div class="b" lang="bg">Защитата на връх Шипка</div></div>
 <div class="hall"><div class="n">2</div><div class="lab" lang="bg">Hall 2 · Зала 2</div><div class="e">The Panagyurishte Treasure</div><div class="b" lang="bg">Панагюрското съкровище</div></div>
 <div class="hall"><div class="n">3</div><div class="lab" lang="bg">Hall 3 · Зала 3</div><div class="e">Bulgaria in the Second World War</div><div class="b" lang="bg">България през Втората световна война</div></div>
</div>
<div class="abs rule" style="top:224.5mm"></div>
<div class="abs qr"><svg viewBox="0 0 {N} {N}" xmlns="http://www.w3.org/2000/svg" role="img" aria-label="QR code: GitHub repository"><path fill="#000" d="{qr_path}"/></svg></div>
<div class="abs qcap" lang="bg">Scan · Сканирай</div>
<div class="abs cta">
 <div class="h sc">Find it on GitHub</div>
 <div class="h2 sc" lang="bg">Намери го в GitHub</div>
 <div class="g"></div>
 <p class="p" lang="en">Open source. Runs on a Windows PC with a Meta Quest 2 (Quest Link or Air Link).</p>
 <p class="pb" lang="bg">С отворен код. За Windows компютър и Meta Quest 2 (Quest Link или Air Link).</p>
</div>
<div class="abs rule" style="top:283.4mm"></div>
<div class="abs foot" lang="bg">ЧПГДН „СофтУни Будител“ · Yavor Yavorov Nikolov · Viktor Ramakrishna Devanathan</div>
</div></body></html>'''
open('VMB-flyer-A4-v2.html','w',encoding='utf-8').write(html)
from playwright.sync_api import sync_playwright
with sync_playwright() as p:
    b=p.chromium.launch(); pg=b.new_page(viewport={'width':794,'height':1123},device_scale_factor=3.125)
    pg.goto('file:///C:/Sticker/marketing/flyer/v2/VMB-flyer-A4-v2.html'); pg.wait_for_timeout(800)
    pg.evaluate('document.fonts.ready')
    pg.locator('.page').screenshot(path='VMB-flyer-A4-v2.png')
    pg.pdf(path='VMB-flyer-A4-v2.pdf',width='210mm',height='297mm',print_background=True,margin=dict(top='0',bottom='0',left='0',right='0'))
    # overflow / overlap checks
    res=pg.evaluate('''()=>{const out=[];const page=document.querySelector('.page').getBoundingClientRect();
    const els=[...document.querySelectorAll('.abs.lock,h1,.hbg,.sub,.hall,.qr,.qcap,.cta,.foot')];
    const mm=px=>+(px*25.4/96).toFixed(1);
    els.forEach(e=>{const r=e.getBoundingClientRect();out.push([e.className||e.tagName,mm(r.left-page.left),mm(r.top-page.top),mm(r.right-page.left),mm(r.bottom-page.top),e.scrollWidth>e.clientWidth+1?'OVERFLOW-X':''])});
    return out}''')
    for r in res: print(r)
    b.close()
