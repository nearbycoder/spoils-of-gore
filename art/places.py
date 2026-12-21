"""Scenery for the three basins."""
import math
from kit import *

# ---------------------------------------------------------------- lido
def lamppost():
    b = Part('Body'); b.lathe([(0, 0), (.2, 0), (.2, .08), (.13, .14), (.1, .4), (.055, .5), (.05, 2.7), (.08, 2.76), (.0, 2.8)], c='iron', seg=12)
    b.tube([(0, 0, 2.7), (0, -.05, 3.0), (0, -.25, 3.15), (0, -.45, 3.05)], .035, 'iron', 8); b.lathe([(0, .16), (.09, .14), (.24, .0), (.22, -.01), (0, .0)], (0, -.47, 2.93), c='coral', seg=16); b.ball(.12, (0, -.47, 2.88), c='lamp', e=1); b.torus(.1, .02, (0, 0, .5), c='brass'); return [b]
def deckchair(stripe='coral'):
    b = Part('Body')
    for x in (-.3, .3): b.tube([(x, .55, .02), (x, -.4, .75)], .022, 'wood3', 6); b.tube([(x * .92, -.45, .02), (x * .92, .6, .98)], .022, 'wood3', 6)
    for y, z in ((.6, .98), (-.4, .75), (.55, .03), (-.45, .03)): b.tube([(-.33, y, z), (.33, y, z)], .02, 'wood3', 6)
    b.sheet(lambda u, v: ((u - .5) * .56, .6 - 1.0 * v, .98 - .23 * v - .62 * math.sin(v * math.pi) * (.55 + .45 * v) * .85), 8, 12, 'cream', .012, stripe=(stripe, 1, 'u')); return [b]
def deckchair2(): return deckchair('teal')
def parasol():
    b = Part('Body'); b.cyl(.03, 2.4, (0, 0, 1.2), c='wood3', seg=8); b.cyl(.3, .12, (0, 0, .06), c='stone', seg=16, bev=.03)
    b.sheet(lambda u, v: (math.cos(u * 6.2832) * 1.35 * v, math.sin(u * 6.2832) * 1.35 * v, 2.5 - .5 * v ** 1.5 - .05 * v * abs(math.sin(u * 6.2832 * 4))), 32, 6, 'cream', .015, stripe=('coral', 4, 'u')); b.ball(.06, (0, 0, 2.55), c='brass'); return [b]
def cabins():
    # a run of five changing cabins, 6 m wide
    b = Part('Body'); cols = ['coral', 'mustard', 'teal', 'pink', 'sky']
    for i, c in enumerate(cols):
        x = -2.4 + i * 1.2; b.box((1.12, 1.3, 2.1), (x, 0, 1.05), c='cream', bev=.03)
        for j in range(5): b.box((.1, .03, 2.0), (x - .44 + j * .22, -.655, 1.03), c=c, bev=.008)
        b.box((.66, .06, 1.62), (x, -.67, .85), c=c, bev=.02); b.box((.5, .04, .1), (x, -.71, 1.45), c='cream', bev=.01); b.cyl(.09, .04, (x, -.71, 1.2), (90, 0, 0), 'ink', seg=14); b.ball(.035, (x + .24, -.72, .85), c='brass')
        b.prism([(-.66, 0), (.66, 0), (0, .5)], 1.5, (x, 0, 2.1), c=c, bev=.02); b.prism([(-.45, .05), (.45, .05), (0, .38)], 1.54, (x, 0, 2.1), c='cream')
    b.box((6.2, 1.7, .12), (0, -.05, .04), c='wood3', bev=.02); return [b]
