"""Characters, helpers and the things you walk up to."""
import math
from kit import *

def moth(name, big, body, wing, wing2, apron):
    k = 1.0 if big else .72; b = Part('Body')
    b.lathe([(0, 0), (.2, .02), (.3, .18), (.31, .4), (.24, .66), (.15, .82), (.0, .86)], c=body, seg=16, sc=(k, k * .9, k))
    for z, r in ((.2, .305), (.36, .315), (.52, .29)): b.torus(r * k, .035 * k, (0, 0, z * k), c='fur', seg=20, ring=6, sc=(1, .9, 1))
    b.sheet(lambda u, v: (math.sin((u - .5) * 2.1) * .325 * k, -math.cos((u - .5) * 2.1) * .3 * k, (.1 + .5 * v) * k), 10, 5, apron, .015)
    b.box((.16 * k, .02, .1 * k), (0, -.315 * k, .27 * k), c='cream', bev=.01)
    for i in range(9): a = i / 9 * 2 * math.pi; b.ball(.12 * k, (math.cos(a) * .15 * k, math.sin(a) * .14 * k, .8 * k), c='fur', sub=1, rough=.2)
    h = Part('Head', (0, 0, .92 * k)); h.ball(.23 * k, (0, 0, 1.04 * k), (1, .92, .95), c='fur', sub=3)
    for s in (-1, 1):
        h.ball(.082 * k, (s * .115 * k, -.17 * k, 1.06 * k), (1, .7, 1.1), c='black', sub=2); h.ball(.022 * k, (s * .095 * k, -.23 * k, 1.1 * k), c='white', sub=1, e=.9)
        pts = [(s * .07 * k, -.03 * k, 1.23 * k), (s * .15 * k, -.09 * k, 1.42 * k), (s * .3 * k, -.13 * k, 1.5 * k)]; h.tube(pts, .012 * k, 'wood2', 6)
        for j in range(8):
            t = j / 7; x = (.1 + .2 * t) * k * s; z = (1.33 + .17 * t ** .6) * k; h.box((.012 * k, .012 * k, .11 * k * (1 - .5 * t)), (x, -.08 * k, z), (0, s * (35 + 25 * t), 0), 'moth2', 0)
    h.tube([(-.05 * k, -.215 * k, .955 * k), (0, -.225 * k, .94 * k), (.05 * k, -.215 * k, .955 * k)], .008 * k, 'wood2', 5)
    if big:
        h.torus(.09 * k, .01, (-.115 * k, -.225 * k, 1.06 * k), (90, 0, 0), 'brass', 18, 6); h.torus(.09 * k, .01, (.115 * k, -.225 * k, 1.06 * k), (90, 0, 0), 'brass', 18, 6)
        h.box((.2 * k, .05 * k, .035 * k), (0, -.215 * k, .985 * k), c='white', bev=.015)
    else:
        h.torus(.235 * k, .03 * k, (0, 0, 1.13 * k), (12, 0, 0), 'coral', 20, 6); h.cyl(.07 * k, .05 * k, (-.09 * k, -.2 * k, 1.21 * k), (75, 0, 0), 'brass', seg=12); h.cyl(.07 * k, .05 * k, (.09 * k, -.2 * k, 1.21 * k), (75, 0, 0), 'brass', seg=12)
    parts = [b, h]
    for s, n in ((-1, 'WingL'), (1, 'WingR')):
        w = Part(n, (s * .1 * k, .2 * k, .6 * k)); up = [(0, .05), (.25, .5), (.62, .72), (.85, .6), (.8, .3), (.5, .02), (.12, -.08)]; lo = [(0, 0), (.4, -.02), (.66, -.2), (.62, -.48), (.34, -.6), (.1, -.35)]
        w.prism([(s * x * k + s * .1 * k, z * k + .6 * k) for x, z in up], .025, (0, .24 * k, 0), c=wing, bev=.008); w.prism([(s * x * k + s * .08 * k, z * k + .56 * k) for x, z in lo], .025, (0, .27 * k, 0), c=wing2, bev=.008)
        w.cyl(.12 * k, .035, (s * .66 * k, .235 * k, 1.04 * k), (90, 0, 0), wing2, seg=16); w.cyl(.065 * k, .045, (s * .66 * k, .235 * k, 1.04 * k), (90, 0, 0), 'black', seg=14); w.cyl(.07 * k, .035, (s * .48 * k, .265 * k, .27 * k), (90, 0, 0), wing, seg=14)
        parts.append(w)
    return parts
