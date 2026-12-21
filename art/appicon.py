"""python art/appicon.py   Puts Colonel Pike (photographed by Icons.App) on a heap of gold, and writes the app icon and favicon."""
from PIL import Image, ImageDraw
import random, math, os
here = os.path.dirname(os.path.abspath(__file__)); icon = os.path.join(here, '../game/Assets/Art/Icon'); N = 2048; r = random.Random(7)
im = Image.new('RGB', (N, N), (122, 18, 34)); d = ImageDraw.Draw(im)
d.ellipse((N * .10, N * .03, N * .90, N * .83), fill=(214, 72, 34)); d.ellipse((N * .18, N * .11, N * .82, N * .75), fill=(246, 196, 104))
INK = (14, 11, 16); GOLD = [(247, 164, 0), (214, 128, 6), (255, 196, 62), (158, 84, 10)]
def gem(x, y, s, cols):
    a0 = r.uniform(0, 6.28); sq = r.uniform(.62, .95); P = lambda k, q: (x + math.cos(a0 + k * math.pi / 4) * s * q, y + math.sin(a0 + k * math.pi / 4) * s * q * sq); o = [P(k, 1.0) for k in range(8)]; t = [P(k, .55) for k in range(8)]
    for k in range(8): j = (k + 1) % 8; d.polygon([o[k], o[j], t[j], t[k]], fill=(255, 250, 232) if r.random() < .09 else r.choice(cols)); d.line([o[k], t[k]], fill=INK, width=7)
    d.polygon(t, fill=cols[0]); d.line(t + [t[0], t[1]], fill=INK, width=7); d.line(o + [o[0], o[1]], fill=INK, width=15, joint='curve')
rows = []
for i in range(9):
    for j in range(13): rows.append((N * (.78 + i * .032), (j + (i % 2) * .5) * N / 11 - N * .04))
def heap(lo, hi):
    for y, x in rows:
        yy = y + abs(x / N - .5) ** 2 * N * -.30 + r.uniform(-20, 20)
        if lo <= y / N < hi: gem(x, yy, r.uniform(105, 150), GOLD if r.random() < .86 else [(196, 18, 47), (120, 8, 30), (235, 60, 80), (90, 4, 20)])
heap(0, .84); c = Image.open(os.path.join(icon, 'colonel.png')).convert('RGBA'); k = int(N * .80); c = c.resize((k, k), Image.LANCZOS); im.paste(c, ((N - k) // 2 + 10, int(N * .045)), c); d = ImageDraw.Draw(im); heap(.84, 2)
im = im.resize((1024, 1024), Image.LANCZOS); im.save(os.path.join(icon, 'appicon.png')); site = os.path.join(here, '../site'); os.makedirs(site, exist_ok=True); im.resize((256, 256), Image.LANCZOS).save(os.path.join(site, 'icon.png')); im.resize((512, 512), Image.LANCZOS).save(os.path.join(here, '../assets/icon.png'))
