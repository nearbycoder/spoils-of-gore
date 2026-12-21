"""The fourteen kinds of star. Every one is a 20-triangle double pyramid over a ten-point rim, so one vertex count fits all.

Writes stars.json (rim radii/heights and apexes), which Unity turns into a lookup texture, and one FBX per kind for close-ups.
"""
import json, math, os
from kit import *
NAMES = ['Ember', 'Marigold', 'Butter', 'Pearl', 'Bluebell', 'Mint', 'Lagoon', 'Iris', 'Rosewater', 'Aurora', 'Copper', 'Frost', 'Hush', 'Firstlight']
def rim(kind):
    A = [i * 36 for i in range(10)]
    pt = lambda a, r, y=0: (math.sin(math.radians(a)) * r, math.cos(math.radians(a)) * r, y)
    if kind == 0: return [pt(a, .84 if i % 2 else 1.0, .16 if i % 2 else -.16) for i, a in enumerate(A)], .72, .72           # lumpy coal
    if kind == 1: return [pt(a, 1.0 if i % 5 in (0,) else .86, 0) for i, a in enumerate(A)], .95, .95                       # fat lozenge
    if kind == 2: return [pt(a, .52 if i % 2 else 1.12, 0) for i, a in enumerate(A)], .46, .46                              # the star everyone draws
    if kind == 3: return [pt(a, .95, .1 * math.sin(i * 2.1)) for i, a in enumerate(A)], .82, .82                            # pearl
    if kind == 4: a4 = [(0, 1.25), (24, .5), (66, .5), (90, 1.05), (114, .5), (156, .5), (180, 1.25), (225, .42), (270, 1.05), (315, .42)]; return [pt(a, r) for a, r in a4], .5, .5   # four-pointed twinkle
    if kind == 5: h = [(0, 1.05), (30, .92), (60, 1.05), (90, .92), (120, 1.05), (180, 1.05), (210, .92), (240, 1.05), (270, .92), (300, 1.05)]; return [pt(a, r) for a, r in h], .34, .6
    if kind == 6: return [pt(a, 1.3 if i == 0 else .62 + .26 * (1 - math.cos(math.radians(a))) / 2, 0) for i, a in enumerate(A)], .55, .55     # drop
    if kind == 7: return [pt(a, .58 if i % 2 else 1.05, .3 if i % 4 == 0 else -.3 if i % 4 == 2 else 0) for i, a in enumerate(A)], .62, .62     # twisted
    if kind == 8:                                                                                                             # heart
        pts = [(0, .42), (.42, .84), (.92, .74), (1.02, .22), (.6, -.45), (0, -1.02), (-.6, -.45), (-1.02, .22), (-.92, .74), (-.42, .84)]; return [(x, y, 0) for x, y in pts], .46, .46
    if kind == 9: s = [(i * 36, 1.2 if i % 2 == 0 else .62) for i in range(10)]; return [pt(a, r, .14 if i % 2 else -.1) for i, (a, r) in enumerate(s)], .8, .3
    if kind == 10: q = [(45, 1.15), (75, .86), (105, .86), (135, 1.15), (180, .8), (225, 1.15), (255, .86), (285, .86), (315, 1.15), (0, .8)]; return [pt(a, r) for a, r in sorted(q)], .7, .7   # nugget
    if kind == 11: s = [(0, 1.3), (30, .4), (60, 1.2), (90, .4), (120, 1.2), (180, 1.3), (210, .4), (240, 1.2), (270, .4), (300, 1.2)]; return [pt(a, r) for a, r in s], .26, .26     # snow
    if kind == 12: return [pt(a, .98 if i % 2 else .9, .05 * (-1) ** i) for i, a in enumerate(A)], .62, .95                  # turned away
    return [pt(a, .56 if i % 2 else 1.4, 0) for i, a in enumerate(A)], .78, .78                                              # firstlight
def write(out):
    data = []
    for k in range(14):
        r, up, dn = rim(k); data.append(dict(name=NAMES[k], rim=[[round(c, 4) for c in p] for p in r], up=up, down=dn))
    os.makedirs(out, exist_ok=True); json.dump(dict(stars=[dict(name=d['name'], rim=[c for p in d['rim'] for c in p], up=d['up'], down=d['down']) for d in data]), open(os.path.join(out, 'stars.json'), 'w'), indent=0); print('STARS written')