def vellum(): return moth('vellum', True, 'moth2', 'moth', 'stone2', 'deep')
def tansy(): return moth('tansy', False, 'moth', 'mustard', 'coral', 'teal')

def owl():
    b = Part('Body'); b.lathe([(0, -.2), (.1, -.18), (.17, -.05), (.18, .08), (.13, .2), (0, .24)], c='wood3', seg=14, sc=(1, .9, 1)); b.ball(.13, (0, -.07, -.03), (1, .8, 1.15), c='cream', sub=2)
    b.ball(.15, (0, -.02, .25), (1.1, .95, .88), c='wood3', sub=2)
    for s in (-1, 1):
        b.cyl(.082, .03, (s * .07, -.13, .27), (80, 0, s * 12), 'cream', seg=16); b.cyl(.052, .035, (s * .07, -.14, .27), (80, 0, s * 12), 'mustard', seg=14, e=.45); b.ball(.03, (s * .068, -.155, .272), c='black', sub=1)
        b.prism([(0, 0), (s * .05, .11), (s * .085, -.01)], .04, (s * .055, -.0, .33), c='wood2', bev=.008); b.tube([(s * .06, -.05, -.17), (s * .06, -.09, -.24)], .018, 'mustard', 6)
        for t in (-1, 0, 1): b.tube([(s * .06, -.09, -.24), (s * .06 + t * .035, -.15, -.27)], .01, 'mustard', 5)
    b.cyl(.025, .06, (0, -.17, .23), (110, 0, 0), 'coral', r2=0, seg=6); b.prism([(-.08, 0), (.08, 0), (.05, -.16), (0, -.13), (-.05, -.16)], .025, (0, .13, -.1), (25, 0, 0), 'wood2', .006); parts = [b]
    for s, n in ((-1, 'WingL'), (1, 'WingR')):
        w = Part(n, (s * .14, .02, .12)); poly = [(0, .06), (.25, .1), (.5, .05), (.56, -.04), (.45, -.03), (.44, -.1), (.33, -.07), (.31, -.14), (.2, -.09), (.17, -.15), (.03, -.08)]
        w.prism([(s * (x + .14), z + .12) for x, z in poly], .03, (0, .02, 0), (0, 0, 0), 'wood2', .008); w.prism([(s * (x * .6 + .14), z * .6 + .14) for x, z in poly], .04, (0, .02, 0), c='wood3', bev=.008); parts.append(w)
    return parts

def paperlantern():
    b = Part('Body'); b.lathe([(.16, 0), (.24, .1), (.34, .3), (.37, .5), (.33, .72), (.2, .86), (0, .9)], c='lamp', seg=12, e=.62)
    for z, r in ((.0, .165), (.3, .345), (.6, .36)): b.torus(r, .012, (0, 0, z), c='coral', seg=24, ring=5, e=.15)
    b.ball(.05, (0, 0, -.02), (1, 1, 1.4), c='glow', e=1)
    for i in range(4): a = i * math.pi / 2 + .78; b.tube([(math.cos(a) * .16, math.sin(a) * .16, 0), (math.cos(a) * .15, math.sin(a) * .15, -.32)], .008, 'rope', 5)
    b.lathe([(0, -.52), (.13, -.52), (.17, -.32), (.18, -.31), (.16, -.33), (.11, -.49), (0, -.49)], c='wood3', seg=14)
    for z, r in ((-.46, .146), (-.38, .163)): b.torus(r, .012, (0, 0, z), c='wood2', seg=18, ring=5)
    return [b]

