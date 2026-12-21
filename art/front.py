"""Three battlefields' worth of scenery. -Y is the front."""
from kit import *
R = random
def bricks(b, pts, c='stone'):
    for x, y, z, sx, sy, sz, r in pts: b.box((sx, sy, sz), (x, y, z), (R.uniform(-r, r), R.uniform(-r, r), R.uniform(-60, 60)), c, 0)
def heap(b, n, r, h, cs=('stone', 'stone2'), s=(.2, .6)):
    for i in range(n):
        a = R.random() * 6.283; d = R.random() ** .6 * r; k = R.uniform(*s); b.box((k, k * R.uniform(.5, .9), k * R.uniform(.4, .8)), (math.cos(a) * d, math.sin(a) * d, max(.02, h * (1 - d / r)) + .02), (R.uniform(-35, 35), R.uniform(-35, 35), R.uniform(0, 180)), R.choice(cs), 0)

def column(h=6.2, broken=False):
    b = Part('Body'); b.box((1.5, 1.5, .35), (0, 0, .18), c='stone2', bev=.04); b.cyl(.62, .22, (0, 0, .46), c='stone', seg=19)
    if broken: b.lathe([(.5, .5), (.47, h * .42), (.40, h * .50), (0, h * .44)], c='cream', seg=18); b.cyl(.44, 1.7, (1.6, .2, .44), (0, 90, 20), 'cream', seg=18); heap(b, 9, 1.4, .1)
    else: b.lathe([(.5, .5), (.42, h - .5)], c='cream', seg=18); b.lathe([(.42, h - .5), (.62, h - .25), (.62, h - .15)], c='stone', seg=18); b.box((1.45, 1.45, .3), (0, 0, h), c='stone', bev=.03)
    for i in range(3): b.box((.1, .06, .16), (.42, -.2, 1 + i * .9), (0, 0, 30), 'ink', 0)
    return [b]
def column2(): return column(broken=True)
def wall(w=8, seed=1, col='stone', top=6.5):
    b = Part('Body'); R.seed(seed); n = 8; hs = [top * R.uniform(.45, 1) for _ in range(n)]
    for i in range(n):
        x = -w / 2 + (i + .5) * w / n; win = i % 3 == 1; h = hs[i]
        if win:
            b.box((w / n + .01, .45, 1.1), (x, 0, .55), c=col, bev=0); top_ = max(h, 3.4); b.box((w / n + .01, .45, top_ - 3.0), (x, 0, 3.0 + (top_ - 3.0) / 2), (0, R.uniform(-3, 3), 0), col, 0); b.box((w / n + .16, .6, .12), (x, 0, 1.12), c='cream', bev=0); b.box((w / n + .16, .56, .14), (x, 0, 3.0), c='cream', bev=0); b.box((.06, .06, 1.8), (x, 0, 2.05), (0, 14, 0), 'wood2', 0)
        else: b.box((w / n + .01, .45, h), (x, 0, h / 2), c=col, bev=0); b.box((w / n * .6, .44, .35), (x + .1, 0, h + .12), (0, R.uniform(-14, 14), 0), col, 0)
    b.box((w + .1, .6, .3), (0, 0, .15), c='stone2', bev=0)
    for i in range(9): x = R.uniform(-w / 2, w / 2); z = R.uniform(.6, top * .5); b.cyl(R.uniform(.05, .13), .03, (x, -.225, z), (90, 0, 0), 'ink', seg=8)
    for i in range(14): b.box((.34, .3, .2), (R.uniform(-w / 2, w / 2), R.uniform(-1.4, 1.2), .08), (R.uniform(-30, 30), R.uniform(-30, 30), R.uniform(0, 90)), R.choice([col, 'stone2']), 0)
    return [b]