def divingtower():
    b = Part('Body'); b.box((2.4, 2.0, .4), (0, .8, .2), c='stone', bev=.06)
    for x in (-.8, .8):
        b.tube([(x, 1.5, .3), (x, .9, 3.0), (x, .7, 6.2)], .13, 'cream', 10); b.tube([(x, .2, .3), (x, .55, 3.0), (x, .6, 6.2)], .1, 'cream', 10)
    for z, l, w in ((3.0, 3.4, 1.7), (6.1, 4.2, 1.9)):
        b.box((w, l, .16), (0, .9 - l / 2 + .8, z), c='coral', bev=.05); b.box((w * .55, 1.5, .08), (0, -l + 1.2, z + .02), c='white', bev=.03)
        for x in (-w / 2, w / 2): b.tube([(x, 1.6, z), (x, 1.6, z + .95), (x, -.4, z + .95), (x, -.6, z)], .03, 'brass', 7)
    for i in range(16): b.tube([(-.3, 1.75 - i * .02, .5 + i * .38), (.3, 1.75 - i * .02, .5 + i * .38)], .025, 'brass', 6)
    for x in (-.32, .32): b.tube([(x, 1.8, .2), (x, 1.42, 7.0)], .03, 'brass', 7)
    b.tube([(0, 1.0, 6.2), (0, 1.0, 8.4)], .03, 'cream', 6); b.prism([(0, 0), (.9, -.25), (0, -.5)], .02, (0, 1.0, 8.35), c='mustard'); return [b]
def clubhouse():
    # streamlined 1930s pavilion, 22 m wide: curves, portholes, a clock
    b = Part('Body'); b.box((14, 5, 3.4), (0, 0, 1.7), c='cream', bev=.1)
    for s in (-1, 1): b.cyl(2.5, 3.4, (s * 7, 0, 1.7), c='cream', seg=36, bev=.08); b.cyl(2.65, .22, (s * 7, 0, 3.45), c='coral', seg=36, bev=.05); b.torus(2.52, .05, (s * 7, 0, 2.5), c='teal', seg=40); b.torus(2.52, .05, (s * 7, 0, 2.25), c='teal', seg=40)
    b.box((14, 5.3, .22), (0, 0, 3.45), c='coral', bev=.05); b.box((14, .06, .08), (0, -2.52, 2.5), c='teal', bev=.01); b.box((14, .06, .08), (0, -2.52, 2.25), c='teal', bev=.01)
    for i in range(9):
        x = -6.4 + i * 1.6
        if abs(x) < 1.7: continue
        b.cyl(.42, .1, (x, -2.52, 1.45), (90, 0, 0), 'teal', seg=22); b.cyl(.33, .14, (x, -2.52, 1.45), (90, 0, 0), 'lamp', seg=22, e=.75); b.box((.7, .02, .04), (x, -2.6, 1.45), c='teal', bev=0); b.box((.04, .02, .7), (x, -2.6, 1.45), c='teal', bev=0)
    b.box((2.6, .2, 2.5), (0, -2.5, 1.25), c='teal', bev=.05)
    for s in (-1, 1): b.box((1.05, .1, 2.1), (s * .57, -2.6, 1.1), c='lamp', bev=.02, e=.55); b.box((.05, .14, .7), (s * .15, -2.66, 1.1), c='brass', bev=.02)
    b.box((3.4, 2.2, .18), (0, -3.2, 2.75), c='coral', bev=.07); b.box((3.0, 2.4, 3.4), (0, .2, 5.0), c='cream', bev=.1); b.box((3.3, 2.7, .2), (0, .2, 6.75), c='coral', bev=.05); b.lathe([(1.0, 0), (.95, .5), (.6, .95), (0, 1.15)], (0, .2, 6.8), c='teal', seg=24); b.cyl(.04, 1.6, (0, .2, 8.6), c='brass', seg=8)
    b.cyl(.95, .12, (0, -1.02, 5.3), (90, 0, 0), 'brass', seg=32); b.cyl(.85, .16, (0, -1.02, 5.3), (90, 0, 0), 'white', seg=32, e=.45)
    for i in range(12): a = i * math.pi / 6; b.box((.05, .03, .14), (math.sin(a) * .7, -1.11, 5.3 + math.cos(a) * .7), (0, math.degrees(a), 0), 'ink', 0)
    b.box((.06, .03, .5), (-.12, -1.12, 5.5), (0, -30, 0), 'ink', 0); b.box((.05, .03, .66), (.0, -1.12, 5.62), (0, 4, 0), 'coral', 0); return [b]
def railing():
    b = Part('Body')
    for x in (-1, 0, 1): b.cyl(.03, .95, (x, 0, .475), c='white', seg=8); b.ball(.045, (x, 0, .97), c='brass', sub=1)
    for z in (.4, .68, .94): b.tube([(-1, 0, z), (1, 0, z)], .022, 'white', 6)
    return [b]