def gramophone():
    # hangs mouth down from a cable: origin at the mouth, 1.5 m tall
    b = Part('Body'); b.lathe([(.05, 1.25), (.07, 1.0), (.14, .7), (.3, .38), (.58, .12), (.8, .02), (.84, 0), (.8, .0), (.55, .08), (.26, .36), (.1, .7)], c='brass', seg=12)
    for i in range(12): a = i / 12 * 2 * math.pi; b.tube([(math.cos(a) * r, math.sin(a) * r, z) for r, z in ((.07, 1.0), (.145, .7), (.305, .385), (.585, .125), (.82, .02))], .009, 'coral', 5)
    b.torus(.83, .028, (0, 0, .01), c='coral', seg=36, ring=7); b.tube([(0, 0, 1.2), (0, 0, 1.4), (.1, 0, 1.52), (.26, 0, 1.5), (.3, 0, 1.36)], .045, 'brass', 10)
    b.box((.62, .5, .22), (.3, 0, 1.26), c='wood2', bev=.03); b.box((.66, .54, .04), (.3, 0, 1.38), c='wood3', bev=.012); b.tube([(.62, 0, 1.26), (.74, 0, 1.26), (.74, 0, 1.14)], .014, 'brass', 6); b.ball(.03, (.74, 0, 1.12), c='coral')
    r = Part('Record', (.3, 0, 1.42)); r.cyl(.22, .02, (.3, 0, 1.42), c='ink', seg=28); r.cyl(.08, .026, (.3, 0, 1.42), c='coral', seg=18); r.box((.1, .02, .004), (.42, 0, 1.432), c='iron', bev=0); return [b, r]

def moonwell():
    b = Part('Body')
    for i in range(14): a = i / 14 * 2 * math.pi; b.box((.42, .34, .3), (math.cos(a) * 1.0, math.sin(a) * 1.0, .06), (0, 0, math.degrees(a) + 90), 'stone' if i % 2 else 'stone2', .05)
    b.cyl(.92, .04, (0, 0, .02), c='sky', seg=28, e=.9); return [b]

def firefly():
    b = Part('Body'); b.ball(.05, (0, .03, 0), (.8, 1.3, .8), c='lamp', sub=1, e=1); b.ball(.032, (0, -.05, 0), c='ink', sub=1)
    for s in (-1, 1): b.prism([(0, 0), (s * .1, .05), (s * .12, .01), (s * .05, -.02)], .006, (0, -.02, .03), (70, 0, 0), 'sky', e=.4)
    return [b]

def slingshot():
    b = Part('Frame'); b.cyl(1.35, .16, (0, 0, .08), c='stone', seg=28, bev=.04); b.cyl(1.1, .12, (0, 0, .2), c='wood', seg=24, bev=.03)
    for i in range(12): a = i * math.pi / 6; b.ball(.045, (math.cos(a) * 1.0, math.sin(a) * 1.0, .265), c='brass', sub=1)
    b.tube([(0, 0, .2), (0, .02, .9), (0, .02, 1.35)], lambda t: .19 - .04 * t, 'wood2', 12)
    for s in (-1, 1): b.tube([(0, .02, 1.25), (s * .28, .02, 1.6), (s * .6, .02, 2.0), (s * .68, .02, 2.6)], lambda t: .15 - .04 * t, 'wood2', 12); b.torus(.12, .03, (s * .68, .02, 2.5), c='brass'); b.ball(.13, (s * .69, .02, 2.68), c='coral')
    b.torus(.17, .035, (0, .02, 1.2), c='rope'); b.torus(.17, .035, (0, .02, 1.12), c='rope')
    b.box((.5, .5, .5), (.95, -.35, .5), (0, 0, 20), 'teal', .05); b.box((.36, .02, .22), (.86, -.6, .56), (0, 0, 20), 'cream', .008)
    c = Part('Cup', (0, -.55, 1.9)); c.lathe([(0, 1.7), (.2, 1.74), (.3, 1.88), (.32, 1.98), (.3, 1.98), (.18, 1.79), (0, 1.75)], (0, -.55, 0), c='coral', seg=18)
    h = Part('Hopper'); h.lathe([(.1, .3), (.12, .75), (.42, 1.15), (.46, 1.16), (.44, 1.12), (.14, .74)], (-1.1, -.35, 0), c='brass', seg=18); h.torus(.45, .03, (-1.1, -.35, 1.15), c='coral', seg=26); return [b, c, h]