def wall2(): return wall(8, 5, 'rust', 8)
def wall3(): return wall(8, 9, 'stone2', 5)
def rubble(): b = Part('Body'); R.seed(2); heap(b, 34, 1.9, .75, ('stone', 'stone2', 'rust', 'cream')); b.tube([(-.6, 0, .3), (.2, .2, 1.3), (.9, .1, 1.5)], .03, 'iron', 4); b.tube([(-.2, .3, .3), (.4, .5, 1.1)], .03, 'iron', 4); return [b]
def statue(): # the Marshal, minus his point
    b = Part('Body'); b.box((2.6, 2.6, .4), (0, 0, .2), c='stone2', bev=.05); b.box((1.8, 1.8, 2.0), (0, 0, 1.4), c='stone', bev=.05, taper=.92); b.box((1.1, .06, .5), (0, -.88, 1.5), c='brass', bev=.02)
    for x in (-.3, .3): b.tube([(x, 0, 2.4), (x * .9, 0, 3.7)], .22, 'steel', 8); b.box((.36, .62, .22), (x, -.14, 2.5), c='steel', bev=.04)
    b.box((1.15, .7, 1.7), (0, 0, 4.4), c='steel', bev=.12, taper=1.12); b.box((1.2, .74, .16), (0, 0, 3.7), c='brass', bev=.03); b.cyl(.2, .25, (0, 0, 5.35), c='steel', seg=10); b.cyl(.12, .28, (0, 0, 5.38), c='ink', seg=8)
    b.tube([(-.62, 0, 5.05), (-1.2, -.2, 5.5), (-1.9, -.5, 6.2)], .2, 'steel', 8); b.box((.18, .4, .18), (-2.0, -.6, 6.35), (30, 0, 40), 'steel', .03); b.tube([(.62, 0, 5.05), (.95, .1, 4.3), (.5, -.35, 3.9)], .19, 'steel', 8)
    b.lathe([(0, 0), (.34, .1), (.42, .4), (.36, .75), (0, .9)], (1.7, -1.1, .2), (0, 70, 30), 'steel', 14); b.box((.16, .2, .26), (1.8, -1.5, .5), (0, 0, 20), 'steel', .03)
    for i in range(6): b.box((.1, .05, .1), (R.uniform(-.4, .4), -.38, R.uniform(3.9, 5)), c=R.choice(['brass', 'coral']), bev=0)
    return [b]
def sandbags():
    b = Part('Body'); R.seed(7)
    for z in range(4):
        n = 6 - (z == 3) * 2
        for i in range(n): b.box((.58, .36, .2), ((i - (n - 1) / 2) * .56 + (z % 2) * .2, R.uniform(-.05, .05), .11 + z * .2), (R.uniform(-5, 5), R.uniform(-5, 5), R.uniform(-9, 9)), R.choice(['canvas', 'canvas', 'sand']), .06)
    return [b]
def wire():
    b = Part('Body'); R.seed(3)
    for x in (-2, 0, 2):
        for s in (-1, 1): b.box((.09, .09, 1.7), (x, 0, .6), (s * 38, 0, 0), 'wood2', 0)
    b.box((4.6, .08, .08), (0, 0, .72), c='wood2', bev=0)
    b.tube([(-2.2 + i * .11, math.cos(i * .9) * .42, .72 + math.sin(i * .9) * .42) for i in range(41)], .014, 'steel', 4)
    for i in range(0, 41, 2): p = (-2.2 + i * .11, math.cos(i * .9) * .42, .72 + math.sin(i * .9) * .42); b.box((.012, .012, .12), p, (R.uniform(0, 90), R.uniform(0, 90), 0), 'steel', 0)
    b.box((.2, .015, .3), (.7, .1, .55), (10, 20, 0), 'green', 0); return [b]
def floodlight():
    b = Part('Body'); b.box((1.0, 1.0, .12), (0, 0, .06), c='iron2', bev=.02); b.cyl(.09, 5.2, (0, 0, 2.6), c='iron', seg=8); b.box((1.7, .1, .1), (0, 0, 5.1), c='iron', bev=0)
    for x in (-.55, .55): b.box((.72, .3, .5), (x, -.18, 5.35), (-24, 0, 0), 'iron2', .03); b.box((.6, .03, .38), (x, -.34, 5.29), (-24, 0, 0), 'glow', 0, e=1)
    b.tube([(.1, 0, 4.8), (.5, .3, 2.4), (.4, .8, .05), (1.4, 1.2, .04)], .03, 'ink', 4); return [b]
def gate():
    b = Part('Arch')
    for x in (-1, 1): b.box((.9, 1.0, 4.6), (x * 2.2, 0, 2.3), c='stone2', bev=.05); b.box((1.1, 1.2, .3), (x * 2.2, 0, 4.6), c='stone', bev=.03); b.box((.3, .3, .45), (x * 2.2, -.5, 5.0), c='iron2', bev=.02); b.box((.22, .04, .3), (x * 2.2, -.66, 5.0), c='coral', bev=0, e=1)
    b.box((5.2, .7, .6), (0, 0, 4.9), c='iron2', bev=.04); b.box((3.6, .05, .36), (0, -.37, 4.9), c='cream', bev=0); parts = [b]
    for i in range(7): b.box((.24, .06, .37), (-1.5 + i * .5, -.38, 4.9), (0, 28, 0), 'ink', 0)
    for s, n in ((-1, 'DoorL'), (1, 'DoorR')):
        d = Part(n, (s * 1.75, 0, 0)); d.box((1.72, .16, 4.4), (s * .88, 0, 2.25), c='green', bev=.02)
        for z in (.5, 2.2, 3.9): d.box((1.74, .24, .16), (s * .88, 0, z), c='moss', bev=.02); [d.ball(.045, (s * .88 + k * .32, -.13, z), c='iron', sub=1) for k in (-2, -1, 0, 1, 2)]
        d.box((.1, .2, .5), (s * .16, -.12, 2.1), c='brass', bev=.02); d.ball(.22, (s * .9, -.09, 1.3), (1, .1, 1.3), c='blood', sub=1) if s > 0 else None; parts.append(d)
    return parts