def lifebuoy():
    b = Part('Body'); b.box((.14, .1, 1.7), (0, 0, .85), c='white', bev=.02); b.box((.8, .08, .8), (0, -.04, 1.35), c='teal', bev=.04)
    for i in range(8): b.torus(.28, .08, (0, -.14, 1.35), (90, i * 45, 0), 'coral' if i % 2 else 'white', 6, 10, arc=45)
    return [b]
def gate():
    # stone arch with double doors; doors swing. 5 m wide
    b = Part('Arch')
    for s in (-1, 1): b.box((1.1, 1.2, 4.2), (s * 2.3, 0, 2.1), c='stone', bev=.1); b.box((1.3, 1.4, .3), (s * 2.3, 0, 4.3), c='stone2', bev=.06); b.lathe([(.05, .75), (.22, .6), (.26, .3), (.16, .0), (0, 0)], (s * 2.3, 0, 4.45), c='lamp', seg=12, e=1); b.cyl(.2, .06, (s * 2.3, 0, 5.2), c='iron', r2=.04, seg=12)
    for i in range(9): a = math.radians(10 + i * 20); b.box((.62, 1.0, .7), (math.cos(a) * 2.05, 0, 3.6 + math.sin(a) * 1.5), (0, 90 - math.degrees(a), 0), 'stone' if i % 2 else 'stone2', .07)
    parts = [b]
    for s, n in ((-1, 'DoorL'), (1, 'DoorR')):
        d = Part(n, (s * 1.75, 0, 0)); d.box((1.72, .14, 3.7), (s * .88, 0, 1.85), c='deep', bev=.03)
        for z in (.5, 1.85, 3.2): d.box((1.6, .2, .16), (s * .9, 0, z), c='brass', bev=.03)
        d.torus(.16, .03, (s * .22, -.13, 1.7), (90, 0, 0), 'brass'); parts.append(d)
    return parts
def ladder():
    b = Part('Body')
    for x in (-.3, .3): b.tube([(x, .5, .0), (x, .5, .8), (x, .2, .95), (x, -.12, .8), (x, -.12, -10)], .035, 'brass', 8)
    for i in range(33): b.box((.6, .1, .05), (0, -.12, .1 - i * .3), c='white', bev=.015)
    return [b]
def bunting():
    b = Part('Body'); f = lambda t: ((t - .5) * 8, 0, -.9 * (1 - (2 * t - 1) ** 2)); b.tube([f(i / 20) for i in range(21)], .012, 'rope', 5); cols = ['coral', 'mustard', 'teal', 'cream', 'pink']
    for i in range(15): x, y, z = f((i + .7) / 15.4); b.prism([(-.17, 0), (.17, 0), (0, -.4)], .012, (x, y, z), c=cols[i % 5])
    return [b]
def bulbs():
    b = Part('Body'); f = lambda t: ((t - .5) * 8, 0, -1.0 * (1 - (2 * t - 1) ** 2)); b.tube([f(i / 20) for i in range(21)], .01, 'ink', 5)
    for i in range(12): x, y, z = f((i + .5) / 12); b.ball(.065, (x, y, z - .09), c=['lamp', 'pink', 'sky'][i % 3], sub=1, e=1)
    return [b]
def updraft():
    b = Part('Body'); b.cyl(.9, .12, (0, 0, .06), c='iron', seg=28, bev=.03); b.torus(.86, .06, (0, 0, .12), c='brass', seg=32)
    for i in range(4): b.torus(.18 + i * .18, .02, (0, 0, .13), c='sky', seg=28, ring=5, e=.9)
    return [b]

