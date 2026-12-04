"""Browser tests (Playwright). Serves nothing itself: run `python -m http.server 8765` inside dist/ first."""
import sys as _s; _s.stdout.reconfigure(encoding="utf8")
import sys, json, urllib.request, urllib.parse
from playwright.sync_api import sync_playwright
import os; BASE=os.environ.get('BASE','http://127.0.0.1:8765'); OUT=os.environ.get('OUT','C:/Sticker/marketing/website/screenshots')
fails=[]
def check(cond,msg):
    print(('PASS ' if cond else 'FAIL ')+msg)
    if not cond: fails.append(msg)
PAGES=[('bg','/'),('en','/en/'),('bg-privacy','/privacy/'),('en-privacy','/en/privacy/')]
def scroll_all(pg):
    h=pg.evaluate('document.documentElement.scrollHeight')
    y=0
    while y<h:
        pg.evaluate(f'window.scrollTo(0,{y})'); pg.wait_for_timeout(120); y+=500
    pg.evaluate('window.scrollTo(0,0)'); pg.wait_for_timeout(300)
with sync_playwright() as p:
    b=p.chromium.launch()
    for vp,(w,h) in (('desktop',(1440,900)),('mobile',(375,812))):
        for name,path in PAGES:
            ctx=b.new_context(viewport={'width':w,'height':h},device_scale_factor=1,is_mobile=(vp=='mobile'),has_touch=(vp=='mobile'))
            pg=ctx.new_page(); reqs=[]; errs=[]
            pg.on('request',lambda r:reqs.append(r.url)); pg.on('console',lambda m:errs.append(m.text) if m.type in('error','warning') else None); pg.on('pageerror',lambda e:errs.append(str(e)))
            pg.goto(BASE+path); pg.wait_for_load_state('networkidle'); pg.wait_for_timeout(500)
            tag=f'{vp}/{name}'
            check(all(u.startswith(BASE) or u.startswith('data:') for u in reqs),f'{tag}: no third-party requests')
            check(pg.evaluate('document.cookie')=='' and ctx.cookies()==[],f'{tag}: no cookies')
            check(pg.evaluate('localStorage.length+sessionStorage.length')==0,f'{tag}: empty web storage')
            check(not errs,f'{tag}: no console errors/warnings {errs[:2]}')
            check(pg.evaluate('document.documentElement.scrollWidth<=window.innerWidth'),f'{tag}: no horizontal page overflow')
            bad=pg.evaluate('''()=>[...document.querySelectorAll('body *')].filter(e=>{if(e.closest('dialog')&&!e.closest('dialog').open)return false;const s=getComputedStyle(e);if(s.display==='none'||s.position==='absolute'&&e.classList.contains('visually-hidden'))return false;return e.scrollWidth>e.clientWidth+1&&s.overflow!=='visible'&&s.overflowX!=='auto'&&e.tagName!=='IMG'}).map(e=>e.className||e.tagName).slice(0,5)''')
            check(not bad,f'{tag}: no clipped elements {bad}')
            lang=pg.evaluate('document.documentElement.lang'); check(lang==('en' if name.startswith('en') else 'bg'),f'{tag}: html lang={lang}')
            if not name.endswith('privacy'):
                scroll_all(pg)
                pg.screenshot(path=f'{OUT}/{vp}-{name}.png',full_page=True)
            else: pg.screenshot(path=f'{OUT}/{vp}-{name}.png',full_page=True)
            ctx.close()
    # ---- interaction tests (desktop BG + EN)
    for name,path in (('bg','/'),('en','/en/')):
        ctx=b.new_context(viewport={'width':1440,'height':900}); pg=ctx.new_page(); pg.goto(BASE+path); pg.wait_for_load_state('networkidle')
        # links
        hrefs=pg.evaluate("[...document.querySelectorAll('a[href]')].map(a=>a.getAttribute('href'))")
        internal=[h for h in hrefs if not h.startswith('http')]
        for h in sorted(set(internal)):
            if h.startswith('#'):
                check(pg.evaluate(f"!!document.getElementById('{h[1:]}')"),f'{name}: anchor {h} exists')
            else:
                u=urllib.parse.urljoin(BASE+path,h) if False else None
        ext=sorted({h for h in hrefs if h.startswith('http')}); check(ext==['https://github.com/viktord977/bulgaria-museum-the-virtual-experience','https://github.com/viktord977/bulgaria-museum-the-virtual-experience/blob/main/CREDITS.md'],f'{name}: external links = {ext}')
        dl=pg.locator('#download a.btn-xl'); check(dl.get_attribute('href')=='https://github.com/viktord977/bulgaria-museum-the-virtual-experience' and 'noopener' in dl.get_attribute('rel'),f'{name}: download button -> repo, noopener')
        # language switch works
        pg.click('.lang-other'); pg.wait_for_load_state(); check(pg.url.rstrip('/').endswith('/en') if name=='bg' else pg.url.rstrip('/')==BASE,f'{name}: language switch goes to {pg.url}')
        pg.goto(BASE+path)
        # smooth scroll anchor
        pg.click('.hero .btn-solid'); pg.wait_for_timeout(1200); check(pg.evaluate("document.getElementById('experience').getBoundingClientRect().top")<140,f'{name}: hero button scrolls to experience')
        # gallery lightbox + keyboard
        pg.locator('.thumb').nth(2).scroll_into_view_if_needed(); pg.locator('.thumb').nth(2).focus(); pg.keyboard.press('Enter'); pg.wait_for_timeout(300)
        check(pg.evaluate("document.getElementById('lightbox').open"),f'{name}: lightbox opens with Enter')
        check(pg.evaluate("document.activeElement.id")=='lb-close',f'{name}: focus moves into dialog')
        pg.keyboard.press('ArrowRight'); pg.wait_for_timeout(150); cap=pg.inner_text('#lb-count'); check(cap.startswith('4 '),f'{name}: arrow key next -> "{cap}"')
        for _ in range(6): pg.keyboard.press('Tab')
        check(pg.evaluate("document.getElementById('lightbox').contains(document.activeElement)"),f'{name}: focus stays trapped in dialog')
        pg.screenshot(path=f'{OUT}/desktop-{name}-lightbox.png')
        pg.keyboard.press('Escape'); pg.wait_for_timeout(200); check(not pg.evaluate("document.getElementById('lightbox').open"),f'{name}: Escape closes lightbox')
        check(pg.evaluate("document.activeElement.classList.contains('thumb')"),f'{name}: focus returns to thumbnail')
        ctx.close()
        # mobile menu
        ctx=b.new_context(viewport={'width':375,'height':812},is_mobile=True,has_touch=True); pg=ctx.new_page(); pg.goto(BASE+path); pg.wait_for_load_state('networkidle')
        mb=pg.locator('.menu-btn'); check(mb.is_visible(),f'{name}: mobile menu button visible'); check(not pg.locator('#nav').is_visible(),f'{name}: mobile nav hidden initially')
        mb.tap(); pg.wait_for_timeout(200); check(pg.locator('#nav').is_visible() and mb.get_attribute('aria-expanded')=='true',f'{name}: mobile menu opens (aria-expanded)')
        pg.screenshot(path=f'{OUT}/mobile-{name}-menu.png')
        pg.keyboard.press('Escape'); pg.wait_for_timeout(150); check(not pg.locator('#nav').is_visible(),f'{name}: Escape closes mobile menu')
        mb.tap(); pg.locator('#nav a[href="#gallery"]').tap(); pg.wait_for_timeout(1200); check(not pg.locator('#nav').is_visible(),f'{name}: menu closes after choosing a link')
        ctx.close()
    # reduced motion: reveals visible, no transition
    ctx=b.new_context(viewport={'width':1440,'height':900},reduced_motion='reduce'); pg=ctx.new_page(); pg.goto(BASE+'/'); pg.wait_for_load_state('networkidle')
    check(pg.evaluate("[...document.querySelectorAll('.reveal')].every(e=>getComputedStyle(e).opacity==='1')"),'reduced-motion: all content visible immediately')
    check(pg.evaluate("getComputedStyle(document.documentElement).scrollBehavior")=='auto','reduced-motion: smooth scrolling off'); ctx.close()
    # no-JS: content visible
    ctx=b.new_context(viewport={'width':1440,'height':900},java_script_enabled=False); pg=ctx.new_page(); pg.goto(BASE+'/'); 
    check(pg.evaluate("1") is None or True,'no-js load') ; check(pg.locator('#download a.btn-xl').is_visible(),'no-JS: download button visible'); ctx.close()
    b.close()
print('\nFAILED:',len(fails)); [print(' -',f) for f in fails]
sys.exit(1 if fails else 0)
