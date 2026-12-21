"""The nine things you can dig with. Authored pointing along +Y, away from the player."""
from kit import *
def finger(h, a, b, d, r=.017, c='grey'): h.tube([a, b, d], lambda t: r * (1 - .25 * t), c, 6)
def stitches(p, pts, c='ink', w=.013, r=.0028):
    for i in range(len(pts)):
        x, y, z = pts[i]; p.tube([(x - w, y - .004, z), (x + w, y + .004, z)], r, c, 4)
def splash(p, spots, c='blood'):
    for x, y, z, r in spots: p.ball(r, (x, y, z), (1, 1, .35), c=c, sub=1)

def hands():
    # two different men's hands would be too much modelling; one hand off a man and a half will do
    h = Part('Hand'); h.box((.115, .13, .045), (0, .06, 0), c='grey', bev=.014)
    for i, (x, l) in enumerate([(-.043, .085), (-.015, .1), (.014, .095), (.042, .05)]):
        c = ('grey', 'skin2', 'grey', 'grey2')[i]; finger(h, (x, .115, .0), (x * 1.08, .115 + l * .55, .018), (x * 1.1, .115 + l, .05), c=c)
    h.ball(.014, (.045, .172, .042), c='gore', sub=1); h.cyl(.005, .02, (.046, .182, .05), (-60, 0, 0), 'bone', seg=6)
    finger(h, (.055, .03, .0), (.1, .07, .015), (.105, .115, .04), .021, 'skin2'); h.cyl(.047, .16, (0, -.07, 0), (90, 0, 0), 'skin2', .055, 10)
    h.torus(.049, .006, (0, .0, 0), (90, 0, 0), 'gore', 12, 5); stitches(h, [(math.cos(a) * .05, .0, math.sin(a) * .05 * .9) for a in (.6, 1.2, 1.8, 2.5)]); stitches(h, [(-.015, .108, .024), (-.03, .1, .024), (.0, .113, .022)], r=.0022)
    h.lathe([(.062, .1), (.075, .13), (.085, .36), (0, .36)], (0, 0, 0), (90, 0, 0), 'green', 14); h.lathe([(.064, .095), (.08, .1), (.08, .14), (.066, .14)], (0, 0, 0), (90, 0, 0), 'moss', 14); h.ball(.01, (.0, -.12, .08), c='brass', sub=1)
    splash(h, [(.03, .07, .024, .018), (-.02, .03, .024, .013), (.03, -.2, .078, .022)]); return [h]

def helmet():
    h = Part('Helmet'); h.tube([(0, -.2, -.05), (0, -.08, -.02), (0, .03, .0)], .028, 'skin2', 8); h.torus(.031, .007, (0, -.03, -.005), (80, 0, 0), 'gore', 10, 5); h.lathe([(.034, 0), (.055, .02), (.06, .25), (0, .25)], (0, -.12, -.03), (82, 0, 0), 'green', 12)
    bowl = [(0, -.10), (.075, -.09), (.125, -.05), (.142, .0), (.175, .012), (.178, .02), (.14, .018), (.12, -.04), (.07, -.075), (0, -.085)]
    h.lathe(bowl, (0, .2, .02), (14, 0, 0), 'moss', 18, sc=(1, 1.12, 1)); h.tube([(-.13, .2, .03), (-.10, .16, -.07), (.0, .14, -.12), (.10, .16, -.07), (.13, .2, .03)], .006, 'leather', 5)
    h.ball(.02, (.07, .25, -.05), c='ink', sub=1); h.ball(.03, (-.04, .2, -.045), (1.4, 1.2, .3), c='blood', sub=1); h.ball(.018, (.03, .17, -.05), (1, 1.4, .3), c='gore', sub=1); return [h]