# ---------------------------------------------------------------- harbour
def boat(hull='coral', name='x'):
    b = Part('Body'); L = 7.0
    def side(u, v):
        t = u * 2 - 1; w = 1.35 * (1 - abs(t) ** 2.6) ** .7 + .02; z = 1.5 + .5 * abs(t) ** 2; a = v * math.pi; return (-math.cos(a) * w * (.55 + .45 * abs(math.cos(a)) ** .6), t * L / 2, z - math.sin(a) ** .7 * z)
    b.sheet(side, 22, 14, hull, .07); b.tube([side(i / 22, 0) for i in range(23)], .07, 'cream', 6); b.tube([side(i / 22, 1) for i in range(23)], .07, 'cream', 6)
    b.sheet(lambda u, v: ((v * 2 - 1) * (1.28 * (1 - abs(u * 2 - 1) ** 2.6) ** .7), (u * 2 - 1) * L / 2 * .98, 1.15 + .35 * abs(u * 2 - 1) ** 2), 16, 6, 'wood3', .05)
    b.box((1.5, 1.9, 1.5), (0, .8, 1.95), c='cream', bev=.08); b.box((1.8, 2.3, .14), (0, .75, 2.75), c='teal', bev=.05)
    for x in (-.76, .76): b.box((.04, 1.2, .5), (x, .8, 2.25), c='lamp', bev=.01, e=.35)
    b.box((1.0, .04, .5), (0, -.17, 2.25), c='lamp', bev=.01, e=.35); b.cyl(.07, 3.6, (0, -.9, 2.9), c='wood2', seg=8); b.tube([(0, -.9, 4.5), (0, -3.3, 1.9)], .015, 'rope', 4); b.tube([(0, -.9, 4.5), (0, 3.2, 1.9)], .015, 'rope', 4); b.tube([(0, -.9, 2.3), (0, -2.8, 3.0)], .05, 'wood2', 6); b.cyl(.13, .7, (.4, 1.3, 3.1), c='rust', seg=12); return [b]
def boat2(): return boat('teal')
def warehouse():
    b = Part('Body'); random.seed(3); b.box((9, 6, 6.5), (0, 0, 3.25), c='rust', bev=.05)
    for i in range(70): b.box((.5, .05, .18), (random.uniform(-4.2, 4.2), -3.02, random.uniform(.4, 6.2)), c=random.choice(['wood', 'wood2', 'rust']), bev=.01)
    b.prism([(-4.9, 0), (4.9, 0), (4.9, .25), (0, 3.0), (-4.9, .25)], 6.6, (0, 0, 6.5), c='iron', bev=.05)
    for x in (-3, 0, 3):
        for z in (1.5, 4.4):
            if x == 0: continue
            b.box((1.2, .16, 1.5), (x, -3.04, z), c='cream', bev=.03); b.box((1.0, .18, 1.3), (x, -3.06, z), c='lamp' if (x + z) % 2 > .5 else 'navy', bev=.01, e=.6 if (x + z) % 2 > .5 else 0); b.box((.06, .2, 1.3), (x, -3.07, z), c='cream', bev=0); b.box((1.0, .2, .06), (x, -3.07, z), c='cream', bev=0)
    b.box((2.2, .2, 3), (0, -3.05, 1.5), c='deep', bev=.03); b.box((1.6, .2, 1.8), (0, -3.05, 5.0), c='deep', bev=.03); b.tube([(0, -2.8, 8.2), (0, -4.6, 8.2)], .1, 'wood2', 8); b.tube([(0, -4.5, 8.2), (0, -4.5, 4.4)], .02, 'rope', 5); b.box((.8, .8, .7), (0, -4.5, 4.0), (0, 0, 15), 'wood3', .04); return [b]
def crane():
    b = Part('Body')
    for x in (-1.4, 1.4):
        for y in (-1.4, 1.4): b.tube([(x * 1.2, y * 1.2, 0), (x, y, 7)], .16, 'mustard', 8)
    for z in (2, 4.5): b.torus(1.95, .06, (0, 0, z), (0, 0, 45), 'mustard', 4, 6)
    b.box((3.6, 3.6, .4), (0, 0, 7.1), c='iron', bev=.06); b.box((2.2, 2.6, 2.2), (.0, .6, 8.4), c='mustard', bev=.1); b.box((1.6, .1, 1.0), (0, -.72, 8.7), c='lamp', bev=.02, e=.5)
    for x in (-.5, .5): b.tube([(x, -.4, 7.8), (x * .4, -11, 15)], .12, 'mustard', 7); b.tube([(x, 1.6, 9.4), (x, 1.4, 12.5)], .08, 'mustard', 6)
    for i in range(9): t = i / 9; b.tube([(-.5 + .3 * t, -.4 - 10.6 * t, 7.8 + 7.2 * t), (.5 - .32 * t, -.4 - 10.6 * (t + .08), 7.8 + 7.2 * (t + .08))], .05, 'mustard', 5)
    b.tube([(0, 1.4, 12.5), (0, -11, 15)], .04, 'iron', 5); b.tube([(0, -11, 15), (0, -11, 9.5)], .03, 'iron', 5); b.torus(.3, .08, (0, -11, 9.1), (90, 0, 0), 'iron', 14, 6, arc=270); return [b]
