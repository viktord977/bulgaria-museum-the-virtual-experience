#!/usr/bin/env python3
"""Static site build: src/ -> dist/. No dependencies. Usage: python build.py [--base https://example.org/path/]"""
import json, os, re, shutil, sys
HERE=os.path.dirname(os.path.abspath(__file__)); SRC=HERE+'/src'; DIST=HERE+'/dist'
base=''
if '--base' in sys.argv: base=sys.argv[sys.argv.index('--base')+1].rstrip('/')+'/'
T={l:json.load(open(f'{SRC}/i18n/{l}.json',encoding='utf8')) for l in ('bg','en')}
assert set(T['bg'])==set(T['en']),'translation keys differ: '+str(set(T['bg'])^set(T['en']))
LOGO=('<svg class="logo" viewBox="14 0 72 100" aria-hidden="true" focusable="false"><path class="p" d="M34 6L66 6L61.391 12.453C83.174 9.307 90.153 31.743 72.697 46.428C74.279 49.374 75.303 52.627 75.787 56L24.213 56C24.697 52.627 25.721 49.374 27.303 46.428C9.847 31.743 16.826 9.307 38.609 12.453ZM24.175 65L75.825 65C75.128 70.336 73.165 75.569 70 80C66 86 63 88 61 90L65 95L35 95L39 90C37 88 34 86 30 80C26.835 75.569 24.872 70.336 24.175 65ZM57.752 22.728C57.694 26.795 58.932 31.398 62 36C63.344 36.672 64.589 37.443 65.737 38.3C73.774 29.78 70.681 22.434 57.752 22.728ZM34.263 38.3C35.411 37.443 36.656 36.672 38 36C41.068 31.398 42.306 26.795 42.248 22.728C29.319 22.434 26.226 29.78 34.263 38.3Z"/><path class="a" d="M24.175 65C23.781 61.991 23.79 58.95 24.213 56L75.787 56C76.21 58.95 76.219 61.991 75.825 65L24.175 65Z"/></svg>')
GAL=['treasure','hub','shipka','ww2','menu','rescue']
def esc(s): return s.replace('&','&amp;').replace('"','&quot;').replace('<','&lt;')
def gallery(t,R):
    out=[]
    for g in GAL:
        out.append(f'<li><figure><button type="button" class="thumb" data-full="{R}assets/img/{g}-1200.webp" data-alt="{esc(t["g_"+g+"_a"])}" data-caption="{esc(t["g_"+g+"_c"])}" aria-label="{esc(t["gal_open"])}: {esc(t["g_"+g+"_c"])}"><img src="{R}assets/img/{g}-600.webp" width="600" height="338" alt="{esc(t["g_"+g+"_a"])}" loading="lazy"></button><figcaption>{t["g_"+g+"_c"]}</figcaption></figure></li>')
    return '\n   '.join(out)
def render(tpl,lang,page):
    t=T[lang]; other='en' if lang=='bg' else 'bg'
    depth=(1 if lang=='en' else 0)+(1 if page=='privacy' else 0)
    R='../'*depth
    def url(l,p): return ('' if l=='bg' else 'en/')+('privacy/' if p=='privacy' else '')
    # relative link to other language, same page
    def rel(l,p):
        target=url(l,p); here=url(lang,page)
        up='../'*here.count('/'); return (up+target) or './'
    s=tpl
    for k,v in t.items(): s=s.replace('[['+k+']]',v)
    s=s.replace('{{R}}',R).replace('{{LOGO}}',LOGO)
    s=s.replace('{{ALT}}',rel(other,page)).replace('{{ALTLANG}}',other)
    s=s.replace('{{HOME}}','../' if page=='privacy' else '#top')
    s=s.replace('{{PRIVACY}}',('privacy/' if lang=='bg' else 'privacy/'))
    s=s.replace('{{GALLERY}}',gallery(t,R))
    s=s.replace('{{OGLOCALE}}','bg_BG' if lang=='bg' else 'en_GB').replace('{{OGLOCALE_ALT}}','en_GB' if lang=='bg' else 'bg_BG')
    if base:
        me=base+url(lang,page); alt=base+url(other,page)
        s=s.replace('{{CANONICAL}}',f'<link rel="canonical" href="{me}">\n<link rel="alternate" hreflang="{lang}" href="{me}">\n<link rel="alternate" hreflang="{other}" href="{alt}">\n<link rel="alternate" hreflang="x-default" href="{base+url("bg",page)}">'+f'\n<meta property="og:url" content="{me}">')
        s=s.replace('{{OGIMAGE}}',f'<meta property="og:image" content="{base}assets/img/og-image.jpg">\n<meta property="og:image:width" content="1200">\n<meta property="og:image:height" content="630">\n<meta property="og:image:alt" content="{esc(t["og_alt"])}">\n<meta name="twitter:image" content="{base}assets/img/og-image.jpg">')
    else:
        s=s.replace('{{CANONICAL}}','').replace('{{OGIMAGE}}','<!-- og:image needs an absolute URL: build with --base https://your-site/ -->')
    left=re.findall(r'\{\{[A-Z]+\}\}|\[\[[a-z0-9_]+\]\]',s)
    assert not left,('unresolved placeholders',lang,page,left[:5])
    return s
os.makedirs(DIST,exist_ok=True)
for n in os.listdir(DIST):
    p=os.path.join(DIST,n); shutil.rmtree(p) if os.path.isdir(p) else os.remove(p)
for sub in ('css','js'): shutil.copytree(f'{SRC}/{sub}',f'{DIST}/{sub}')
shutil.copytree(f'{SRC}/assets',f'{DIST}/assets')
idx=open(SRC+'/index.template.html',encoding='utf8').read(); pv=open(SRC+'/privacy.template.html',encoding='utf8').read()
for lang in ('bg','en'):
    d=DIST+('/en' if lang=='en' else '')
    os.makedirs(d+'/privacy',exist_ok=True)
    open(d+'/index.html','w',encoding='utf8').write(render(idx,lang,'index'))
    open(d+'/privacy/index.html','w',encoding='utf8').write(render(pv,lang,'privacy'))
open(DIST+'/.nojekyll','w').write('')
print('built',DIST,'base=',base or '(none)')