def sack():
    b = Part('Bag')
    def f(u, v):
        a = u * 2 * math.pi; w = .15 + .045 * math.sin(v * math.pi) + .012 * math.sin(a * 5 + v * 4); y = .34 - .52 * v; k = math.sqrt(max(0, 1 - max(0, (v - .72) / .28) ** 2)); return (math.cos(a) * w * k, y, math.sin(a) * w * .8 * k - .05 * v)
    b.sheet(f, 14, 7, 'iron2', .008); b.tube([f(i / 14, 0) for i in range(14)], .012, 'ink', 6, closed=True)
    b.tube([Vector(f(.25, v / 10)) + Vector((0, 0, .008)) for v in range(0, 9)], .009, 'steel', 5); b.box((.02, .035, .012), (0, .2, .152), c='brass', bev=.003); b.box((.09, .06, .004), (.085, .05, .158), (0, 32, 0), 'cream', .002); b.box((.07, .008, .005), (.087, .06, .16), (0, 32, 0), 'ink', 0); b.box((.05, .008, .005), (.087, .04, .16), (0, 32, 0), 'ink', 0)
    for s in (-1, 1): b.tube([(s * .15, .22, -.02), (s * .21, .14, -.02), (s * .17, .04, -.03)], .011, 'leather', 5)
    b.ball(.04, (-.08, .16, .125), (1.3, 1, .25), (0, -25, 0), 'blood', 1); return [b]

def vent():
    b = Part('Body'); b.cyl(.026, .17, (0, -.05, -.08), (12, 0, 0), 'wood2', seg=10); b.box((.02, .05, .03), (0, .02, -.035), c='iron', bev=.004)
    b.cyl(.088, .24, (0, -.02, .045), (90, 0, 0), 'moss', seg=16); b.cyl(.094, .03, (0, -.13, .045), (90, 0, 0), 'iron2', seg=16); b.cyl(.094, .03, (0, .08, .045), (90, 0, 0), 'iron2', seg=16)
    b.lathe([(.05, .1), (.06, .2), (.10, .29), (.155, .36), (.165, .365), (.145, .35), (.08, .27), (.04, .2)], (0, 0, .045), (-90, 0, 0), 'steel', 18); b.torus(.16, .009, (0, .365, .045), (90, 0, 0), 'rust', 18, 5)
    b.box((.09, .1, .05), (0, -.03, .15), c='iron', bev=.008); b.box((.03, .04, .03), (0, -.03, .185), c='coral', bev=.005); b.tube([(.07, -.1, .1), (.13, -.16, .06), (.12, -.3, -.05)], .015, 'ink', 6)
    for a in range(0, 360, 60): b.ball(.009, (math.cos(math.radians(a)) * .09, .096, .045 + math.sin(math.radians(a)) * .09), c='brass', sub=1)
    b.ball(.035, (.09, .31, .11), (.5, 1, 1), c='blood', sub=1); b.ball(.02, (-.08, .33, .0), (1, .5, 1), c='gore', sub=1)
    f = Part('Fan', (0, .25, .045))
    for i in range(6): a = i * 60; f.box((.02, .006, .075), (math.sin(math.radians(a)) * .042, .25, .045 + math.cos(math.radians(a)) * .042), (0, a, 28), 'iron', 0)
    f.ball(.018, (0, .25, .045), c='brass', sub=1); return [b, f]