def lighthouse():
    b = Part('Body'); b.cyl(4.2, 1.2, (0, 0, .6), c='stone2', seg=28, bev=.1); z = 1.2
    for i in range(6): r = 2.6 - i * .24; b.cyl(r, 2.6, (0, 0, z + 1.3), c='coral' if i % 2 else 'white', r2=r - .24, seg=30); z += 2.6
    b.cyl(1.9, .25, (0, 0, z + .1), c='iron', seg=28, bev=.04); b.torus(1.8, .04, (0, 0, z + 1.1), c='iron', seg=30, ring=6)
    for i in range(14): a = i / 14 * 6.2832; b.cyl(.025, 1.0, (math.cos(a) * 1.8, math.sin(a) * 1.8, z + .6), c='iron', seg=5)
    b.cyl(1.0, 1.9, (0, 0, z + 1.1), c='sky', seg=16, e=.25); b.cyl(1.25, .15, (0, 0, z + 2.1), c='iron', seg=20); b.lathe([(1.35, 0), (1.0, .7), (.3, 1.25), (0, 1.35)], (0, 0, z + 2.15), c='coral', seg=22); b.ball(.18, (0, 0, z + 3.6), c='brass')
    for q in (3, 7.5, 12): b.box((.5, .3, .9), (0, -2.55 + q * .09, q), c='navy', bev=.05)
    b.box((1.2, .4, 2.2), (0, -2.5, 2.3), c='deep', bev=.06); l = Part('Lamp', (0, 0, z + 1.1)); l.ball(.55, (0, 0, z + 1.1), c='glow', e=1); return [b, l]
def bollard(): b = Part('Body'); b.lathe([(0, 0), (.3, 0), (.28, .08), (.17, .15), (.16, .5), (.27, .58), (.27, .68), (.15, .76), (0, .78)], c='iron', seg=16); b.torus(.2, .05, (0, 0, .3), (8, 5, 0), 'rope'); b.torus(.2, .05, (0, 0, .4), (-6, 4, 0), 'rope'); return [b]
def crates():
    b = Part('Body')
    for x, y, z, s, r in ((-.5, 0, 0, .95, 8), (.6, .1, 0, .85, -12), (0, .05, .95, .8, 24)):
        b.box((s, s, s), (x, y, z + s / 2), (0, 0, r), 'wood3', .03)
        for q in (-1, 1): b.box((s * 1.03, s * 1.03, s * .13), (x, y, z + s / 2 + q * s * .42), (0, 0, r), 'wood2', .02)
    b.lathe([(0, 0), (.3, 0), (.38, .4), (.36, .75), (.29, .95), (0, .95)], (1.45, -.2, 0), c='wood', seg=16); b.torus(.375, .025, (1.45, -.2, .3), c='iron'); b.torus(.365, .025, (1.45, -.2, .68), c='iron'); return [b]