def stall():
    b = Part('Body'); W = 4.6
    b.box((W, 1.0, .95), (0, 0, .475), c='teal', bev=.04); b.box((W + .25, 1.25, .1), (0, -.03, 1.0), c='wood3', bev=.03)
    for i in range(9): b.box((.36, .04, .7), (-2.04 + i * .51, -.51, .47), c='cream' if i % 2 else 'deep', bev=.015)
    for s in (-1, 1): b.cyl(.07, 3.0, (s * 2.2, -.5, 1.5), c='wood2', seg=10); b.cyl(.07, 3.2, (s * 2.2, .9, 1.6), c='wood2', seg=10); b.ball(.11, (s * 2.2, -.5, 3.02), c='brass')
    b.sheet(lambda u, v: ((u - .5) * 5.1, .95 - 2.1 * v, 3.25 - .55 * v - .12 * math.sin(v * math.pi)), 16, 6, 'cream', .03, stripe=('coral', 1, 'u'))
    for i in range(16): b.prism([(-.155, 0), (.155, 0), (.13, -.17), (0, -.26), (-.13, -.17)], .03, (-2.39 + i * .3188, -1.16, 2.72), c='coral' if i % 2 else 'cream')
    b.box((W, .08, 2.1), (0, .92, 1.95), c='navy', bev=.02)
    for z in (1.55, 2.15): b.box((W - .2, .4, .05), (0, .72, z), c='wood3', bev=.012)
    b.box((2.7, .1, .55), (0, -1.12, 3.32), c='navy', bev=.04); b.box((2.8, .06, .65), (0, -1.08, 3.32), c='brass', bev=.04)
    cols = ['coral', 'mustard', 'sky', 'lilac', 'green', 'pink', 'cream', 'rust']; random.seed(5)
    for z in (1.58, 2.18):
        x = -2.0
        while x < 2.0:
            w = random.uniform(.12, .3); h = random.uniform(.14, .4); col = random.choice(cols); q = random.random()
            if q < .4: b.box((w, .22, h), (x + w / 2, .72, z + h / 2), c=col, bev=.02)
            elif q < .75: b.lathe([(0, 0), (w * .45, 0), (w * .5, h * .5), (w * .25, h * .8), (w * .28, h), (0, h)], (x + w / 2, .72, z), c=col, seg=12)
            else: b.ball(w * .5, (x + w / 2, .72, z + w * .5), c=col, sub=2)
            x += w + random.uniform(.05, .16)
    for x in (-1.6, 1.6): b.tube([(x, -.6, 2.86), (x, -.6, 2.6)], .012, 'iron', 5); b.lathe([(.05, .3), (.13, .22), (.15, .1), (.1, 0), (0, 0)], (x, -.6, 2.32), c='lamp', seg=12, e=1)
    b.box((.5, .35, .3), (1.7, -.15, 1.2), c='brass', bev=.05); b.box((.42, .06, .16), (1.7, -.25, 1.42), (20, 0, 0), 'cream', .02); b.lathe([(0, 0), (.12, 0), (.1, .06), (.02, .1), (.02, .13), (0, .13)], (-1.8, -.2, 1.05), c='brass', seg=14)
    return [b]

