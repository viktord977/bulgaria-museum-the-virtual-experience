import pypdfium2 as pdfium, os, glob
for pdf in glob.glob('C:/Sticker/marketing/stickers/*/*.pdf'):
    d=pdfium.PdfDocument(pdf); pg=d[0]
    img=pg.render(scale=300/72).to_pil()
    out=pdf[:-4]+'-preview.png'; img.save(out); print(out,img.size)