def turbine():
    b = Part('Body')
    b.tube([(0, -.24, -.1), (0, -.1, -.02), (0, .15, .02)], .026, 'iron2', 8); b.box((.24, .1, .1), (0, -.02, -.01), c='iron2', bev=.02)
    for s in (-1, 1):
        x = s * .085; b.cyl(.075, .28, (x, .12, .03), (90, 0, 0), 'steel', seg=16); b.lathe([(.075, .26), (.085, .28), (.085, .33), (.07, .34), (.06, .3)], (x, 0, .03), (-90, 0, 0), 'coral', 16); b.torus(.077, .006, (x, .02, .03), (90, 0, 0), 'brass', 14, 5); b.torus(.077, .006, (x, .2, .03), (90, 0, 0), 'brass', 14, 5)
        b.lathe([(.045, 0), (.06, -.05), (.05, -.08), (.03, -.05)], (x, -.02, .03), (-90, 0, 0), 'rust', 12)
    b.cyl(.02, .18, (0, -.09, -.11), (14, 0, 0), 'leather', seg=10); b.box((.07, .05, .05), (0, .06, .12), c='iron', bev=.008); b.ball(.016, (0, .035, .13), c='lamp', sub=1, e=1); b.ball(.03, (.12, .31, .09), (1, .6, .8), c='blood', sub=1)
    f = Part('Fan', (0, .3, .03))
    for s in (-1, 1):
        for i in range(6): a = i * 60; f.box((.02, .005, .06), (s * .085 + math.sin(math.radians(a)) * .035, .3, .03 + math.cos(math.radians(a)) * .035), (0, a, 25), 'iron2', 0)
        f.lathe([(.02, 0), (.0, .035)], (s * .085, .3, .03), (-90, 0, 0), 'cream', 8)
    return [b, f]

def net():
    b = Part('Body'); random.seed(4); b.tube([(0, -.24, -.07), (0, -.05, -.02), (0, .1, .02)], .025, 'skin2', 8); b.lathe([(.03, 0), (.05, .02), (.056, .25), (0, .25)], (0, -.14, -.05), (76, 0, 0), 'green', 12)
    for i in range(16): a = i * 2.4; r = .04 + .08 * random.random(); b.tube([(math.cos(a) * r * .4, .08, math.sin(a) * r * .3), (math.cos(a) * r, .16, math.sin(a) * r * .8 - .01), (math.cos(a + .5) * r * .9, .27, math.sin(a + .5) * r * .7 - .04)], .007, 'rope', 4)
    for i in range(16): a = i * 2.4; r = .03 + .09 * random.random(); b.box((.05, .05, .006), (math.cos(a) * r, .1 + .17 * random.random(), math.sin(a) * r * .8), (random.random() * 90, random.random() * 90, random.random() * 90), random.choice(['green', 'moss', 'canvas']), 0)
    for i in range(5): a = i * 1.25; b.cyl(.016, .035, (math.cos(a) * .10, .29, math.sin(a) * .07 - .05), (70, 0, a * 57), 'iron2', seg=6)
    return [b]

def mortar():
    b = Part('Body'); b.cyl(.068, .52, (0, .1, .03), (90, 0, 0), 'moss', .078, 16); b.lathe([(.078, .34), (.10, .36), (.10, .40), (.076, .40), (.07, .3)], (0, 0, .03), (-90, 0, 0), 'iron2', 16); b.cyl(.075, .06, (0, -.17, .03), (90, 0, 0), 'iron2', seg=16)
    for y in (-.05, .12, .25): b.torus(.077, .008, (0, y, .03), (90, 0, 0), 'brass', 14, 5)
    b.cyl(.024, .16, (0, -.08, -.1), (15, 0, 0), 'wood2', seg=10); b.cyl(.02, .13, (0, .13, -.09), (0, 0, 0), 'wood2', seg=10); b.torus(.03, .006, (0, -.03, -.05), (0, 90, 0), 'iron', 10, 5); b.box((.02, .05, .07), (0, .3, .13), c='iron', bev=.004); b.box((.07, .09, .06), (.09, -.02, .06), c='wood3', bev=.01)
    for x in (.075, .1): b.cyl(.012, .05, (x, .0, .105), c='brass', seg=8)
    b.box((.1, .005, .035), (-.079, .05, .05), (0, 0, 90), 'cream', 0); return [b]

