"""Every sound in the game, synthesised. No samples.   python synth.py <out folder>   (needs numpy, scipy, ffmpeg)"""
import numpy as np, sys, os, subprocess, tempfile
from concurrent.futures import ProcessPoolExecutor
from scipy.signal import butter, sosfilt, fftconvolve
from scipy.io import wavfile
SR = 44100; OUT = sys.argv[1] if len(sys.argv) > 1 else 'out'
def t_(d): return np.arange(int(SR * d)) / SR
def hz(m): return 440 * 2 ** ((m - 69) / 12)
def env(n, a=.005, d=.0, curve=5.0): e = np.exp(-curve * np.arange(n) / n); k = max(1, int(a * SR)); e[:k] *= np.linspace(0, 1, k); r = min(n, 400); e[-r:] *= np.linspace(1, 0, r); return e
def filt(x, f, kind='low', o=2): return sosfilt(butter(o, f, kind, fs=SR, output='sos'), x)
def noise(n, seed=0): return np.random.default_rng(seed).uniform(-1, 1, n)
def sweep(f0, f1, d, k=1.0): t = np.linspace(0, 1, int(SR * d)) ** k; f = f0 * (f1 / f0) ** t; return np.sin(2 * np.pi * np.cumsum(f) / SR)
def hall(d=2.2, seed=1, bright=5000): n = int(SR * d); r = noise(n, seed) * np.exp(-5.5 * np.arange(n) / n); r = filt(r, bright); r[:200] = 0; return r / np.sqrt((r ** 2).sum())
IR = hall(2.6); IRS = hall(1.0, 2, 7000)
def verb(x, wet=.3, ir=IR): y = fftconvolve(x, ir)[:len(x) + len(ir) // 2]; o = np.zeros(len(y)); o[:len(x)] = x * (1 - wet * .4); return o + y * wet
def mix(*xs): n = max(len(x) for x in xs); o = np.zeros(n); [o.__setitem__(slice(0, len(x)), o[:len(x)] + x) for x in xs]; return o
def at(x, s): return np.concatenate([np.zeros(int(s * SR)), x])
def bell(f, d=1.6, v=1.0, soft=0): t = t_(d); n = len(t); return v * (np.sin(2 * np.pi * f * t) * env(n, .003, curve=5) + .45 * np.sin(2 * np.pi * f * 2.0 * t) * env(n, .002, curve=8) + (.22 - soft * .2) * np.sin(2 * np.pi * f * 4.07 * t) * env(n, .001, curve=16) + (.1 - soft * .1) * np.sin(2 * np.pi * f * 6.8 * t) * env(n, .001, curve=30))
def pluck(f, d=.9, v=1.0): t = t_(d); n = len(t); return v * sum(np.sin(2 * np.pi * f * k * t + k) / k ** 1.5 * env(n, .003, curve=4 + 2.2 * k) for k in range(1, 7))
def pad(f, d, v=1.0):
    t = t_(d); x = sum(np.sin(2 * np.pi * f * (1 + c) * t + p) + .35 * np.sin(4 * np.pi * f * (1 + c) * t + p * 2) + .12 * np.sin(6 * np.pi * f * (1 + c) * t) for c, p in ((-.0022, 0), (.0019, 2), (0, 4))) / 3
    n = len(t); a, r = min(n // 3, int(.7 * SR)), min(n // 2, int(1.1 * SR)); e = np.ones(n); e[:a] = np.sin(np.linspace(0, np.pi / 2, a)) ** 2; e[-r:] *= np.cos(np.linspace(0, np.pi / 2, r)) ** 2; return v * x * e
def trem(x, r, dep): return x * (1 - dep + dep * np.sin(2 * np.pi * r * np.arange(len(x)) / SR))
def shape(n, a, r): a, r = min(n // 2, int(a * SR)), min(n // 2, int(r * SR)); e = np.ones(n); e[:a] = np.linspace(0, 1, a) ** .7; e[-r:] *= np.linspace(1, 0, r) ** 1.4; return e
def saw(f, d, vib=.0, scoop=0, H=24, odd=False):
    t = t_(d); g = f * (1 + vib * np.sin(2 * np.pi * 5.4 * t) * np.clip(t * 2.5 - .4, 0, 1)) * (1 - scoop * np.exp(-t * 26)); ph = 2 * np.pi * np.cumsum(g) / SR; return sum(np.sin(k * ph) / k for k in range(1, min(H, int(9000 / f)) + 1, 2 if odd else 1))
def trumpet(f, d, v=1.0): x = saw(f, d, .008, .05); x = filt(x, (900, 2600), 'band') * 1.5 + x * .16; return v * np.tanh(x * 1.4) * shape(len(x), .03, .09) * .8       # with a mute in, and a drink inside
def clarinet(f, d, v=1.0): x = saw(f, d, .004, .02, 14, True); return v * filt(x, 2400) * shape(len(x), .04, .08)
def squeeze(f, d, v=1.0): x = saw(f * .997, d) + saw(f * 1.004, d) + .5 * saw(f * 2.003, d); x = filt(filt(x, 3800), 220, 'high'); return v * trem(x, 5.8, .12) * shape(len(x), .05, .07) * .34   # an accordion, leaking
def whistler(f, d, v=1.0): t = t_(d); g = f * 2 * (1 + .009 * np.sin(2 * np.pi * 5.2 * t) * np.clip(t * 2, 0, 1)) * (1 - .06 * np.exp(-t * 18)); n = len(t); return v * (np.sin(2 * np.pi * np.cumsum(g) / SR) + filt(noise(n, int(f)), (f * 1.7, f * 2.4), 'band') * .22) * shape(n, .05, .12)
def string(f, d, v=1.0, damp=.5, bright=1.0):          # Karplus-Strong, for gut strings and broken pianos
    n = int(d * SR); p = max(2, int(SR / f)); b = filt(noise(p, int(f * 7) % 9999), 6000 * bright) ; o = np.zeros(n); k = min(p, n); o[:k] = b[:k]; a = .994 ** (110 / f * .4 + .6)
    for i in range(p, n, p): m = min(p, n - i); prev = o[i - p:i - p + m]; sh = np.concatenate([[o[i - p - 1] if i > p else 0], prev[:-1]]); o[i:i + m] = a * ((1 - damp) * prev + damp * sh)
    o = np.interp(np.arange(n) * (p + damp) * f / SR, np.arange(n), o, right=0)          # a whole number of samples is never quite in tune
    return v * o * shape(n, .001, .05) / (np.abs(o).max() + 1e-9)
def upright(f, d, v=1.0): x = string(f, max(d, .5), v, .55, .35); t = t_(max(d, .5))[:len(x)]; return x * .6 + v * np.sin(2 * np.pi * f * t) * env(len(x), .008, curve=3.2) * .8
def piano(f, d, v=1.0): return (string(f * .996, d, v, .45, .7) + string(f * 1.005, d, v, .45, .7)) * .5
def tuba(f, d, v=1.0): x = saw(f, d, .002, .08, 10); return v * filt(x, 520) * shape(len(x), .03, .08)
def brass(f, d, v=1.0): x = saw(f, d, .005, .03) + saw(f * 1.004, d, .005, .03); return v * filt(x, 1700) * shape(len(x), .06, .12) * .5
VOWEL = dict(a=(730, 1090, 2440), o=(500, 850, 2400), u=(320, 800, 2240), e=(530, 1840, 2480), i=(290, 2200, 2900))
def vox(f, vow, d, seed=0, rough=0.0, gap=1.0):        # a throat. Not always attached to anything
    n = int(d * SR); r = np.random.default_rng(seed); t = np.arange(n) / SR; g = f * (1 + r.uniform(-.1, .14) * np.sin(np.pi * t / d) + rough * filt(noise(n, seed), 60) * 2); ph = np.cumsum(g) / SR % 1; x = (1 - ph) ** 2 - .33 + noise(n, seed + 1) * (.05 + rough * .35)
    a = VOWEL[vow]; return sum(filt(x, (q * .88, q * 1.12), 'band') * w for q, w in zip(a, (1, .7, .3))) * shape(n, .012, .03) * gap
# ------------------------------------------------------------------ music
N = dict(C=0, Db=1, D=2, Eb=3, E=4, F=5, Gb=6, G=7, Ab=8, A=9, Bb=10, B=11)
Q = {'': (0, 4, 7), 'm': (0, 3, 7), '7': (0, 4, 7, 10), 'M7': (0, 4, 7, 11), 'm7': (0, 3, 7, 10), 's': (0, 5, 7), 'a': (0, 2, 7), '6': (0, 4, 7, 9), 'm9': (0, 3, 7, 14)}
def ch(s): r = s[:2] if len(s) > 1 and s[1] == 'b' else s[:1]; return N[r], Q[s[len(r):]]
def note(s): r = s[:-1]; return 12 * (int(s[-1]) + 1) + N[r]
class Song:
    def __init__(s, bpm, beats, chords, melody, swing=0): s.swing = swing; s.b = 60 / bpm; s.beats = beats; s.ch = chords.split(); s.len = s.b * beats * len(s.ch); s.mel = melody
    def loop(s, x, wet=.35):
        n = int(s.len * SR); y = verb(x, wet); o = np.zeros(n)
        for i in range(0, len(y), n): seg = y[i:i + n]; o[:len(seg)] += seg          # tails wrap, so the loop has no seam
        return o
    def blank(s): return np.zeros(int((s.len + 6) * SR))
    def put(s, o, x, beat, g=1): beat += s.swing * (abs(beat % 1 - .5) < .01); i = int(beat * s.b * SR); x = x[:max(0, len(o) - i)]; o[i:i + len(x)] += x * g
    def comp(s, pat, inst, lo=52, g=.2, wet=.25):              # chords, on given beats
        o = s.blank(); rng = np.random.default_rng(8)
        for i, c in enumerate(s.ch):
            r, q = ch(c); base = lo + (r - lo) % 12
            for beat, d in pat:
                for k in q: m = base + k; m -= 12 if m > lo + 15 else 0; s.put(o, inst(hz(m), d * s.b), i * s.beats + beat, g * rng.uniform(.85, 1.1))
        return s.loop(o, wet)
    def walk(s, inst, lo=31, g=.6):                               # root, third, fifth, and a step towards wherever is next
        o = s.blank()
        for i, c in enumerate(s.ch):
            r, q = ch(c); m = lo + (r - lo) % 12; r2, _ = ch(s.ch[(i + 1) % len(s.ch)]); m2 = lo + (r2 - lo) % 12; line = [m, m + q[1], m + q[2], m2 + (1 if m2 <= m else -1)][:s.beats]
            for b, k in enumerate(line): s.put(o, inst(hz(k), s.b * .95), i * s.beats + b, g * (1 if b % 2 == 0 else .85))
        return s.loop(o, .1)
    def tune(s, inst, g=1, oct=0, wet=.4):
        o = s.blank(); b = 0
        for tok in s.mel.split():
            if tok == '|': continue
            p, d = tok.split(':'); d = float(d)
            if p != '-': s.put(o, inst(hz(note(p) + 12 * oct), d * s.b), b, g)
            b += d
        assert abs(b - s.beats * len(s.ch)) < .01, (b, s.beats * len(s.ch)); return s.loop(o, wet)
    def arp(s, pat, inst, lo=60, g=.3, wet=.3):
        o = s.blank(); rng = np.random.default_rng(4)
        for i, c in enumerate(s.ch):
            r, q = ch(c); base = lo + (r - lo) % 12; seq = [base + k for k in q] + [base + 12 + k for k in q]
            for beat, k in pat: s.put(o, inst(hz(seq[k % len(seq)])), i * s.beats + beat, g * rng.uniform(.8, 1.1))
        return s.loop(o, wet)
    def bass(s, pat, inst, lo=33, g=.6):
        o = s.blank()
        for i, c in enumerate(s.ch):
            r, q = ch(c); m = lo + (r - lo) % 12
            for beat, k, d in pat: s.put(o, inst(hz(m + q[k % len(q)]), d * s.b), i * s.beats + beat, g)
        return s.loop(o, .12)
    def drums(s, kick=(), snare=(), brush=(), ride=(), roll=(), every=1):
        o = s.blank(); n = int(.2 * SR); k = sweep(120, 42, .3, .45) * env(int(.3 * SR), .002, curve=6); sn = filt(noise(n, 3), (900, 7000), 'band') * env(n, .001, curve=7) + np.sin(2 * np.pi * 190 * t_(.2)) * env(n, .001, curve=12) * .6
        nb = int(.2 * SR); br = filt(noise(nb, 4), (2200, 8000), 'band') * np.sin(np.linspace(0, np.pi, nb)) ** 1.2; nr = int(.5 * SR); rd = filt(noise(nr, 5), 6500, 'high') * env(nr, .001, curve=8) * .6 + sum(np.sin(2 * np.pi * f * t_(.5)) for f in (3170, 4410, 5230)) * env(nr, .001, curve=9) * .1
        for i in range(len(s.ch)):
            for hits, x, g in ((kick, k, .62), (snare, sn, .34), (brush, br, .20), (ride, rd, .13)):
                for b in hits: s.put(o, x, i * s.beats + b, g)
            if i % every == every - 1:
                for b, d in roll:
                    m = int(d * s.b * 18)
                    for q in range(m): s.put(o, sn, i * s.beats + b + d * q / m + .001, .07 + .17 * q / m)
        return s.loop(o, .14)
def songs():
    # The bugle call, G C Eb G, belongs to the Colonel. It is a swagger, then a drunk's waltz upside down, then a dirge, and last of all it goes major.
    A = 'G4:1 C5:1 Eb5:1 G5:1 Gb5:1 F5:.5 Eb5:.5 C5:2 Ab5:1.5 G5:.5 F5:1 C5:1 Eb5:3 -:1 C5:.5 Eb5:.5 Gb5:1 Ab5:1 Gb5:1 '; A2 = A + 'F5:.5 G5:.5 F5:.5 D5:.5 B4:1 D5:1 C5:3 -:1 -:4 '
    mint = Song(112, 4, 'Cm7 Cm7 Fm7 Cm7 Ab7 G7 Cm7 G7 ' + 'Cm7 Cm7 Fm7 Cm7 Ab7 G7 Cm7 Cm7 ' + 'Fm7 Fm7 Cm7 Cm7 Ab7 Ab7 G7 G7 ' + 'Cm7 Cm7 Fm7 Cm7 Ab7 G7 Cm7 Cm7',
        A + 'F5:1 D5:1 B4:1 G4:1 C5:2 Eb5:.5 D5:.5 C5:1 B4:1 D5:1 G4:1 -:1 ' + A2 + 'C5:1 F5:1 Ab5:1 C6:1 B5:.5 C6:.5 Ab5:1 F5:2 G5:1 Eb5:1 C5:1 Eb5:1 D5:.5 Eb5:.5 C5:3 Eb5:1 Ab5:1 Gb5:1 Eb5:1 C5:2 Eb5:1 Gb5:1 G5:1 F5:1 D5:1 B4:1 G4:2 -:2 ' + A2, .14)
    dock = Song(138, 3, 'Dm Dm Gm Gm A7 A7 Dm Dm Dm Dm Gm Gm A7 A7 Dm D7 Gm Gm Dm Dm A7 A7 Dm D7 Gm Gm Dm Bb Gm A7 Dm Dm',
        'A4:1 D5:1 F5:1 A5:2 G5:1 Bb5:1 A5:1 G5:1 D5:3 E5:1 G5:1 Bb5:1 A5:1 G5:1 E5:1 F5:2 E5:1 D5:3 A4:1 D5:1 F5:1 A5:2 C6:1 Bb5:1 A5:1 Bb5:1 G5:3 E5:1 F5:1 G5:1 Bb5:1 A5:1 Db5:1 D5:3 D5:1 Gb5:1 A5:1 '
        'Bb5:2 G5:1 D5:1 G5:1 Bb5:1 A5:2 F5:1 D5:3 E5:1 A5:1 G5:1 F5:1 E5:1 Db5:1 D5:1 F5:1 A5:1 Gb5:2 A5:1 Bb5:2 G5:1 Bb5:1 C6:1 D6:1 A5:2 F5:1 D5:2 F5:1 G5:1 Bb5:1 A5:1 G5:1 E5:1 Db5:1 D5:3 -:3')
    land = Song(76, 4, 'Am Am F E7 Am Am Dm E7 C G Am F Dm Am E7 E7 Am Am F E7 Am Dm E7 Am',
        'A4:1.5 B4:.5 C5:1 E5:1 E5:3 D5:1 C5:1.5 B4:.5 A4:1 C5:1 B4:3 E4:1 A4:1.5 B4:.5 C5:1 E5:1 A5:3 G5:1 F5:1 E5:1 D5:1 C5:1 B4:4 G5:2 E5:1 C5:1 D5:2 B4:1 G4:1 C5:1.5 D5:.5 E5:1 A4:1 A4:3 C5:1 F5:1.5 E5:.5 D5:1 F5:1 E5:2 C5:1 A4:1 B4:1.5 C5:.5 D5:1 Ab4:1 E5:4 '
        'A4:1.5 B4:.5 C5:1 E5:1 E5:3 D5:1 C5:1.5 B4:.5 A4:1 C5:1 B4:3 E4:1 A4:1 C5:1 E5:1 A5:1 F5:2 D5:1 C5:1 B4:2 Ab4:2 A4:4')
    home = Song(92, 4, 'C C F C Am D7 G G7 C E7 Am F C G7 C C', 'G4:1 C5:1 E5:1 G5:1 G5:1 F5:.5 E5:.5 C5:2 A5:1.5 G5:.5 F5:1 C5:1 E5:4 E5:1 A5:1 C6:1 B5:1 A5:1 Gb5:1 D5:2 G5:3 D5:1 F5:2 D5:1 B4:1 G4:1 C5:1 E5:1 G5:1 Ab5:2 B5:1 E5:1 C6:2 A5:2 A5:1 G5:1 F5:1 A5:1 G5:2 E5:1 C5:1 D5:2 B4:1 D5:1 C5:4 -:4')
    pno = lambda f, d: piano(f, max(d, .35), .8)
    return {
        'mus_mint_0': lambda: mint.walk(upright, 31, .8) + mint.drums(brush=[0, 1, 2, 3], ride=[]) * .7, 'mus_mint_1': lambda: mint.tune(trumpet, .5, 0, .3), 'mus_mint_2': lambda: mint.comp([(1, .3), (2.5, .25), (3, .3)], pno, 53, .28) + mint.drums(ride=[0, 1, 1.5, 2, 3, 3.5]), 'mus_mint_3': lambda: mint.drums(kick=[0, 2], snare=[1, 3], roll=[(3, 1)], every=4) + mint.tune(clarinet, .3, 1, .3),
        'mus_dock_0': lambda: dock.bass([(0, 0, .8)], tuba, 34, .8) + dock.comp([(1, .4), (2, .4)], squeeze, 57, .16), 'mus_dock_1': lambda: dock.tune(squeeze, .75, 0, .25), 'mus_dock_2': lambda: dock.arp([(i * .5, k) for i, k in enumerate((0, 2, 3, 4, 3, 2))], lambda f: string(f, .5, .7, .4), 62, .5) + dock.drums(brush=[1, 2]), 'mus_dock_3': lambda: dock.drums(kick=[0], snare=[1, 2], roll=[(2, 1)], every=4) + dock.tune(clarinet, .3, 1, .25),
        'mus_land_0': lambda: land.comp([(0, 3.9)], brass, 45, .22, .45) + land.bass([(0, 0, 3.2), (3, 2, .8)], tuba, 33, .6), 'mus_land_1': lambda: land.tune(whistler, .42, 0, .5), 'mus_land_2': lambda: land.drums(kick=[0, 2], roll=[(3, 1)], snare=[1, 1.5, 2.5], every=2) + land.bass([(0, 0, .5), (1, 0, .5), (2, 2, .5), (3, 0, .5)], upright, 33, .7), 'mus_land_3': lambda: land.drums(kick=[.5, 1.5, 2.5, 3, 3.5], ride=[0, 1, 2, 3]) + land.tune(trumpet, .34, 0, .35) + land.arp([(i * .5, k) for i, k in enumerate((0, 2, 4, 2, 5, 4, 2, 4))], lambda f: string(f, .5, .7, .4), 57, .3),
        'mus_end': lambda: home.comp([(0, 1.9), (2, 1.9)], brass, 48, .16, .4) + home.bass([(0, 0, .9), (2, 2, .9)], tuba, 34, .6) + home.tune(trumpet, .26, 0, .35) + home.tune(whistler, .3, 0, .4) + home.tune(brass, .3, -1, .35) + home.drums(kick=[0, 2], snare=[1, 3, 3.5], roll=[(2, 2)], every=4) * .7,
    }
# ------------------------------------------------------------------ effects
def whoosh(d, f0, f1, seed=1, k=1.0):
    n = int(SR * d); x = noise(n, seed); o = np.zeros(n); B = 512; z = None
    for i in range(0, n, B):
        f = f0 * (f1 / f0) ** ((i / n) ** k); s = butter(2, (f * .6, min(f * 1.6, 20000)), 'band', fs=SR, output='sos'); z = np.zeros((s.shape[0], 2)) if z is None else z; o[i:i + B], z = sosfilt(s, x[i:i + B], zi=z)
    return o * np.sin(np.linspace(0, np.pi, n)) ** .8
def loopify(x, f=.35): k = int(f * SR); a = x[:-k].copy(); w = np.linspace(0, 1, k); a[:k] = a[:k] * np.sqrt(w) + x[-k:] * np.sqrt(1 - w); return a
def crunch(seed, d=.16, f=(1800, 9000)): n = int(d * SR); r = np.random.default_rng(seed); x = np.zeros(n); [x.__setitem__(slice(p, p + 300), x[p:p + 300] + r.uniform(.3, 1) * np.sin(2 * np.pi * r.uniform(2200, 6500) * np.arange(300) / SR)[:len(x[p:p + 300])] * np.exp(-np.arange(300) / 60)[:len(x[p:p + 300])]) for p in r.integers(0, n - 300, 16)]; return x * env(n, .002, curve=4) + .25 * filt(noise(n, seed), f, 'band') * env(n, .001, curve=8)
def chord(ms, gap=.07, inst=bell, d=1.8, v=.5): return mix(*[at(inst(hz(m), d, v), i * gap) for i, m in enumerate(ms)])
def talk(f, d, k, seed):
    t = t_(d); r = np.random.default_rng(seed); g = 1 + r.uniform(-.08, .12) * np.sin(np.pi * t / d); ph = 2 * np.pi * np.cumsum(f * g) / SR; x = sum(np.sin(i * ph) * a for i, a in enumerate(k, 1)); return x * np.sin(np.linspace(0, np.pi, len(t))) ** .6
def wet(d, seed, n=14, f=(180, 900), up=1.0):       # bubbles in something you shouldn't look at
    o = np.zeros(int(d * SR)); r = np.random.default_rng(seed)
    for _ in range(n): L = r.uniform(.02, .09); a = r.uniform(*f); x = sweep(a, a * r.uniform(1.3, 2.6) * up, L) * np.sin(np.linspace(0, np.pi, int(L * SR))) ** 1.5; p = int(r.uniform(0, max(.001, d - L)) ** 1 * SR); x = x[:len(o) - p]; o[p:p + len(x)] += x * r.uniform(.3, 1)
    return o
def slap(d, seed, lo=200, hi=3200): n = int(d * SR); return filt(noise(n, seed), (lo, hi), 'band') * env(n, .002, curve=9)
def boom(f0, f1, d, seed, crack=1.0): n = int(d * SR); return np.tanh(mix(sweep(f0, f1, d, .45) * env(n, .001, curve=5) * 1.6, filt(noise(n, seed), 3200) * env(n, .001, curve=10) * crack, filt(noise(n, seed + 1), 300) * env(n, .004, curve=3.5) * 1.5) * 1.3)
def clank(f, d, v=.5): t = t_(d); n = len(t); return v * sum(np.sin(2 * np.pi * f * k * t) * env(n, .001, curve=5 + i * 3) / (1 + i * .5) for i, k in enumerate((1, 1.51, 2.76, 4.07, 5.4)))
def till(): return mix(clank(1450, .5, .4), at(clank(1930, .9, .45), .07), at(crunch(9, .12) * .4, .03))
def sfx():
    motor = lambda f, d, dep=.3, r=11: sum(np.sin(2 * np.pi * f * k * t_(d)) / k ** 1.1 for k in (1, 2, 3, 4, 5, 7)) * (1 + dep * np.sin(2 * np.pi * r * t_(d))); nz = lambda d, s, lo, hi: filt(noise(int(d * SR), s), (lo, hi), 'band')
    d = dict(
        grab=lambda: mix(crunch(1, .08) * .3, clank(1180, .22, .5), at(clank(1560, .28, .35), .035), at(clank(990, .18, .25), .07)), helmet=lambda: mix(crunch(2, .24), clank(620, .35, .35), whoosh(.2, 700, 2400) * .6), stuff=lambda: mix(crunch(3, .4) * .9, whoosh(.4, 300, 1100, 4) * 1.2, wet(.4, 5, 5) * .3),
        vent=lambda: loopify(nz(2.4, 7, 300, 1700) * .8 + motor(116.5, 2.4) * .12), turbine=lambda: loopify(nz(2.4, 8, 160, 1500) + motor(73.4, 2.4, .5) * .2 + np.sin(2 * np.pi * 1174 * t_(2.4)) * .05), pipe=lambda: loopify(nz(2.4, 9, 300, 2300) * (.7 + .3 * np.sin(2 * np.pi * 9.17 * t_(2.4))) + motor(55, 2.4, .6, 7) * .25), swarm=lambda: loopify(sum(filt(saw(f, 2.4), 2600) * (1 + .5 * np.sin(2 * np.pi * v * t_(2.4))) for f, v in ((174, 5.4), (185, 6.2), (233, 7.1))) * .2 + nz(2.4, 10, 3000, 6000) * .12 * (np.sin(2 * np.pi * 21.25 * t_(2.4)) > 0)),
        throw=lambda: whoosh(.55, 400, 1500, 11), netland=lambda: mix(crunch(5, .5), crunch(6, .7) * .7, sweep(130, 60, .25) * env(int(.25 * SR), .002, curve=5) * .7), mortar=lambda: verb(mix(boom(210, 45, .45, 12, .7), at(clank(310, .4, .3), .02)), .2, IRS),
        load=lambda: mix(*[at(mix(crunch(20 + i, .10) * .25, clank(1050 + 130 * (i * 3 % 5), .16, .4)), i * .05) for i in range(5)], at(clank(240, .5, .7), .22), at(slap(.08, 24, 200, 1500) * .8, .22)), launch=lambda: verb(mix(boom(150, 30, .9, 13), at(whoosh(1.1, 900, 4200, 14, .6) * .5, .06)), .35),
        ping=lambda: bell(hz(88), 1.1, .5, 1), buy=till, bigbuy=lambda: verb(mix(till(), at(chord((60, 63, 67, 72, 75, 79), .06, trumpet, .9, .35), .12), at(boom(100, 42, .5, 15, .4), .45)), .3), open=lambda: mix(slap(.1, 16, 120, 900), at(clank(190, .4, .4), .03), at(whoosh(.2, 500, 1100, 17) * .4, .02)),
        stitch=lambda: mix(sweep(700, 1500, .09) * env(int(.09 * SR), .004, curve=3) * .4, at(bell(hz(81), .5, .4), .06)), node=lambda: mix(wet(.22, 18, 5, (240, 600)) * .9, slap(.12, 19) * .6, at(sweep(500, 1300, .12) * env(int(.12 * SR), .01, curve=3) * .3, .1), at(slap(.05, 20, 900, 5000) * .7, .24)), organ=lambda: verb(mix(wet(.6, 21, 14) * .6, at(chord((60, 63, 67, 72), .1, trumpet, 1.1, .4), .15), at(slap(.14, 22) * .8, .0)), .3, IRS),
        part=lambda: verb(mix(wet(.5, 23, 9) * .5, *[at(trumpet(hz(m), dd, .5), s) for m, s, dd in ((67, .1, .2), (72, .3, .2), (75, .5, .2), (79, .7, .8))]), .35), spark=lambda: mix(bell(hz(93), .5, .4), at(bell(hz(100), .5, .25), .04)),
        layer=lambda: verb(mix(brass(hz(48), 1.6), brass(hz(55), 1.6), brass(hz(63), 1.6) * .8, boom(90, 40, .7, 25, .3), at(chord((79, 84, 87, 91), .1, d=1.6, v=.25), .3)) * .5, .4),
        splat=lambda: mix(slap(.22, 41, 120, 2400) * 1.3, wet(.7, 42, 22, (140, 700)) * .7, sweep(170, 60, .18) * env(int(.18 * SR), .001, curve=5) * .9, at(slap(.1, 43) * .5, .16), at(slap(.08, 44) * .35, .33)), squelch=lambda: mix(wet(.26, 45, 9, (160, 620)), slap(.09, 46, 200, 1600) * .8), inflate=lambda: mix(squeal(.95), whoosh(1.0, 300, 900, 47, .7) * .35, wet(.95, 48, 10, (150, 500), 1.4) * .35),
        pop=lambda: mix(sweep(420, 1300, .06) * env(int(.06 * SR), .001, curve=3), slap(.05, 49, 600, 6000), at(chord((84, 88, 91), .05, d=.7, v=.25), .05)), boing=lambda: sum(np.sin(2 * np.pi * np.cumsum(f * (1 + .35 * np.exp(-6 * t_(.7)) * np.sin(2 * np.pi * 13 * t_(.7)))) / SR) * g for f, g in ((190, 1), (380, .5), (575, .3))) * env(int(.7 * SR), .003, curve=5),
        bone=lambda: mix(*[at(sum(np.sin(2 * np.pi * f * t_(.09)) for f in (1080 * r, 1730 * r, 2610 * r)) * env(int(.09 * SR), .001, curve=9) * g, s) for r, s, g in ((1, 0, 1), (1.2, .07, .7), (.9, .15, .5), (1.1, .2, .3))]), mine=lambda: verb(mix(at(clank(2100, .08, .4), 0), at(boom(170, 26, 1.1, 51, 1.3), .09), at(wet(.6, 52, 16) * .35, .25)), .3),
        cough=lambda: verb(mix(vox(120, 'a', .11, 53, .9), at(vox(100, 'o', .2, 54, .9), .17), at(slap(.1, 55, 400, 2600) * .3, .17), at(slap(.05, 56) * .3, .5)) * 2, .2, IRS), jam=lambda: mix(motor(60, .5, .8, 17) * env(int(.5 * SR), .01, curve=3) * .4, at(slap(.14, 57, 100, 900) * 1.4, .4), at(wet(.2, 58, 4), .42)), glug=lambda: mix(*[at(sweep(210 + i * 28, 420 + i * 40, .1) * np.sin(np.linspace(0, np.pi, int(.1 * SR))) ** 1.3, i * .15) for i in range(5)]),
        paper=lambda: mix(slap(.12, 59, 2500, 9000) * .7, at(slap(.2, 60, 1800, 8000) * .5, .1), at(slap(.08, 61, 3000, 10000) * .5, .3)), whistle=lambda: sweep(1900, 420, 1.5, 1.3) * np.linspace(.25, 1, int(1.5 * SR)) * .7 + nz(1.5, 62, 900, 2500) * .08,
        crow=lambda: mix(*[at(np.tanh(vox(430, 'a', .24, 63 + i, .55) * 4 + filt(saw(410 - i * 20, .24), (900, 2300), 'band') * .8) * shape(int(.24 * SR), .02, .1), i * .32) for i in range(2)]), swoop=lambda: whoosh(.45, 1400, 500, 21), flare=lambda: mix(boom(260, 70, .2, 64, .9) * .7, at(whoosh(1.1, 1200, 5200, 65, .6) * .8, .05)), dredge=lambda: verb(mix(clank(118, 1.1, .8), at(clank(94, 1.3, .9), .35), boom(80, 35, .6, 66, .5)), .35),
        shaft=lambda: verb(mix(motor(41, 1.6, .7, 6) * np.sin(np.linspace(0, np.pi, int(1.6 * SR))) * .4, *[at(clank(300 + 40 * (i % 2), .2, .4), i * .19) for i in range(8)], at(boom(90, 32, .8, 67, .5), 1.4)), .3),
        click=lambda: mix(clank(1700, .06, .5), slap(.03, 68, 800, 5000) * .6), nope=lambda: mix(tuba(hz(43), .14, .7), at(tuba(hz(39), .24, .7), .15)), step_a=lambda: mix(slap(.1, 31, 140, 1000), crunch(69, .1) * .12), step_b=lambda: mix(slap(.1, 32, 120, 900), crunch(70, .1) * .12), brass_a=lambda: mix(crunch(33, .10) * .3, clank(1320, .13, .35), at(clank(1710, .16, .25), .03)), brass_b=lambda: mix(crunch(34, .10) * .3, clank(1190, .13, .35), at(clank(1560, .16, .25), .035)),
        jump=lambda: mix(whoosh(.2, 350, 800, 35) * .6, vox(140, 'u', .09, 71, .4) * .8), gate=lambda: verb(mix(nz(2.4, 37, 60, 420) * np.sin(np.linspace(0, np.pi, int(2.4 * SR))) * 1.4, sweep(140, 95, 2.0) * nz(2.0, 38, 2, 14) * 2, at(boom(100, 30, 1.0, 39), 1.9)), .4), medal=lambda: verb(mix(*[at(trumpet(hz(m), dd, .5), s) for m, s, dd in ((72, 0, .1), (72, .12, .1), (72, .24, .1), (79, .36, .6))]), .3, IRS),
        wind=lambda: loopify(nz(8, 43, 120, 520) * (.6 + .4 * np.sin(2 * np.pi * t_(8) / 7.65)), .35))
    for who, f, r in (('colonel', 105, .30), ('dray', 82, .45), ('juno', 205, .10), ('general', 128, .16)):
        for i, (v, p, dur) in enumerate((('a', 1, .11), ('o', 1.12, .09), ('e', .92, .10), ('u', 1.2, .08))): d[f'say_{who}_{i}'] = lambda f=f, r=r, v=v, p=p, dur=dur, i=i: vox(f * p, v, dur, i * 7 + int(f), r)
    return d
def squeal(d): t = t_(d); f = 260 * (1 + 2.2 * (t / d) ** 2) * (1 + .03 * np.sin(2 * np.pi * 23 * t)); x = np.sin(2 * np.pi * np.cumsum(f) / SR); return np.tanh(x * 3) * .3 * np.linspace(.3, 1, len(t))
def width(x, mus):  # a different small room for each ear
    n = int(.045 * SR); o = []
    for s in (71, 72):
        ir = noise(n, s) * np.exp(-6 * np.arange(n) / n); ir[:90] = 0; ir /= np.sqrt((ir ** 2).sum()); y = np.fft.irfft(np.fft.rfft(x) * np.fft.rfft(ir, len(x)), len(x)) if mus else fftconvolve(x, ir)[:len(x)]; o.append(x + y * (.32 if mus else .15))
    return np.stack(o, 1)
LOOPS = {'vent', 'turbine', 'pipe', 'swarm', 'wind'}; LEVEL = dict(click=.3, step_a=.28, step_b=.28, brass_a=.32, brass_b=.32, grab=.5, spark=.45, ping=.35, swoop=.45, vent=.5, turbine=.55, pipe=.55, swarm=.35, wind=.45, nope=.5, squelch=.7, bone=.5, paper=.5, stitch=.45, splat=.9, launch=.9, mine=.95)
def job(name):
    fn = songs().get(name) or sfx()[name]; x = np.nan_to_num(fn()); mus = name.startswith('mus'); x = x / (np.abs(x).max() + 1e-9) * (LEVEL.get(name, .75) if not mus else .7)
    if not mus and name not in LOOPS: k = min(len(x), 300); x[-k:] *= np.linspace(1, 0, k)
    w = tempfile.mktemp('.wav'); wavfile.write(w, SR, (np.clip(width(x, mus or name in LOOPS) * .82, -1, 1) * 32767).astype(np.int16)); sub = 'Music' if mus else 'Sfx'; os.makedirs(f'{OUT}/{sub}', exist_ok=True)
    c = subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', w, *(['-c:a', 'libvorbis', '-q:a', '4'] if HAS else ['-c:a', 'vorbis', '-strict', '-2', '-ac', '2', '-q:a', '5']), f'{OUT}/{sub}/{name}.ogg'], capture_output=True, text=True); os.remove(w); return name, len(x) / SR, c.stderr[:200]
HAS = 'libvorbis' in subprocess.run(['ffmpeg', '-v', 'quiet', '-encoders'], capture_output=True, text=True).stdout
if __name__ == '__main__':
    names = list(songs()) + list(sfx())
    with ProcessPoolExecutor(12) as ex:
        for n, d, e in ex.map(job, names): print(f'{n}: {d:.1f}s {e}')