def deadtree():
    b = Part('Body'); R.seed(6); b.tube([(0, 0, -.3), (.1, 0, 1.4), (-.1, .1, 2.8), (.2, 0, 4.0)], lambda t: .3 * (1 - t) + .09, 'wood2', 7)
    for z, a, l in ((1.8, .4, 1.2), (2.4, 2.8, 1.5), (3.1, 4.6, 1.0), (3.6, 1.2, .9)): c, s = math.cos(a), math.sin(a); b.tube([(0, 0, z), (c * l * .6, s * l * .6, z + .5), (c * l, s * l, z + .45), (c * l * 1.2, s * l * 1.2, z + 1)], lambda t: .11 * (1 - t) + .02, 'wood2', 5)
    b.box((.3, .2, .02), (-1.2, .5, 2.95), (0, 20, 0), 'green', 0); return [b]
def tank():
    b = Part('Body')
    for x in (-1, 1):
        b.prism([(-2.7, .5), (-2.0, 0), (2.0, 0), (2.8, .7), (2.3, 1.25), (-2.3, 1.15)], .62, (x * 1.3, 0, 0), (0, 0, 90), 'iron2', .05)
        for i in range(5): b.cyl(.34, .66, (x * 1.3, -1.6 + i * .8, .42), (0, 90, 0), 'iron', seg=12); b.cyl(.12, .7, (x * 1.3, -1.6 + i * .8, .42), (0, 90, 0), 'brass', seg=8)
    b.box((2.0, 4.4, .8), (0, 0, 1.15), c='green', bev=.1); b.box((2.0, .1, .7), (0, -2.3, 1.1), (30, 0, 0), 'green', .02); b.box((1.6, 1.8, .75), (.05, .1, 1.95), (4, 6, 12), 'moss', .16); b.cyl(.11, 2.8, (.35, -2.1, 1.9), (82, 0, 12), 'moss', seg=10); b.cyl(.16, .3, (.62, -3.35, 1.72), (82, 0, 12), 'iron2', seg=10)
    b.cyl(.38, .08, (-.2, .5, 2.36), (30, 0, 0), 'iron2', seg=12); b.box((.5, .02, .5), (1.62, .3, .72), (0, 0, 90), 'cream', 0); b.cyl(.3, .03, (-1.0, -.9, 1.1), (0, 90, 0), 'ink', seg=8)
    b.box((.09, .07, .3), (-.2, .45, 2.6), c='grey', bev=.02); b.box((.1, .1, .1), (-.2, .43, 2.78), c='grey2', bev=.02); return [b]
def plane():
    b = Part('Body'); b.lathe([(0, -3.2), (.45, -3.0), (.6, -2.0), (.55, 0), (.25, 2.8), (0, 3.2)], (0, 0, 1.4), (62, 0, 0), 'mustard', 14); b.box((8.5, 1.4, .12), (-.4, -.9, 1.0), (62, 8, 0), 'green', .02); b.box((3.8, 1.3, .1), (2.6, -1.1, 2.1), (55, 24, 10), 'green', .02); b.box((2.6, .8, .08), (0, 2.3, 2.7), (62, 0, 0), 'green', .02); b.prism([(0, 0), (.9, 0), (.7, 1.1), (.3, 1.2)], .08, (0, 1.9, 2.8), (0, 0, 90), 'coral', .01)
    for i in range(3): b.box((.2, .06, 1.4), (0, -3.0 + .1 * i, .1 + .1 * i), (0, i * 60 + 10, 0), 'wood2', .02)
    b.cyl(.5, .03, (2.8, -1.7, 2.0), (55, 24, 10), 'cream', seg=12); b.cyl(.3, .04, (2.8, -1.72, 2.02), (55, 24, 10), 'coral', seg=12); return [b]
