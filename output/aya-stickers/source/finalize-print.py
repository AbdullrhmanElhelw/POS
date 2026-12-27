from pathlib import Path
import json
from PIL import Image, ImageChops
from pypdf import PdfReader, PdfWriter

ROOT = Path(__file__).resolve().parent.parent
pdf = ROOT / 'Aya-Romantic-Stickers-A4.pdf'
png = ROOT / 'Aya-Romantic-Stickers-A4-300dpi.png'

# Chromium rounds its CSS page box. Set the physical page to exact ISO A4.
reader = PdfReader(pdf)
assert len(reader.pages) == 1
page = reader.pages[0]
page.scale_to(210 / 25.4 * 72, 297 / 25.4 * 72)
writer = PdfWriter()
writer.add_page(page)
writer.add_metadata({
    '/Title': 'AYA | Personalized Romantic Sticker Collection',
    '/Subject': '31 original romantic stickers. A4 portrait, 210 x 297 mm.',
    '/Creator': 'Original AYA illustration and print design',
})
with pdf.open('wb') as stream:
    writer.write(stream)

im = Image.open(png).convert('RGB')
assert im.size == (2480, 3508)
im.save(png, dpi=(300, 300), optimize=True)
preview = im.copy()
preview.thumbnail((1100, 1556), Image.Resampling.LANCZOS)
preview.save(ROOT / 'Aya-Sticker-Sheet-Preview.png', optimize=True)

manifest = json.loads((ROOT/'source'/'sticker-manifest.json').read_text(encoding='utf-8'))
expected = [
    'Aya ❤️', 'My Aya', 'Aya, My Love', 'My Favorite Person',
    'You Are My Moon', 'Forever Yours', "Aya's World", 'A + A = ❤️',
    'بحبك يا آية', 'يا آية يا روح قلبي', 'آية أجمل أقداري',
    'إنتِ حتة من قلبي', 'يا بختي بيكي', 'ضحكتك دنيتي',
    'إنتِ قمري', 'كل الحب ليكي',
]
phrases = [s['phrase'] for s in manifest['layout'] if s['phrase']]
assert all(phrases.count(s) == 1 for s in expected)
assert manifest['count'] == 31
for sticker in manifest['layout']:
    assert sticker['x_mm'] >= 6.5 and sticker['y_mm'] >= 6.5
    assert sticker['x_mm']+sticker['width_mm'] <= 203.5
    assert sticker['y_mm']+sticker['height_mm'] <= 290.5 + 1e-6
white = Image.new('RGB', im.size, 'white')
bbox = ImageChops.difference(im, white).getbbox()
assert bbox[0] > 75 and bbox[1] > 75
assert bbox[2] < 2480-75 and bbox[3] < 3508-75
final = PdfReader(pdf)
box = final.pages[0].mediabox
audit = {
    'stickers': 31, 'exact_phrases': len(expected),
    'pages': len(final.pages),
    'page_mm': [float(box.width)/72*25.4, float(box.height)/72*25.4],
    'png_pixels': list(im.size), 'png_dpi': list(Image.open(png).info['dpi']),
    'outer_background': 'pure white', 'artwork_pixel_bounds': list(bbox),
    'cell_gaps_mm': {'horizontal':3,'vertical':2.5},
    'fonts': ['Dubai Medium', 'Dubai Bold', 'Segoe Script Bold', 'Georgia'],
    'artwork': 'Original locally authored vector illustrations, not AI image generation',
}
(ROOT/'source'/'print-audit.json').write_text(json.dumps(audit,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(audit,ensure_ascii=False,indent=2))
