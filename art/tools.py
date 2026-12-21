"""First-person tools. Origin is where the right hand holds them, business end towards +Y (Unity: away from the player)."""
import math
from kit import *

def finger(p, a, b, c, r=.021, col='fur'):
    p.tube([a, b, c], lambda t: r * (1 - .18 * t), col, 8); p.ball(r * .84, c, c=col, sub=2)

def hands():
    # an open mitten-gloved hand, palm up, reaching away from the player
    h = Part('Hand')
    h.box((.115, .13, .045), (0, .06, 0), c='fur', bev=.02)
    for i, (x, l) in enumerate([(-.043, .085), (-.015, .1), (.014, .095), (.042, .075)]): finger(h, (x, .115, .0), (x * 1.08, .115 + l * .55, .018), (x * 1.1, .115 + l, .05))
    finger(h, (.055, .03, .0), (.1, .07, .015), (.105, .115, .04), .023)
    h.lathe([(.05, 0), (.062, .02), (.06, .05), (.075, .06), (.085, .3), (.0, .3)], (0, -.0, 0), (90, 0, 0), 'navy', 14, sc=(1, .8, 1))
    h.torus(.066, .012, (0, -.055, 0), (90, 0, 0), 'mustard', 16, 6, sc=(1, .8, 1)); h.ball(.011, (0, -.1, .064), c='brass', sub=1)
    return [h]

def scoop():
    s = Part('Scoop')
    s.tube([(0, -.16, -.02), (0, -.02, 0), (0, .12, .02)], .022, 'wood3', 10); s.ball(.03, (0, -.17, -.02), c='wood2'); s.cyl(.026, .03, (0, .1, .018), (98, 0, 0), 'brass', seg=12)
    def bowl(u, v):
        a = math.pi * (u - .5) * 1.08; y = .12 + .26 * v; w = .105 * (.62 + .38 * math.sin(min(1, v * 1.4) * math.pi / 2)); d = .085 * (1 - .15 * v)
        return (math.sin(a) * w, y, .035 - math.cos(a) * d + .02)
    s.sheet(bowl, 14, 8, 'coral', .009); s.lathe([(0, 0), (.07, .004), (.075, .012)], (0, .118, .0), (90, 0, 0), 'coral', 14, sc=(1, .72, 1))
    s.tube([bowl(i / 14, 1) for i in range(15)], .009, 'cream', 6)
    return [s]

def pillowcase():
    c = Part('Case')
    def bag(u, v):
        a = u * 2 * math.pi; w = .16 + .05 * math.sin(v * math.pi) + .012 * math.sin(a * 5 + v * 4); y = .34 - .5 * v
        k = math.sqrt(max(0, 1 - max(0, (v - .72) / .28) ** 2)); return (math.cos(a) * w * k, y, math.sin(a) * w * .8 * k - .05 * v)
    c.sheet(bag, 26, 14, 'cream', .008, stripe=('sky', 2, 'u'))
    c.tube([bag(i / 26, 0) for i in range(26)], .013, 'white', 6, closed=True); c.tube([bag(i / 26, .1) for i in range(26)], .006, 'coral', 6, closed=True)
    return [c]

def whirligig():
    b = Part('Body')
    b.cyl(.03, .16, (0, -.05, -.07), (12, 0, 0), 'wood2', seg=10, bev=.006); b.box((.02, .05, .03), (0, .02, -.03), c='brass', bev=.005)
    b.lathe([(0, -.14), (.055, -.13), (.085, -.06), (.09, .03), (.07, .1), (.05, .14)], (0, 0, .045), (-90, 0, 0), 'teal', 18)
    for y in (-.05, .04): b.torus(.09, .007, (0, y, .045), (90, 0, 0), 'brass')
    b.lathe([(.05, .13), (.055, .2), (.085, .3), (.14, .38), (.15, .385), (.13, .37), (.07, .29), (.04, .2)], (0, 0, .045), (-90, 0, 0), 'mustard', 20)
    b.tube([(.0, -.1, .13), (.05, -.05, .17), (.03, .06, .15)], .008, 'brass'); b.ball(.022, (.0, -.1, .13), c='coral')
    f = Part('Fan', (0, .27, .045))
    for i in range(5):
        a = i * 72; f.box((.018, .008, .07), (math.sin(math.radians(a)) * .042, .27, .045 + math.cos(math.radians(a)) * .042), (0, a, 28), 'cream', .003)
    f.ball(.018, (0, .27, .045), c='coral')
    return [b, f]

def thunderbox():
    b = Part('Body')
    b.tube([(0, -.24, -.1), (0, -.1, -.02), (0, .2, .02), (0, .42, .02)], .026, 'iron', 10)
    b.box((.17, .2, .13), (0, .02, -.0), c='plum', bev=.03); b.box((.1, .012, .07), (0, -.085, .01), c='ink', bev=.004); b.ball(.03, (0, -.09, .012), (1, .4, 1), c='lamp', e=1)
    b.cyl(.018, .2, (0, -.08, -.11), (14, 0, 0), 'wood2', seg=10); b.torus(.055, .012, (.095, .02, 0), (0, 90, 0), 'brass'); b.torus(.055, .012, (-.095, .02, 0), (0, 90, 0), 'brass')
    b.lathe([(.03, .1), (.04, .2), (.06, .3), (.13, .4), (.21, .45), (.22, .455), (.2, .44), (.11, .385), (.045, .3)], (0, 0, .02), (-90, 0, 0), 'coral', 24)
    b.torus(.213, .012, (0, .452, .02), (90, 0, 0), 'brass', 28); b.tube([(.05, -.1, .03), (.12, -.2, .0), (.16, -.34, -.12)], .02, 'ink', 8)
    s = Part('Spark', (0, .33, .02)); s.prism([(-.012, .05), (.02, .05), (.004, .01), (.022, .01), (-.016, -.055), (-.002, -.008), (-.02, -.008)], .012, (0, .33, .02), c='glow', e=1)
    return [b, s]