def drum(): b = Part('Body'); b.cyl(.36, .95, (0, 0, .48), c='rust', seg=18); [b.torus(.365, .02, (0, 0, z), c='iron2', seg=16, ring=4) for z in (.05, .34, .64, .92)]; b.box((.3, .02, .3), (0, -.35, .5), c='mustard', bev=0); b.prism([(-.1, -.07), (.1, -.07), (0, .1)], .02, (0, -.365, .5), c='ink'); return [b]
def crates():
    b = Part('Body'); R.seed(1)
    for x, y, z, s, r in ((0, 0, 0, 1, 8), (1.1, .2, 0, .85, -14), (.45, .1, 1, .8, 25)):
        b.box((s, s * .8, s), (x, y, z + s / 2), (0, 0, r), 'wood', .02)
        for q in (.12, .88): b.box((s * 1.04, s * .84, s * .1), (x, y, z + s * q), (0, 0, r), 'wood2', .01)
        b.box((s * .5, s * .83, s * .2), (x, y, z + s * .5), (0, 0, r), 'cream', 0)
    return [b]
def loose():     # dropped, on the way to the gun
    b = Part('Body'); r = R.Random(4)
    for i in range(9):
        a = i * 2.4; d = .12 + .15 * i ** .75; s = r.uniform(.16, .21); shell(b, (math.cos(a) * d, math.sin(a) * d, .47 * s), (0, 90, r.uniform(0, 360)), s, r.choice(['brass', 'brass', 'brass', 'green']), r.choice(['rust', 'rust', 'red', 'cream']))
    return [b]
def standing():  # in rows, because somebody was once in charge
    b = Part('Body')
    for x in range(4):
        for y in range(2):
            if (x, y) == (3, 0): shell(b, (.75, -.35, .1), (0, 90, -35), .21); continue
            shell(b, (x * .24 - .36, y * .24, 0), s=.21)
    return [b]
def crane():
    b = Part('Body')
    for x in (-1.6, 1.6):
        for y in (-1.6, 1.6): b.box((.35, .35, 7), (x, y, 3.5), c='rust', bev=.03)
    for z in (2.2, 4.6, 6.8): [b.box((3.5, .2, .2), (0, y, z), c='rust', bev=0) for y in (-1.6, 1.6)]; [b.box((.2, 3.5, .2), (x, 0, z), c='rust', bev=0) for x in (-1.6, 1.6)]
    for y in (-1.6, 1.6): b.box((.14, .14, 4.2), (0, y, 3.4), (0, 50, 0), 'iron', 0)
    b.box((3.0, 3.4, 2.2), (0, .6, 8.1), c='mustard', bev=.06); b.box((2.0, .05, .9), (0, -1.12, 8.4), c='sky', bev=0); b.box((3.3, 3.7, .2), (0, .6, 9.3), c='iron2', bev=.02)
    for x in (-.5, .5): b.tube([(x, -1.2, 8.6), (x * .6, -7.0, 13.4), (x * .3, -11.5, 15.0)], .12, 'rust', 4)
    for i in range(9): t = i / 9; b.box((1.0 * (1 - t * .5), .09, .09), (0, -1.5 - 9.4 * t, 9 + 5.9 * t ** .85), c='rust', bev=0)
    b.tube([(0, 1.6, 9.4), (0, -4, 12.6), (0, -11.4, 15.0)], .035, 'ink', 4); b.tube([(0, -11.3, 14.9), (0, -11.3, 8.5)], .035, 'ink', 4); b.torus(.3, .08, (0, -11.3, 8.2), (0, 90, 0), 'iron', 12, 5, arc=290)
    b.box((.5, .3, .6), (0, -11.3, 7.5), (0, 0, 20), 'green', .04); b.tube([(-.1, -11.3, 7.2), (-.15, -11.3, 6.5)], .1, 'green', 6); b.tube([(.12, -11.3, 7.2), (.2, -11.35, 6.7)], .1, 'green', 6); return [b]
def warehouse():
    b = Part('Body'); R.seed(4); W, D, H = 9, 6, 5.5; b.box((W, D, H), (0, 0, H / 2), c='rust', bev=0); b.box((W + .3, D + .3, .4), (0, 0, .2), c='stone2', bev=0); b.box((W + .3, D + .3, .25), (0, 0, H), c='cream', bev=0)
    b.prism([(-W / 2 - .2, 0), (W / 2 + .2, 0), (W / 2 - 1.4, 1.5), (1.0, 2.1), (.4, 1.2), (-.6, 1.9), (-1.6, 2.2)], D + .3, (0, 0, H + .1), c='iron2')
    for x in (-3.1, -1.0, 1.0, 3.1):
        lit = x in (-1.0,); b.box((1.0, .06, 1.3), (x, -D / 2 - .02, 3.7), c='glow' if lit else 'ink', bev=0, e=1 if lit else 0); b.box((1.2, .2, .12), (x, -D / 2 - .05, 3.0), c='cream', bev=0); b.box((.08, .1, 1.3), (x, -D / 2 - .05, 3.7), c='wood2', bev=0)
    b.box((2.4, .12, 2.4), (0, -D / 2 - .02, 1.4), c='green', bev=0); b.box((2.7, .16, .2), (0, -D / 2 - .04, 2.7), c='cream', bev=0); b.box((2.4, .14, .12), (0, -D / 2 - .05, 1.4), (0, 40, 0), 'wood2', 0)
    for i in range(12): b.cyl(R.uniform(.08, .2), .04, (R.uniform(-4, 4), -D / 2 - .01, R.uniform(.8, 5)), (90, 0, 0), 'ink', seg=7)
    return [b]