def buoy(): b = Part('Body'); b.lathe([(0, 0), (.5, .1), (.85, .5), (.8, .9), (.4, 1.15), (.2, 1.2), (.12, 2.4), (0, 2.4)], c='coral', seg=20); b.torus(.86, .08, (0, 0, .6), c='white', seg=26); b.ball(.2, (0, 0, 2.55), c='lamp', e=1); b.torus(.24, .03, (0, 0, 2.55), c='iron'); return [b]
def pierlamp():
    # Wick's lamp: green iron, leaning a little. Glow is a separate part so it can stay dark until the end.
    b = Part('Body'); r = T(rot=(0, 5, 0)); f = lambda x, y, z: tuple(r @ Vector((x, y, z)))
    b.lathe([(0, 0), (.24, 0), (.24, .1), (.15, .18), (.12, .5), (.06, .62), (.055, 2.5), (.11, 2.56), (0, 2.6)], rot=(0, 5, 0), c='green', seg=12)
    for i in range(4): a = math.radians(45 + 90 * i); b.tube([f(math.cos(a) * .12, math.sin(a) * .12, 2.55), f(math.cos(a) * .2, math.sin(a) * .2, 3.1)], .018, 'green', 6)
    b.lathe([(.27, 0), (.24, .06), (.08, .25), (.05, .34), (0, .36)], f(0, 0, 3.08), (0, 5, 0), 'green', 12); b.tube([f(-.35, 0, 2.3), f(.35, 0, 2.3)], .02, 'green', 6)
    g = Part('Glow', f(0, 0, 2.82)); g.ball(.13, f(0, 0, 2.82), (1, 1, 1.4), c='glow', e=1); return [b, g]
def pier():
    b = Part('Body')
    for i in range(20): b.box((3.0, .44, .1), (0, -4.75 + i * .5, 0), (0, 0, random.uniform(-1, 1)), 'wood3' if i % 3 else 'wood', .02)
    for y in (-4, 0, 4):
        for x in (-1.35, 1.35): b.cyl(.14, 16, (x, y, -7.4), c='wood2', seg=9); b.ball(.15, (x, y, .62), (1, 1, .5), c='cream', sub=1)
        b.box((3.2, .2, .25), (0, y, -.2), c='wood2', bev=.03)
    return [b]
def skymast():
    # the Long Straw drinks through these
    b = Part('Body'); b.cyl(.7, .3, (0, 0, .15), c='stone', seg=20, bev=.05); b.tube([(0, 0, 0), (0, 0, 9)], lambda t: .16 - .06 * t, 'white', 12)
    for i in range(12): b.torus(.165 - .05 * i / 12, .03, (0, 0, .6 + i * .7), (14, 0, 0), 'coral', 14, 6)
    b.lathe([(.08, 0), (.14, .2), (.42, .6), (.48, .62), (.4, .56), (.1, .2)], (0, 0, 8.9), c='brass', seg=20); b.ball(.16, (0, 0, 9.5), c='sky', e=1); return [b]
def bigrock(seed=1, c='stone2'):
    b = Part('Body'); random.seed(seed)
    for i in range(5): r = random.uniform(.9, 1.9); b.ball(r, (random.uniform(-1.5, 1.5), random.uniform(-1.5, 1.5), r * .35), (1.1, 1, random.uniform(.6, 1.1)), (0, 0, random.uniform(0, 90)), c if i % 2 else 'stone', 3, rough=.35)
    return [b]

# ---------------------------------------------------------------- quiet sea
def whale():
    b = Part('Body'); n = 26; sp = [(0, -13 + i * 1.0, 2.6 + 1.3 * math.sin(i / n * math.pi) - (max(0, i - 18) * .12)) for i in range(n)]
    b.tube(sp, lambda t: .3 * (1 - .7 * t), 'bone', 9)
    for i, (x, y, z) in enumerate(sp): b.box((.9 - .02 * i, .32, .4 - .008 * i), (x, y, z + .22), c='bone', bev=.1); b.box((.16, .2, .9 - .025 * i), (x, y, z + .55), (18, 0, 0), 'bone', .06)
    for i in range(5, 17):
        x, y, z = sp[i]; k = math.sin((i - 3) / 15 * math.pi); R = 1.2 + 2.0 * k
        for s in (-1, 1): b.tube([(s * .2, y, z), (s * R * .75, y + .1, z + .15), (s * R, y + .35, z - R * .55), (s * R * .85, y + .6, z - R * 1.05), (s * R * .45, y + .75, max(.05, z - R * 1.3))], lambda t: .17 * (1 - .55 * t), 'bone', 7)
    b.ball(1.6, (0, -15, 2.2), (.9, 1.5, .7), c='bone', sub=3, rough=.12)
    for s in (-1, 1): b.tube([(s * 1.1, -14.5, 1.4), (s * 1.5, -17.5, .8), (s * .7, -20.2, .6), (0, -20.8, .6)], lambda t: .32 * (1 - .4 * t), 'bone', 9); b.ball(.42, (s * 1.25, -14.6, 2.4), (.5, 1, 1), c='ink', sub=2); b.tube([(s * .4, -16, 2.9), (s * .35, -19, 2.2), (0, -21, 1.2)], lambda t: .3 * (1 - .5 * t), 'bone', 8)
    for s in (-1, 1): b.prism([(0, 0), (s * 2.6, 1.0), (s * 2.9, .5), (s * 1.2, -.5)], .2, (0, 13.3, 1.7), (80, 0, 0), 'bone', .06)
    return [b]
