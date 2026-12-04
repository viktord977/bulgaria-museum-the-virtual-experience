from playwright.sync_api import sync_playwright
Z=2**0.5
with sync_playwright() as pw:
    b=pw.chromium.launch(); pg=b.new_page(viewport={'width':1123,'height':1588},device_scale_factor=2.0)
    pg.goto('file:///C:/Sticker/marketing/flyer/v2/VMB-flyer-A4-v2.html'); pg.wait_for_timeout(800)
    pg.add_style_tag(content=f'.page{{zoom:{Z}}} html,body{{background:#fff}} @page{{size:297mm 420mm;margin:0}}'); pg.wait_for_timeout(500)
    pg.locator('.page').screenshot(path='VMB-flyer-A3-v2.png')
    pg.pdf(path='VMB-flyer-A3-v2.pdf',width='297mm',height='420mm',print_background=True,margin=dict(top='0',bottom='0',left='0',right='0'))
    b.close()
