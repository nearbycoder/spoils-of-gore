"""python art/appicon.py   Puts Colonel Pike (photographed by Icons.App) on a heap of shells, and writes the app icon and favicon."""
from PIL import Image, ImageDraw
import random, math, os
here = os.path.dirname(os.path.abspath(__file__)); icon = os.path.join(here, '../game/Assets/Art/Icon'); N = 2048; r = random.Random(7)
im = Image.new('RGB', (N, N), (122, 18, 34)); d = ImageDraw.Draw(im)
d.ellipse((N * .10, N * .03, N * .90, N * .83), fill=(214, 72, 34)); d.ellipse((N * .18, N * .11, N * .82, N * .75), fill=(246, 196, 104))
INK = (14, 11, 16);
def shell(x, y, s, cols):
    a = r.uniform(-.75, .75) + (math.pi if r.random() < .5 else 0); ca, sa = math.cos(a), math.sin(a); P = lambda u, v: (x + (u * ca - v * sa) * s, y + (u * sa + v * ca) * s); w = .50
    def poly(p, c, ink=15): q = [P(*k) for k in p]; d.polygon(q, fill=c); d.line(q + [q[0], q[1]], fill=INK, width=ink, joint='curve')
    lit, mid, low, nose, dark = cols; up = 1 if ca > 0 else -1   # light comes from above whichever way round it is lying
    poly([(-1.15, -w), (.30, -w), (.30, w), (-1.15, w)], mid); d.polygon([P(-1.15, -w * up), P(.30, -w * up), P(.30, -w * .35 * up), P(-1.15, -w * .35 * up)], fill=lit); d.polygon([P(-1.15, w * up), P(.30, w * up), P(.30, w * .45 * up), P(-1.15, w * .45 * up)], fill=low)
    if r.random() < .5: d.polygon([P(-.85, -w * .62 * up), P(.1, -w * .62 * up), P(.1, -w * .45 * up), P(-.85, -w * .45 * up)], fill=(255, 250, 232))
    tip = [(.30, -w * .86), (.72, -w * .66), (1.02, -w * .30), (1.14, 0), (1.02, w * .30), (.72, w * .66), (.30, w * .86)]; d.polygon([P(*k) for k in tip], fill=nose); d.polygon([P(.30, w * .86 * up), P(.72, w * .66 * up), P(1.02, w * .30 * up), P(1.14, 0), P(.30, w * .25 * up)], fill=dark)
    q = [P(*k) for k in tip]; d.line(q + [q[0], q[1]], fill=INK, width=15, joint='curve'); poly([(-1.15, -w), (.30, -w), (.30, w), (-1.15, w)], None); d.line([P(-1.0, -w), P(-1.0, w)], fill=INK, width=9)
BRASS = [(255, 196, 62), (242, 160, 18), (158, 84, 10), (206, 100, 44), (134, 56, 24)]; OTHERS = [[(255, 196, 62), (238, 159, 31), (158, 84, 10), (216, 20, 47), (120, 8, 30)], [(184, 222, 60), (147, 194, 31), (78, 110, 16), (243, 227, 180), (190, 160, 110)]]
rows = []
for i in range(9):
    for j in range(13): rows.append((N * (.78 + i * .032), (j + (i % 2) * .5) * N / 11 - N * .04))
def heap(lo, hi):
    for y, x in rows:
        yy = y + abs(x / N - .5) ** 2 * N * -.30 + r.uniform(-20, 20)
        if lo <= y / N < hi: shell(x, yy, r.uniform(120, 150), BRASS if r.random() < .82 else r.choice(OTHERS))
heap(0, .84); c = Image.open(os.path.join(icon, 'colonel.png')).convert('RGBA'); k = int(N * .80); c = c.resize((k, k), Image.LANCZOS); im.paste(c, ((N - k) // 2 + 10, int(N * .045)), c); d = ImageDraw.Draw(im); heap(.84, 2)
im = im.resize((1024, 1024), Image.LANCZOS); im.save(os.path.join(icon, 'appicon.png')); site = os.path.join(here, '../site'); os.makedirs(site, exist_ok=True); im.resize((256, 256), Image.LANCZOS).save(os.path.join(site, 'icon.png')); im.resize((512, 512), Image.LANCZOS).save(os.path.join(here, '../assets/icon.png'))