def wreck():
    b = Part('Body'); L = 22
    def side(u, v): t = u * 2 - 1; w = 3.4 * (1 - abs(t) ** 3) ** .7 + .05; z = 5.0 + 1.6 * abs(t) ** 2; a = v * math.pi; return (-math.cos(a) * w * (.5 + .5 * abs(math.cos(a)) ** .5), t * L / 2, z - math.sin(a) ** .6 * z)
    b.sheet(side, 34, 16, 'wood', .14, stripe=('wood2', 1, 'v'), rot=(0, 16, 0))
    for i in range(1, 16): b.tube([side(i / 16, v / 10) for v in range(11)], .13, 'wood2', 5, rot=(0, 16, 0), sc=(.97, 1, .98))
    b.box((5.2, 6, .2), (.8, 7, 5.2), (0, 16, 0), 'wood3', .05); b.box((4.6, 3.6, 2.4), (1.2, 8, 6.4), (0, 16, 0), 'wood', .08)
    for x in (-.9, .4, 1.7): b.box((.8, .1, .9), (x + .8, 6.18, 6.7 - x * .28), (0, 16, 0), 'lamp', .03, e=.5)
    for y, h in ((-5, 11), (2, 13)): b.tube([(.5, y, 2), (.5 + h * .27, y, h)], .24, 'wood2', 9); b.tube([(.5 + h * .2 - 2.6, y, h * .78 + .6), (.5 + h * .2 + 2.6, y, h * .78 - .8)], .13, 'wood2', 7)
    b.sheet(lambda u, v: (3.0 + (u - .5) * 4.6 - v * .9, 2 - .7 * math.sin(v * 3) - .15 * math.sin(u * 9), 10.1 - u * 1.3 - v * 3.6 + .3 * math.sin(u * 8) * v), 14, 10, 'cream', .04); b.tube([(0, -10.6, 6), (.4, -15, 7.6)], .16, 'wood2', 8); return [b]
def anchor(): b = Part('Body'); b.tube([(0, 0, .4), (0, 0, 5.4)], .24, 'iron', 10); b.torus(.5, .12, (0, 0, 5.9), (90, 0, 0), 'iron'); b.tube([(-1.3, 0, 4.7), (1.3, 0, 4.7)], .16, 'iron', 8); b.tube([(-2.0, 0, 1.9), (-1.6, 0, .7), (0, 0, .1), (1.6, 0, .7), (2.0, 0, 1.9)], .24, 'iron', 9); [b.prism([(-.5, 0), (.5, 0), (0, .9)], .3, (s * 2.05, 0, 1.7), (0, s * 20, 0), 'iron', .05) for s in (-1, 1)]; return [b]
def coral():
    b = Part('Body'); random.seed(11)
    def grow(p, d, l, r, n):
        q = p + d * l; b.tube([tuple(p), tuple(p.lerp(q, .5) + Vector((random.uniform(-.05, .05), random.uniform(-.05, .05), 0))), tuple(q)], lambda t: r * (1 - .25 * t), 'coral', 7)
        if n == 0: b.ball(r * 1.0, tuple(q), c='pink', sub=1); return
        for i in range(random.choice((2, 3))): e = (d + Vector((random.uniform(-.8, .8), random.uniform(-.8, .8), random.uniform(.0, .3)))).normalized(); grow(q, e, l * .74, r * .74, n - 1)
    grow(Vector((0, 0, 0)), Vector((0, 0, 1)), .9, .2, 3); return [b]