def chart():
    # the star chart: a big brass-rimmed disc on an easel, with a little telescope
    b = Part('Body')
    for x, y, tx in ((-.75, .1, -.25), (.75, .1, .25), (0, 1.0, 0)): b.tube([(x, y, 0), (tx, .12 if y < .5 else .2, 2.7)], .055, 'wood2', 8)
    b.cyl(1.2, .08, (0, -.02, 1.75), (90, 0, 0), 'navy', seg=48); b.torus(1.2, .06, (0, -.05, 1.75), (90, 0, 0), 'brass', 48); b.torus(.8, .012, (0, -.07, 1.75), (90, 0, 0), 'brass', 40, 5); b.torus(.42, .012, (0, -.07, 1.75), (90, 0, 0), 'brass', 30, 5)
    random.seed(9)
    for i in range(46):
        a = random.uniform(0, 6.283); r = 1.08 * math.sqrt(random.random()); b.ball(random.choice((.014, .02, .032)), (math.cos(a) * r, -.07, 1.75 + math.sin(a) * r), (1, .5, 1), c=random.choice(['glow', 'white', 'sky', 'pink']), sub=1, e=1)
    for q in ([(-.6, .3), (-.3, .55), (0, .4), (.2, .1)], [(.2, .1), (.55, -.1), (.7, -.45)], [(-.5, -.3), (-.2, -.55), (.1, -.4)]):
        b.tube([(x, -.068, 1.75 + z) for x, z in q], .007, 'glow', 4, e=.8)
        for x, z in q: b.ball(.042, (x, -.07, 1.75 + z), (1, .5, 1), c='glow', sub=1, e=1)
    b.box((1.7, .3, .07), (0, -.12, .5), c='wood3', bev=.02); t = Part('Scope', (1.35, -.2, 1.2))
    for a in (0, 120, 240): t.tube([(1.35 + math.cos(math.radians(a)) * .4, -.2 + math.sin(math.radians(a)) * .4, 0), (1.35, -.2, 1.15)], .03, 'wood2', 7)
    d = Vector((0, -.6, .55)).normalized(); o = Vector((1.35, -.2, 1.25)); t.tube([o - d * .35, o, o + d * .1], .07, 'brass', 12); t.tube([o + d * .1, o + d * .6], .095, 'coral', 14); t.torus(.095, .02, tuple(o + d * .6), (47.5, 0, 0), 'brass'); return [b, t]

def mantel():
    b = Part('Body'); b.box((3.4, .5, .12), (0, 0, 1.5), c='wood3', bev=.03); b.box((3.4, .5, .12), (0, 0, .95), c='wood3', bev=.03); b.box((3.5, .56, .3), (0, 0, .15), c='wood2', bev=.04); b.box((3.3, .06, 1.6), (0, .22, .95), c='navy', bev=.02)
    for x in (-1.65, 1.65): b.box((.16, .5, 1.75), (x, 0, .9), c='wood2', bev=.03)
    b.prism([(-1.8, 0), (1.8, 0), (1.3, .3), (0, .5), (-1.3, .3)], .5, (0, 0, 1.75), c='wood2', bev=.03); b.ball(.12, (0, -.25, 1.98), (1, .4, 1), c='brass')
    for z in (1.01, 1.56):
        for i in range(6): b.lathe([(0, 0), (.1, 0), (.1, .03), (.04, .06), (.07, .1), (0, .1)], (-1.35 + i * .54, -.02, z), c='brass', seg=12)
    return [b]

def jar():
    b = Part('Glass'); b.lathe([(0, 0), (.09, 0), (.115, .03), (.12, .2), (.08, .27), (.06, .3), (.06, .33)], c='sky', seg=16, e=.35); b.cyl(.065, .07, (0, 0, .35), c='wood3', seg=12, bev=.012); b.torus(.066, .012, (0, 0, .3), c='coral', seg=16, ring=6)
    b.prism([(-.06, -.05), (.06, -.05), (.06, .05), (-.06, .05)], .02, (0, -.115, .13), c='cream'); b.ball(.045, (0, 0, .14), c='glow', sub=2, e=1); return [b]

ALL = dict(vellum=vellum, tansy=tansy, owl=owl, paperlantern=paperlantern, gramophone=gramophone, moonwell=moonwell, firefly=firefly, slingshot=slingshot, stall=stall, chart=chart, mantel=mantel, jar=jar)