def bollard(): b = Part('Body'); b.lathe([(0, 0), (.3, 0), (.28, .08), (.17, .15), (.16, .5), (.27, .58), (.27, .68), (.15, .76), (0, .78)], c='iron', seg=16); b.torus(.2, .05, (0, 0, .3), (8, 5, 0), 'rope', 14, 5); b.torus(.2, .05, (0, 0, .4), (-6, 3, 0), 'rope', 14, 5); return [b]
def anchor(): b = Part('Body'); b.tube([(0, 0, .4), (0, 0, 5.4)], .24, 'iron', 6); b.torus(.5, .12, (0, 0, 5.9), (90, 0, 0), 'iron', 14, 5); b.tube([(-1.3, 0, 4.7), (1.3, 0, 4.7)], .16, 'iron', 6); b.tube([(-2.0, 0, 2.0), (-1.4, 0, .9), (0, 0, .3), (1.4, 0, .9), (2.0, 0, 2.0)], .24, 'iron', 6); [b.prism([(-.5, 0), (.5, 0), (0, .9)], .16, (x * 2.05, 0, 1.8), (0, x * 24, 0), 'iron', .02) for x in (-1, 1)]; return [b]
def ship(): # a battleship, from the front, forever
    b = Part('Body'); sec = [(-13, 0, .2), (-11, 2.0, 1.0), (-7, 3.6, 2.4), (-1, 4.4, 3.4), (7, 4.4, 3.6)]
    def hull(u, v):
        t = u * (len(sec) - 1); i = min(int(t), len(sec) - 2); f = t - i; y = sec[i][0] + (sec[i + 1][0] - sec[i][0]) * f; w = sec[i][1] + (sec[i + 1][1] - sec[i][1]) * f; k = sec[i][2] + (sec[i + 1][2] - sec[i][2]) * f; a = v * 2 - 1; s = 1 if a > 0 else -1; q = abs(a); return (s * (k + (w - k) * q ** .7) * min(1, q * 2.2), y + (1 - q) * 1.8 * (1 - u), q ** 1.4 * 8.2 + (1 - u) * q * 1.6)
    b.sheet(hull, 10, 14, 'steel', .15); b.sheet(lambda u, v: (hull(u, 0)[0] * (1 - 2 * v), hull(u, 0)[1], hull(u, 0)[2] - .1), 10, 2, 'wood3', .1); b.box((5.4, 5, 2.4), (0, 4.4, 9.2), c='steel', bev=.08); b.box((3.8, 3.4, 2.2), (0, 4.6, 11.4), c='iron', bev=.08); b.box((3.0, .06, .5), (0, 2.86, 11.8), c='lamp', bev=0, e=1); b.cyl(.9, 4, (0, 6.4, 13.2), (-6, 0, 0), 'coral', seg=16); b.cyl(.95, .8, (0, 6.2, 15.1), (-6, 0, 0), 'ink', seg=16); b.cyl(.12, 7, (0, 3.4, 15), c='iron2', seg=6); b.box((3, .1, .1), (0, 3.4, 16.8), c='iron2', bev=0)
    b.cyl(1.9, .9, (0, -3.4, 8.9), c='iron', seg=16); b.box((2.6, 2.6, 1.3), (0, -3.4, 9.8), c='steel', bev=.15)
    for x in (-.7, 0, .7): b.cyl(.2, 5, (x, -6.6, 10.2 + abs(x) * .5), (86 - x * 9, 0, x * 4), 'iron2', seg=10)
    for x in (-1, 1): b.box((.1, 1.2, 1.2), (x * 3.0, -8.4, 7), (0, x * 24, x * 34), 'cream', 0); b.torus(.4, .1, (x * 1.9, -11.2, 7.2), (0, 90, x * 50), 'iron2', 12, 5)
    b.ball(1.3, (3.2, -5.8, 4.6), (.5, 1.2, 1), c='black', sub=1); return [b]
