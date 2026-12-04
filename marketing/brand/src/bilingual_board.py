import os
R='C:/Sticker/marketing/brand'
rows=[('A','Threshold','#eef0f1','#25323b'),('B','Vessel','#eef2ef','#12302a'),('C','Accession','#f3f4f6','#1b27c9')]
h=['<html><head><meta charset="utf8"><style>body{margin:0;background:#fff;font:14px system-ui;color:#111;width:1800px}h1{font-size:22px;margin:24px 32px 4px}p.n{margin:0 32px 18px;color:#555}.row{display:grid;grid-template-columns:70px 1fr 1fr 150px;gap:14px;padding:12px 32px;align-items:stretch}.t{font-weight:700;font-size:20px;align-self:center}.t small{display:block;font-weight:400;font-size:12px;color:#666}.c{display:flex;flex-direction:column;gap:8px}.l{height:120px;display:flex;align-items:center;justify-content:center;border-radius:6px;padding:0 22px}.l img{max-width:100%;max-height:70px}.lab{font-size:11px;color:#777;text-transform:uppercase;letter-spacing:.08em}.ic{display:flex;align-items:center;justify-content:center;gap:12px}.ic img{border-radius:0}</style></head><body>']
h.append('<h1>Bilingual lockups — English and Bulgarian, same fonts (all cover Bulgarian Cyrillic)</h1><p class="n">Working name: “Virtual Museum Bulgaria” / „Виртуален музей България“ — to be confirmed. C uses the monogram VMB / ВМБ; the full name would sit beside it as a descriptor.</p>')
for k,n,lg,dk in rows:
    en=f'{R}/brand/vmb/sets/{k}/logo/build/'.replace('brand/brand','brand')
    en=f'{R}/vmb/sets/{k}/logo/build/'; bg=f'{R}/src/bgw/sets/{k}/logo/build/'
    h.append(f'<div class="row"><div class="t">{k}<small>{n}</small></div>')
    h.append(f'<div class="c"><div class="lab">English · light</div><div class="l" style="background:{lg}"><img src="file:///{en}full-color.png"></div><div class="lab">English · dark</div><div class="l" style="background:#14181c"><img src="file:///{en}full-color-dark.png"></div></div>')
    h.append(f'<div class="c"><div class="lab">Български · light</div><div class="l" style="background:{lg}"><img src="file:///{bg}full-color.png"></div><div class="lab">Български · dark</div><div class="l" style="background:#14181c"><img src="file:///{bg}full-color-dark.png"></div></div>')
    h.append(f'<div class="c"><div class="lab">App icon</div><div class="ic"><img src="file:///{en}app-icon-512.png" width="110"></div><div class="lab">Favicon 32 / 16</div><div class="ic"><img src="file:///{en}favicon-32.png"><img src="file:///{en}favicon-16.png"></div></div></div>')
h.append('</body></html>')
open(f'{R}/src/bilingual-board.html','w',encoding='utf8').write(''.join(h))