def fancoral(): b = Part('Body'); [b.tube([(0, 0, 0), (math.sin(a) * .8, .05, math.cos(a) * .9), (math.sin(a * 1.25) * 1.7, .1 * math.sin(a * 5), math.cos(a * 1.1) * 1.9)], lambda t: .1 * (1 - .6 * t), 'lilac', 6) for a in [(-1 + i / 5) for i in range(11)]]; [b.torus(r, .035, (0, .04, .1), (90, 0, 0), 'lilac', 20, 5, arc=180) for r in (.7, 1.1, 1.5)]; return [b]
def belltower():
    # the drowned church everyone said you could hear
    b = Part('Body'); b.box((4.4, 4.4, 9), (0, 0, 4.5), c='stone2', bev=.1)
    for z in (.4, 4, 8.9): b.box((4.8, 4.8, .4), (0, 0, z), c='stone', bev=.08)
    for x in (-1.9, 1.9):
        for y in (-1.9, 1.9): b.box((.7, .7, 3.2), (x, y, 10.6), c='stone2', bev=.06)
    b.box((4.7, 4.7, .4), (0, 0, 12.3), c='stone', bev=.08); b.cyl(3.2, 5.0, (0, 0, 15), (0, 0, 45), 'deep', r2=.05, seg=4); b.ball(.25, (0, 0, 17.6), c='brass')
    b.lathe([(0, 1.3), (.35, 1.25), (.5, .8), (.6, .35), (.85, .05), (.8, 0), (.5, .3)], (0, 0, 10.0), c='brass', seg=22)
    for s, y in ((0, -2.22), (180, 2.22)): b.cyl(1.0, .1, (0, y, 6.4), (90, 0, 0), 'brass', seg=28); b.cyl(.85, .16, (0, y, 6.4), (90, 0, 0), 'lamp', seg=28, e=.5)
    b.box((1.5, .3, 2.6), (0, -2.2, 1.3), c='deep', bev=.08); return [b]
def arch():
    b = Part('Body'); pts = [(-5, 0, -1), (-4.8, .2, 3), (-3.2, .1, 6.2), (0, 0, 7.6), (3.4, -.1, 6.0), (4.8, .1, 2.6), (5.2, 0, -1)]; fine = []
    for i in range(len(pts) - 1): fine += [Vector(pts[i]).lerp(Vector(pts[i + 1]), t / 4) for t in range(4)]
    b.tube(fine + [Vector(pts[-1])], lambda t: 1.5 + .5 * math.cos(t * 6.28) + .2 * math.sin(t * 40), 'stone2', 12)
    for i in range(9): p = fine[(i * 3) % len(fine)]; b.ball(.9, tuple(p + Vector((0, random.uniform(-.7, .7), .5))), (1, 1, .8), c='stone', sub=2, rough=.4)
    return [b]
def shell():
    # a scallop, half buried
    b = Part('Body')
    def f(u, v): a = (u - .5) * 2.7; r = 1.7 * v * (1 + .035 * abs(math.sin(u * math.pi * 9))); return (math.sin(a) * r, -.55 * math.sin(v * 2.2) - .07 * abs(math.sin(u * math.pi * 9)) * v, math.cos(a) * r + .1)
    b.sheet(f, 36, 8, 'pink', .06, stripe=('cream', 2, 'u')); b.box((.7, .16, .3), (0, 0, .1), c='pink', bev=.05); return [b]

ALL = dict(lamppost=lamppost, deckchair=deckchair, deckchair2=deckchair2, parasol=parasol, cabins=cabins, divingtower=divingtower, clubhouse=clubhouse, railing=railing, lifebuoy=lifebuoy, gate=gate, ladder=ladder, bunting=bunting, bulbs=bulbs, updraft=updraft,
           boat=boat, boat2=boat2, warehouse=warehouse, crane=crane, lighthouse=lighthouse, bollard=bollard, crates=crates, buoy=buoy, pierlamp=pierlamp, pier=pier, skymast=skymast, bigrock=bigrock, bigrock2=lambda: bigrock(7, 'moss'),
           whale=whale, wreck=wreck, anchor=anchor, coral=coral, fancoral=fancoral, belltower=belltower, arch=arch, shell=shell)