def sub():
    b = Part('Body'); b.lathe([(0, -9), (1.0, -8.2), (1.7, -5), (1.8, 0), (1.5, 5), (.6, 8.6), (0, 9)], (0, 0, 1.8), (90, 0, 0), 'iron', 16); b.box((1.6, 4.0, 2.2), (0, -.8, 4.2), c='iron2', bev=.2); b.cyl(.12, 2.6, (0, -1.2, 6.2), c='steel', seg=8); b.box((.2, .5, .26), (0, -1.4, 7.5), c='steel', bev=.03); b.box((5, 1.2, .14), (0, 7.4, 1.8), c='iron2', bev=.02); b.box((.14, 1.4, 4), (0, 7.6, 1.8), c='iron2', bev=.02); b.box((3.4, .9, .12), (0, -5.6, 2.2), c='iron2', bev=.02)
    b.box((.9, .02, 1.2), (.82, -.8, 4.4), (0, 0, 90), 'cream', 0); [b.ball(.09, (1.4 * x, y * 1.6, 3.0), c='brass', sub=1) for x in (-1, 1) for y in range(-3, 4)]; return [b]
def seamine(): b = Part('Body'); b.ball(.8, (0, 0, .85), c='iron2', sub=2); [b.cyl(.1, .3, tuple(Vector((0, 0, .85)) + Vector(d).normalized() * .88), tuple(math.degrees(a) for a in Vector(d).to_track_quat('Z', 'Y').to_euler()), 'coral', .07, 8) for d in ((1, 0, .3), (-1, 0, .3), (0, 1, .3), (0, -1, .3), (0, 0, 1), (.7, .7, 1), (-.7, -.7, 1), (.7, -.7, -.4), (-.7, .7, -.4))]; b.torus(.82, .05, (0, 0, .85), c='rust', seg=18, ring=4); return [b]
def boat():
    b = Part('Body')
    def hull(u, v): y = (u - .5) * 5.6; w = 1.15 * math.sqrt(max(0, 1 - (abs(u - .45) / .57) ** 2.6)); a = v * 2 - 1; return (a * w * (1 - .15 * (1 - abs(a))), y, .1 + abs(a) ** 2.2 * .95 + .25 * (2 * u - 1) ** 2)
    b.sheet(hull, 10, 8, 'canvas', .08); [b.box((1.9 - abs(y) * .3, .32, .07), (0, y, .72), c='wood', bev=.01) for y in (-1.5, 0, 1.4)]; b.tube([hull(i / 12, 0) for i in range(13)], .05, 'coral', 4); b.tube([hull(i / 12, 1) for i in range(13)], .05, 'coral', 4); b.cyl(.06, 3.0, (.2, .2, .95), (84, 0, 12), 'wood3', seg=6); return [b]
def standpipe():
    b = Part('Body'); b.box((1.1, 1.1, .2), (0, 0, .1), c='stone2', bev=.03); b.cyl(.2, 3.2, (0, 0, 1.7), c='coral', seg=12); b.cyl(.28, .3, (0, 0, .5), c='iron', seg=12); b.cyl(.28, .22, (0, 0, 2.0), c='iron', seg=12); b.tube([(0, 0, 3.2), (0, 0, 3.7), (0, -.4, 3.9), (0, -.8, 3.7)], .17, 'coral', 6); b.torus(.34, .05, (0, .3, 2.6), (90, 0, 0), 'brass', 14, 5); b.box((.62, .05, .05), (0, .3, 2.6), c='brass', bev=0); b.cyl(.05, .4, (0, .2, 2.6), (90, 0, 0), 'brass', seg=6); b.ball(.12, (0, 0, 3.95), c='lamp', sub=1, e=1); return [b]
