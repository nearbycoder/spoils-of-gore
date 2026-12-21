"""The fourteen cuts. Each is an eight-sided outline, a flat table and a pavilion, so one vertex count (30 triangles) fits all.

Writes gems.json: outline points, table scale, crown height, girdle height, pavilion depth. Unity turns it into a lookup texture."""
import json, math, os
NAMES = ['Citrine', 'Garnet', 'Peridot', 'Amethyst', 'Sapphire', 'Emerald', 'Topaz', 'Tourmaline', 'Spinel', 'Opal', 'Aquamarine', 'Ruby', 'Black Diamond', 'Diamond']
def ring(r, sx=1, sy=1, off=22.5): return [(math.cos(math.radians(off + i * 45)) * (r[i % len(r)]) * sx, math.sin(math.radians(off + i * 45)) * (r[i % len(r)]) * sy) for i in range(8)]
def step(w, h, c): return [(w, h - c), (w - c, h), (-w + c, h), (-w, h - c), (-w, -h + c), (-w + c, -h), (w - c, -h), (w, -h + c)]
CUTS = [ (ring([1.02]), .58, .36, .80), (step(.92, .92, .34), .60, .34, .75), (ring([1.0], 1.18, .86), .56, .34, .75), (step(1.0, .86, .5), .54, .40, .78), (ring([1.05, 1.0]), .60, .36, .85),
    (step(1.18, .82, .30), .64, .30, .60), ([(.0, 1.3), (-.5, .72), (-.86, .1), (-.72, -.55), (0, -.92), (.72, -.55), (.86, .1), (.5, .72)], .55, .36, .75), (step(1.3, .62, .22), .62, .30, .55), ([(.92, .55), (.30, .98), (-.30, .98), (-.92, .55), (-.98, -.05), (-.34, -.95), (.34, -.95), (.98, -.05)], .55, .38, .78), (ring([1.0], 1.12, .94), .30, .52, .45),
    (step(1.24, .74, .36), .66, .28, .58), (ring([1.05], 1.12, .92), .58, .40, .82), (ring([1.12, .92], 1, 1, 0), .56, .38, .85), (ring([1.1]), .54, .40, .95) ]
def write(out):
    os.makedirs(out, exist_ok=True); json.dump(dict(gems=[dict(name=n, rim=[round(c, 4) for p in rim for c in p], table=t, up=u, down=d) for n, (rim, t, u, d) in zip(NAMES, CUTS)]), open(os.path.join(out, 'gems.json'), 'w'), indent=0); print('GEMS written')