def pipe():
    b = Part('Body'); b.lathe([(.05, .0), (.05, .3), (.08, .34), (.08, .37), (.055, .37), (.055, .42), (.085, .52), (.075, .53), (.045, .43)], (0, 0, .02), (-90, 0, 0), 'steel', 16); b.cyl(.058, .16, (0, .08, .02), (90, 0, 0), 'coral', seg=14); b.torus(.058, .008, (0, .0, .02), (90, 0, 0), 'brass', 14, 5); b.torus(.058, .008, (0, .16, .02), (90, 0, 0), 'brass', 14, 5)
    b.tube([(0, .0, .02), (0, -.12, .0), (.04, -.26, -.08), (.12, -.42, -.24)], .046, 'iron2', 8)
    for i in range(6): t = i / 6; b.torus(.048, .008, (.02 * t * 2, -.04 - .2 * t, .01 - .06 * t), (90 - 20 * t, 0, 0), 'iron', 10, 5)
    b.cyl(.02, .16, (0, .02, -.1), (12, 0, 0), 'wood2', seg=10); b.torus(.045, .009, (0, .24, .1), (0, 0, 0), 'coral', 12, 5); b.cyl(.01, .06, (0, .24, .08), c='brass', seg=6); b.ball(.03, (.05, .48, .06), (1, 1, .6), c='blood', sub=1); return [b]

def flare():
    b = Part('Body'); b.cyl(.03, .22, (0, .14, .05), (90, 0, 0), 'brass', seg=14); b.cyl(.038, .05, (0, .24, .05), (90, 0, 0), 'coral', seg=14); b.box((.05, .12, .06), (0, .0, .045), c='iron2', bev=.01); b.box((.042, .05, .13), (0, -.045, -.04), (18, 0, 0), 'wood2', .01); b.box((.012, .03, .03), (0, -.05, .09), (-30, 0, 0), 'iron', .003)
    b.torus(.022, .004, (0, .01, -.0), (0, 90, 0), 'brass', 10, 4); b.tube([(0, -.09, -.12), (.01, -.12, -.17), (.03, -.10, -.2)], .005, 'rope', 4)
    b.box((.09, .05, .1), (0, -.07, -.06), (18, 0, 0), 'skin2', .014)
    for i in range(3): b.box((.1, .022, .024), (0, -.018 - i * .01, -.02 - i * .032), (18, 0, 0), 'skin2', .006)
    b.tube([(0, -.1, -.11), (0, -.2, -.18), (0, -.34, -.26)], .036, 'skin2', 8); b.lathe([(.034, 0), (.056, .02), (.06, .25), (0, .25)], (0, -.2, -.18), (62, 0, 0), 'green', 12)
    g = Part('Glow', (0, .27, .05)); g.ball(.024, (0, .268, .05), c='glow', sub=1, e=1); return [b, g]

def net_open():
    b = Part('Body')
    for k in range(4):
        r = .3 + k * .235; b.torus(r, .014, (0, 0, .30 * max(0, 1 - r) ** 1.2 * 1.6), c='rope', seg=30, ring=4)
    for i in range(12): a = i * math.pi / 6; b.tube([(math.cos(a) * r, math.sin(a) * r, .3 * max(0, 1 - r) ** 1.2 * 1.6) for r in (.05, .3, .535, .77, 1.0)], .012, 'rope', 4); b.ball(.045, (math.cos(a), math.sin(a), 0), c='iron2', sub=1)
    random.seed(9)
    for i in range(34): a = random.random() * 6.283; r = .2 + .75 * random.random(); b.box((.15, .13, .01), (math.cos(a) * r, math.sin(a) * r, .3 * (1 - r) ** 1.2 * 1.6 + .01), (random.uniform(-20, 20), random.uniform(-20, 20), random.random() * 90), random.choice(['green', 'moss', 'canvas']), 0)
    return [b]
ALL = dict(tool_hands=hands, tool_helmet=helmet, tool_sack=sack, tool_vent=vent, tool_turbine=turbine, tool_net=net, tool_mortar=mortar, tool_pipe=pipe, tool_flare=flare, net_open=net_open)