def windmill():
    b = Part('Body'); b.lathe([(0, 0), (3.2, 0), (2.1, 8.5), (0, 8.5)], c='cream', seg=16); b.lathe([(2.5, 8.4), (2.3, 9.2), (1.2, 10.6), (0, 11.0)], c='rust', seg=16); b.box((1.4, .3, 2.4), (0, -3.0, 1.2), (12, 0, 0), 'green', .02); b.box((.9, .3, .9), (0, -2.45, 5.6), (7, 0, 0), 'lamp', 0, e=1); b.ball(1.0, (1.7, -2.0, 3.4), (1, 1, 1.2), c='black', sub=1); heap(b, 14, 4.4, .1)
    b.box((1.0, .06, .3), (0, -2.62, 4.9), (7, 0, 0), 'cream', 0); s = Part('Sails', (0, -2.7, 9.3)); s.cyl(.3, .8, (0, -2.6, 9.3), (90, 0, 0), 'wood2', seg=10)
    for i in range(4):
        a = i * 90 + 20; m = lambda x, z: (x * math.cos(math.radians(a)) + z * math.sin(math.radians(a)), -2.95, 9.3 - x * math.sin(math.radians(a)) + z * math.cos(math.radians(a)))
        L = 7 if i != 2 else 3; s.box((.24, .16, L), m(0, L / 2), (0, a, 0), 'wood2', 0)
        for k in range(int(L) - 1): s.box((1.3, .06, .1), m(.6, 1.6 + k), (0, a, 0), 'wood', 0); (k % 2 or i == 1) and s.box((1.0, .03, .8), m(.65, 2.0 + k), (0, a, 0), 'canvas', 0)
    return [b, s]
def chapel():
    b = Part('Body'); R.seed(11); b.box((5, 5, 11), (0, 0, 5.5), c='stone', bev=0); b.box((5.4, 5.4, .5), (0, 0, 8), c='cream', bev=0); b.box((5.4, 5.4, .6), (0, 0, .3), c='stone2', bev=0)
    for r in (0, 90, 180, 270): c, s = math.cos(math.radians(r)), math.sin(math.radians(r)); b.prism([(-.8, 0), (.8, 0), (.8, 1.6), (0, 2.4), (-.8, 1.6)], .1, (s * 2.5, -c * 2.5, 8.4), (0, 0, r), 'ink')
    b.lathe([(3.7, 0), (0, 7)], (0, 0, 11), c='iron2', seg=6); b.box((3.4, 3.4, 5), (2.4, .6, 13.6), (20, 30, 0), 'black', 0); b.box((.16, .16, 1.8), (0, 0, 18.4), (0, 16, 0), 'brass', 0); b.box((1.0, .16, .16), (.05, 0, 18.7), (0, 16, 0), 'brass', 0); b.prism([(-1, 0), (1, 0), (1, 2.4), (0, 3.4), (-1, 2.4)], .12, (0, -2.5, .5), c='wood2'); b.cyl(1.0, .1, (0, -2.52, 6), (90, 0, 0), 'coral', seg=14, e=.5); heap(b, 20, 4.6, .1); return [b]
def grave():
    b = Part('Body'); b.box((.12, .08, 1.3), (0, 0, .55), (4, 5, 0), 'wood', 0); b.box((.75, .08, .12), (0, -.02, .82), (4, 8, 0), 'wood', 0); b.lathe([(.2, 0), (.15, .03), (.14, .1), (.09, .16), (0, .18)], (.03, 0, 1.16), (10, 12, 0), 'moss', 14); b.box((.3, .02, .14), (0, -.07, .82), (4, 8, 0), 'cream', 0); return [b]
def rock(): b = Part('Body'); b.ball(1.2, (0, 0, .5), (1.2, 1, .7), c='stone2', sub=2, rough=.9); return [b]
def pole(): b = Part('Body'); b.box((.22, .22, 7), (0, 0, 3.4), (4, 6, 0), 'wood2', 0); b.box((2.2, .12, .14), (.35, -.2, 6.1), (4, 12, 0), 'wood2', 0); b.box((1.6, .12, .14), (.3, -.18, 5.4), (4, 3, 0), 'wood2', 0); [b.cyl(.06, .18, (.35 + x, -.2, 6.26 - x * .2), c='sky', seg=6) for x in (-.9, -.4, .4, .9)]; b.tube([(1.2, -.2, 6.0), (1.7, -.4, 3.5), (1.4, -.2, 1.0), (2.2, 0, .05)], .018, 'ink', 4); return [b]
def trench():
    b = Part('Body'); R.seed(8)
    for i in range(12): b.box((.34, .08, R.uniform(1.4, 2.0)), (-2.05 + i * .37, R.uniform(-.03, .03), .85), (R.uniform(-4, 4), R.uniform(-3, 3), 0), R.choice(['wood', 'wood2', 'wood3']), 0)
    for z in (.5, 1.3): b.box((4.6, .1, .14), (0, -.08, z), c='wood2', bev=0)
    b.box((.5, .02, .34), (-.9, -.15, 1.25), (0, -6, 0), 'cream', 0); [b.box((.4 - k * .1, .03, .04), (-.9, -.16, 1.34 - k * .09), (0, -6, 0), 'ink', 0) for k in range(3)]; return [b]