def castnet():
    n = Part('Net')
    def fold(u, v):
        a = u * 2 * math.pi; r = .05 + .1 * v + .02 * math.sin(a * 4) * v; return (math.cos(a) * r, .12 + .1 * math.sin(v * 3) * .3, .1 - .34 * v + .012 * math.sin(a * 3))
    for i in range(12): n.tube([fold(i / 12, v / 6) for v in range(7)], .0055, 'rope', 5)
    for v in (.25, .45, .65, .85): n.tube([fold(i / 24, v) for i in range(24)], .005, 'rope', 5, closed=True)
    n.tube([fold(i / 24, 1) for i in range(24)], .008, 'wood2', 5, closed=True)
    for i in range(8): n.ball(.019, fold(i / 8, 1), c='coral' if i % 2 else 'cream', sub=1)
    n.torus(.05, .012, (0, .12, .1), c='rope'); n.tube([(0, .12, .1), (.03, .02, .12), (0, -.12, .03), (-.02, -.2, -.1)], .01, 'rope', 7)
    return [n]

def netfly():
    # the net opened out in flight and on the pile: 1 m radius, scaled in game
    n = Part('Net')
    f = lambda r, a: (math.cos(a) * r, math.sin(a) * r, .34 * (1 - r * r))
    for i in range(16): n.tube([f(r / 6, i * math.pi / 8) for r in range(7)], .012, 'rope', 4)
    for r in (.25, .45, .65, .84): n.tube([f(r, i * math.pi / 14) for i in range(28)], .011, 'rope', 4, closed=True)
    n.tube([f(1, i * math.pi / 16) for i in range(32)], .02, 'wood2', 5, closed=True)
    for i in range(16): n.ball(.05, f(1, i * math.pi / 8), c='coral' if i % 2 else 'cream', sub=1)
    return [n]

def cannon():
    b = Part('Body')
    b.lathe([(0, -.2), (.07, -.19), (.1, -.12), (.1, .05), (.08, .1), (.08, .36), (.1, .4), (.1, .44), (.08, .44), (.065, .3)], (0, 0, .03), (-90, 0, 0), 'deep', 20)
    for y in (-.1, .06, .42): b.torus(.1, .012, (0, y, .03), (90, 0, 0), 'brass', 22)
    b.ball(.035, (0, -.22, .03), c='brass'); b.cyl(.026, .15, (0, -.08, -.11), (14, 0, 0), 'wood2', seg=10); b.cyl(.026, .13, (0, .24, -.09), (0, 0, 0), 'wood2', seg=10)
    b.cyl(.06, .1, (.12, .0, .04), (0, 90, 0), 'mustard', seg=16, bev=.01); b.torus(.035, .008, (.175, 0, .04), (0, 90, 0), 'brass')
    for i in range(6): b.ball(.02, (math.cos(i) * .045, .43, .03 + math.sin(i) * .045), c='rope', sub=1)
    b.prism([(-.02, 0), (.02, 0), (0, .035)], .02, (0, .38, .125), c='coral')
    return [b]

def straw():
    b = Part('Body')
    b.tube([(0, -.3, -.14), (0, -.1, -.03), (0, .2, .03), (0, .62, .06)], .034, 'white', 14)
    for i in range(9):
        t = i / 9; y = -.2 + t * .8; z = -.08 + .14 * min(1, t * 1.7) + (.03 * (t - .5) if t > .5 else 0); b.torus(.0345, .0085, (0, y, z), (78, 14, 0), 'coral', 14, 6)
    b.lathe([(.034, .56), (.05, .62), (.085, .68), (.09, .69), (.07, .67), (.03, .6)], (0, 0, .06), (-90, 0, 0), 'brass', 20)
    b.torus(.05, .012, (0, -.05, -.01), (75, 0, 0), 'brass'); b.cyl(.02, .12, (0, -.06, -.09), (10, 0, 0), 'wood2', seg=10)
    return [b]

def lantern():
    b = Part('Body')
    b.torus(.07, .008, (0, .1, .2), (90, 0, 0), 'brass', 18, 6, arc=180); b.lathe([(0, .2), (.03, .195), (.04, .17), (.085, .14), (.09, .125), (.06, .125)], (0, .1, 0), c='green', seg=8)
    for i in range(4):
        a = math.radians(45 + i * 90); b.cyl(.006, .19, (math.cos(a) * .07, .1 + math.sin(a) * .07, .03), c='green', seg=6)
    b.lathe([(0, -.1), (.085, -.1), (.09, -.085), (.08, -.06), (0, -.06)], (0, .1, 0), c='green', seg=8); b.torus(.074, .005, (0, .1, .03), c='brass', seg=8)
    b.tube([(0, -.12, .18), (0, 0, .25), (0, .1, .27)], .012, 'wood2', 8)
    g = Part('Glow', (0, .1, .02)); g.ball(.04, (0, .1, .02), (1, 1, 1.35), c='glow', e=1); g.ball(.055, (0, .1, .0), (1, 1, .3), c='lamp', e=.8)
    return [b, g]

ALL = dict(tool_hands=hands, tool_scoop=scoop, tool_case=pillowcase, tool_vac=whirligig, tool_cyc=thunderbox, tool_net=castnet, net_open=netfly, tool_cannon=cannon, tool_straw=straw, tool_lantern=lantern)