def cafe(): # it really was the best thing on the front
    b = Part('Body'); b.box((2.6, 2.2, .2), (0, 0, .1), c='stone2', bev=.03); b.box((1.7, 1.5, .06), (0, 0, .2), c='black', bev=0); [b.box((1.6, .3, .06), (0, -.55 + i * .32, .16 - i * .22), c='wood3', bev=0) for i in range(4)]; b.box((1.8, .12, 1.6), (0, .85, 1.0), (-14, 0, 0), 'green', .02); b.box((.12, .12, 2.6), (1.6, -.6, 1.3), c='wood2', bev=0); b.box((1.7, .08, .7), (1.2, -.7, 2.4), (0, -4, 0), 'cream', .02)
    for i, w in enumerate((1.2, .8)): b.box((w, .09, .1), (1.2, -.705, 2.52 - i * .22), (0, -4, 0), 'red' if i == 0 else 'ink', 0)
    b.prism([(-.14, .1), (.14, .1), (.14, -.02), (.28, -.02), (0, -.24), (-.28, -.02), (-.14, -.02)], .09, (1.2, -.7, 1.85), c='red'); b.lathe([(0, 0), (.16, .02), (.2, .2), (.17, .2), (0, .05)], (-1.0, -.8, .55), c='white', seg=12); b.box((.5, .5, .5), (-1.0, -.8, .3), c='wood', bev=.01); b.ball(.1, (.0, -.9, .5), c='lamp', sub=1, e=1); return [b]
def searchlight():
    b = Part('Body'); b.box((2.0, 2.0, .3), (0, 0, .15), c='iron2', bev=.04); b.cyl(.5, .8, (0, 0, .7), c='iron', seg=14); l = Part('Lamp', (0, 0, 1.9)); [l.box((.14, .5, 1.5), (x * .95, 0, 1.6), c='iron', bev=.02) for x in (-1, 1)]; l.cyl(.82, 1.1, (0, -.1, 1.95), (75, 0, 0), 'moss', seg=18); l.cyl(.74, .06, (0, -.68, 2.1), (75, 0, 0), 'glow', seg=18, e=1); l.torus(.82, .05, (0, -.64, 2.09), (75, 0, 0), 'brass', 18, 5); return [b, l]
def fence(): b = Part('Body'); [b.box((.08, .08, 1.1), (x, 0, .55), c='iron2', bev=0) for x in (-1, 0, 1)]; b.box((2.05, .06, .06), (0, 0, 1.08), c='iron2', bev=0); b.box((2.05, .05, .05), (0, 0, .6), (0, 2, 0), 'iron2', 0); return [b]
def press(): # the Mint's own coin press, now a landmark
    b = Part('Body'); b.box((3.2, 2.4, .6), (0, 0, .3), c='iron2', bev=.05); [b.box((.5, 1.0, 4.4), (x * 1.2, 0, 2.6), c='green', bev=.05) for x in (-1, 1)]; b.box((3.4, 1.4, 1.0), (0, 0, 5.0), c='green', bev=.08); b.cyl(.3, 2.6, (0, 0, 3.6), c='steel', seg=12); b.cyl(.8, .5, (0, 0, 2.2), c='steel', seg=16); b.cyl(.9, .6, (0, 0, .9), c='iron', seg=16); b.torus(1.2, .12, (0, 0, 6.1), c='brass', seg=18, ring=5); b.box((2.4, .12, .12), (0, 0, 6.1), c='brass', bev=0); b.box((.12, 2.4, .12), (0, 0, 6.1), c='brass', bev=0); b.cyl(.15, .8, (0, 0, 5.8), c='steel', seg=8); b.box((1.4, .05, .4), (0, -.72, 5.0), c='brass', bev=.01)
    b.tube([(.5, -.5, 1.25), (.9, -.9, 1.3), (1.0, -1.2, .9)], .09, 'green', 6); b.box((.12, .08, .16), (1.0, -1.25, .75), c='grey', bev=.02); b.ball(.4, (.3, -.4, 1.2), (1, 1, .1), c='blood', sub=1); return [b]
ALL = dict(column=column, column2=column2, wall=wall, wall2=wall2, wall3=wall3, rubble=rubble, statue=statue, sandbags=sandbags, wire=wire, floodlight=floodlight, gate=gate, deadtree=deadtree, tank=tank, plane=plane, drum=drum, crates=crates, loose=loose, standing=standing, crane=crane, warehouse=warehouse, bollard=bollard, anchor=anchor, ship=ship, sub=sub, seamine=seamine, boat=boat, standpipe=standpipe, windmill=windmill, chapel=chapel, grave=grave, rock=rock, pole=pole, trench=trench, cafe=cafe, searchlight=searchlight, fence=fence, press=press)
