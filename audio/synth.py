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
def voice(f, d, v=1.0):  # a humming, for Dorothea and the end
    t = t_(d); ph = 2 * np.pi * np.cumsum(f * (1 + .006 * np.sin(2 * np.pi * 5.1 * t) * np.clip(t * 2, 0, 1))) / SR; x = sum(np.sin(k * ph) * g for k, g in ((1, 1), (2, .55), (3, .28), (4, .1), (5, .05))); n = len(t); e = np.minimum(1, np.minimum(np.arange(n) / (.12 * SR), (n - np.arange(n)) / (.22 * SR))); return v * x * e
# ------------------------------------------------------------------ music
N = dict(C=0, Db=1, D=2, Eb=3, E=4, F=5, Gb=6, G=7, Ab=8, A=9, Bb=10, B=11)
Q = {'': (0, 4, 7), 'm': (0, 3, 7), '7': (0, 4, 7, 10), 'M7': (0, 4, 7, 11), 'm7': (0, 3, 7, 10), 's': (0, 5, 7), 'a': (0, 2, 7), '6': (0, 4, 7, 9), 'm9': (0, 3, 7, 14)}
def ch(s): r = s[:2] if len(s) > 1 and s[1] == 'b' else s[:1]; return N[r], Q[s[len(r):]]
def note(s): r = s[:-1]; return 12 * (int(s[-1]) + 1) + N[r]
class Song:
    def __init__(s, bpm, beats, chords, melody): s.b = 60 / bpm; s.beats = beats; s.ch = chords.split(); s.len = s.b * beats * len(s.ch); s.mel = melody
    def loop(s, x, wet=.35):
        n = int(s.len * SR); y = verb(x, wet); o = np.zeros(n)
        for i in range(0, len(y), n): seg = y[i:i + n]; o[:len(seg)] += seg          # tails wrap, so the loop has no seam
        return o
    def blank(s): return np.zeros(int((s.len + 6) * SR))
    def put(s, o, x, beat, g=1): i = int(beat * s.b * SR); x = x[:max(0, len(o) - i)]; o[i:i + len(x)] += x * g
    def pads(s, lo=48):
        o = s.blank()
        for i, c in enumerate(s.ch):
            r, q = ch(c); base = lo + (r - lo) % 12
            for k in q: m = base + k; m = m - 12 if m > lo + 16 else m; s.put(o, pad(hz(m), s.beats * s.b + .8), i * s.beats, .2)
            s.put(o, pad(hz(base - 12), s.beats * s.b + .8), i * s.beats, .16)
        return s.loop(filt(o, 1800), .5)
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
    def bass(s, pat, lo=33, g=.5):
        o = s.blank()
        for i, c in enumerate(s.ch):
            r, q = ch(c); m = lo + (r - lo) % 12
            for beat, k, d in pat: t = t_(d * s.b); f = hz(m + q[k % len(q)]); s.put(o, (np.sin(2 * np.pi * f * t) + .3 * np.sin(4 * np.pi * f * t) + .1 * np.sin(6 * np.pi * f * t)) * env(len(t), .01, curve=3), i * s.beats + beat, g)
        return s.loop(o, .12)
    def drums(s, kick, brush, tick):
        o = s.blank(); k = sweep(110, 45, .22, .5) * env(int(.22 * SR), .002, curve=6); n = int(.16 * SR); br = filt(noise(n, 3), (1800, 7000), 'band') * np.sin(np.linspace(0, np.pi, n)) ** 1.5; nt = int(.05 * SR); tk = filt(noise(nt, 5), 7000, 'high') * env(nt, .001, curve=7)
        for i in range(len(s.ch)):
            for b in kick: s.put(o, k, i * s.beats + b, .5)
            for b in brush: s.put(o, br, i * s.beats + b, .22)
            for b in tick: s.put(o, tk, i * s.beats + b, .16)
        return s.loop(o, .15)
box = lambda f, d: bell(f, 1.9, .5); soft = lambda f, d: bell(f, 2.4, .5, 1); pl = lambda f, d=0: pluck(f, 1.1, .5); hum = lambda f, d: voice(f, d * .97, .28)
def songs():
    # 'Evening, You': a waltz. The three-note answer A-C-F is hers; it comes back in every act.
    lido = Song(92, 3, 'F Am Bb C F Dm Gm C F Am Bb C Dm Bb C F  Bb F Gm Dm Bb Am Gm C F Am Bb C Dm Gm C F',
        'A4:1 C5:1 F5:1 E5:2 C5:1 D5:1 Bb4:1 D5:1 C5:3 A4:1 C5:1 F5:1 A5:2 F5:1 G5:1 Bb5:1 G5:1 E5:3 A4:1 C5:1 F5:1 E5:2 C5:1 D5:1 F5:1 D5:1 G5:2 E5:1 F5:2 D5:1 Bb4:1 D5:1 F5:1 E5:1 D5:1 E5:1 F5:3 '
        'D5:1.5 F5:.5 Bb5:1 A5:2 F5:1 G5:1.5 F5:.5 D5:1 F5:3 D5:1 F5:1 Bb5:1 C5:1 E5:1 A5:1 G5:2 F5:1 E5:3 A4:1 C5:1 F5:1 E5:2 C5:1 D5:1 F5:1 Bb5:1 G5:2 E5:1 F5:1 A5:1 F5:1 D5:1 G5:1 Bb5:1 A5:1 G5:1 E5:1 F5:3')
    harbour = Song(76, 4, 'Dm7 Bb F C Gm7 Bb Dm7 Am  Dm7 Bb F C Gm7 A7 Dm7 Dm7  BbM7 C F Dm7 Gm7 C F A7 Dm7 Bb F C Gm7 A7 Dm7 Dm7',
        'D5:1.5 F5:.5 A5:2 G5:1 F5:1 D5:2 C5:1.5 F5:.5 A5:2 G5:4 Bb5:1.5 A5:.5 G5:1 F5:1 D5:3 F5:1 A5:2 F5:1 D5:1 E5:4 D5:1.5 F5:.5 A5:2 G5:1 F5:1 D5:2 C5:1 A4:1 F5:2 E5:3 C5:1 D5:1 G5:1 Bb5:2 A5:2 E5:1 Db5:1 D5:4 -:4 '
        'A5:1 F5:1 D5:2 G5:1.5 E5:.5 C5:2 A4:1 C5:1 F5:2 F5:4 D5:1 G5:1 Bb5:2 A5:1 G5:1 E5:2 A4:1 C5:1 F5:2 E5:2 Db5:2 D5:1.5 F5:.5 A5:2 G5:1 F5:1 D5:2 C5:1 F5:1 A5:2 G5:4 Bb5:1 A5:1 G5:2 A5:2 Db5:2 D5:4 -:4')
    sea = Song(60, 4, 'DbM7 Ab Bbm7 GbM7 DbM7 Ab GbM7 GbM7  Bbm7 Gb Db Ab Bbm7 Gb Ab Ab DbM7 Ab Bbm7 GbM7 Ebm Ab Db Db',
        'F5:2 Ab5:2 Eb5:3 C5:1 Db5:2 F5:2 Bb4:4 F5:1 Ab5:1 Db5:2 C5:2 Eb5:2 F5:3 Eb5:1 Db5:4 Db5:1 F5:1 Bb5:2 Ab5:2 Gb5:2 F5:3 Db5:1 Eb5:4 Db5:1 F5:1 Bb5:2 Db5:2 Bb5:2 Ab5:4 -:4 F5:1 Ab5:1 Db5:2 Eb5:2 C5:2 Db5:1 F5:1 Ab5:2 Gb5:2 F5:2 Gb5:1 F5:1 Eb5:2 C5:2 Eb5:2 F5:1 Ab5:1 Db5:2 Db5:4')
    eighth = [(i * .5, k) for i, k in enumerate((0, 2, 4, 3, 5, 3))]; e4 = [(i * .5, k) for i, k in enumerate((0, 2, 4, 5, 3, 4, 2, 1))]
    return {
        'mus_lido_0': lambda: lido.pads() * .9, 'mus_lido_1': lambda: lido.tune(box, .62), 'mus_lido_2': lambda: lido.arp(eighth, pl, 53, .3) + lido.bass([(0, 0, 1.6), (1, 2, .8), (2, 2, .8)]), 'mus_lido_3': lambda: lido.drums([0], [1, 2], [.5, 1.5, 2.5]) + lido.tune(soft, .22, 1),
        'mus_harbour_0': lambda: harbour.pads(45), 'mus_harbour_1': lambda: harbour.tune(soft, .7), 'mus_harbour_2': lambda: harbour.arp(e4, pl, 50, .27) + harbour.bass([(0, 0, 1.8), (1.5, 2, .6), (2, 0, 1.6)]), 'mus_harbour_3': lambda: harbour.drums([0, 2.5], [1, 3], [.5, 1.5, 2, 2.5, 3.5]) + harbour.tune(box, .16, 1),
        'mus_sea_0': lambda: sea.pads(44) * 1.05, 'mus_sea_1': lambda: sea.tune(hum, .8, -1) + sea.tune(soft, .35), 'mus_sea_2': lambda: sea.arp([(i * .5, k) for i, k in enumerate((0, 2, 4, 6, 5, 4, 3, 2))], lambda f: bell(f, 1.2, .3, 1), 56, .42) + sea.bass([(0, 0, 3.6), (2, 2, 1.8)]), 'mus_sea_3': lambda: sea.drums([0, 2], [1, 3], [.5, 1, 1.5, 2.5, 3, 3.5]) + sea.arp([(0, 6), (1.5, 5), (2.5, 7)], lambda f: bell(f, 2, .3), 68, .3),
        'mus_end': lambda: lido.pads() + lido.tune(box, .5) + lido.tune(hum, .5, -1) + lido.arp(eighth, pl, 53, .22) + lido.bass([(0, 0, 1.6), (1, 2, .8), (2, 2, .8)], g=.4),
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
def sfx():
    motor = lambda f, d, dep=.3: sum(np.sin(2 * np.pi * f * k * t_(d)) / k ** 1.2 for k in (1, 2, 3, 5)) * (1 + dep * np.sin(2 * np.pi * 11 * t_(d)))
    d = dict(
        grab=lambda: mix(bell(hz(84), .5, .5), crunch(1, .09) * .5), scoop=lambda: mix(crunch(2, .24), whoosh(.22, 700, 2400) * .8, bell(hz(79), .4, .2)), stuff=lambda: mix(crunch(3, .4) * .9, whoosh(.4, 300, 1100, 4) * 1.3),
        vac=lambda: loopify(filt(noise(int(2.4 * SR), 7), (300, 1700), 'band') * .8 + motor(116.5, 2.4) * .12), cyc=lambda: loopify(filt(noise(int(2.4 * SR), 8), (160, 1200), 'band') * 1.0 + motor(73.4, 2.4, .5) * .2),
        straw=lambda: loopify(filt(noise(int(2.4 * SR), 9), (500, 2600), 'band') * (.7 + .3 * np.sin(2 * np.pi * 9.17 * t_(2.4))) + motor(98, 2.4, .6) * .16), swarm=lambda: loopify(sum(np.sin(2 * np.pi * f * t_(2.4) + 3 * np.sin(2 * np.pi * v * t_(2.4))) for f, v in ((220, 5.4), (277, 6.2), (330, 4.6), (441, 7.1))) * .2),
        throw=lambda: whoosh(.55, 400, 1500, 11), netland=lambda: mix(crunch(5, .5), crunch(6, .7) * .7, sweep(130, 60, .25) * env(int(.25 * SR), .002, curve=5) * .7), cannon=lambda: verb(mix(sweep(190, 38, .5, .5) * env(int(.5 * SR), .001, curve=6) * 1.4, filt(noise(int(.4 * SR), 12), 2600) * env(int(.4 * SR), .001, curve=9)), .25, IRS),
        load=lambda: mix(*[at(crunch(20 + i, .14) * .6, i * .05) for i in range(5)], *[at(bell(hz(m), .4, .18), i * .05) for i, m in enumerate((72, 74, 77, 79, 81))]), launch=lambda: verb(mix(sweep(90, 420, .16, .6) * env(int(.16 * SR), .002, curve=3), at(whoosh(.9, 500, 5200, 13, .6), .05) * .9, at(pluck(hz(41), .5, .8), 0)), .3, IRS),
        ping=lambda: bell(hz(88), 1.1, .5, 1), buy=lambda: verb(mix(crunch(9, .08), chord((72, 76, 79, 84), .055, d=1.2), at(bell(hz(96), .8, .2), .22)), .25, IRS), bigbuy=lambda: verb(mix(chord((60, 67, 72, 76, 79, 84, 88), .075, d=2.0), at(sweep(80, 45, .4) * env(int(.4 * SR), .002, curve=5), .0)), .35),
        node=lambda: verb(mix(bell(hz(81), 1.2, .5, .5), at(bell(hz(88), 1.4, .4, .5), .07)), .35, IRS), constellation=lambda: verb(chord((65, 69, 72, 77, 81, 84, 89, 93), .085, d=2.6), .45), spark=lambda: mix(bell(hz(93), .5, .4), at(bell(hz(100), .5, .25), .04)),
        layer=lambda: verb(mix(pad(hz(53), 3), pad(hz(60), 3), pad(hz(69), 3) * .7, at(chord((77, 81, 84, 89), .12, d=2.2, v=.3), .5)) * .5, .45), named=lambda: verb(mix(chord((69, 72, 77), .22, d=2.6, v=.6), at(chord((81, 84, 89), .22, d=2.6, v=.3), .66), pad(hz(53), 3.2) * .35), .5),
        jar=lambda: verb(mix(sweep(300, 900, .07) * env(int(.07 * SR), .001, curve=3), at(chord((76, 79, 83, 88), .09, d=1.6, v=.3), .12), at(whoosh(1.0, 1500, 4200, 17) * .25, .08)), .4), owl=lambda: verb(mix(talk(330, .16, (1, .2), 1) * .5, at(talk(300, .34, (1, .2), 2) * .5, .22)), .35, IRS), swoop=lambda: whoosh(.45, 1400, 500, 21),
        lantern=lambda: verb(mix(whoosh(1.0, 300, 900, 22) * .7, at(chord((72, 79), .12, d=1.2, v=.25), .1)), .3), gram=lambda: verb(chord((84, 81, 77, 72), .16, d=1.6, v=.4)[::-1], .3), well=lambda: verb(mix(sweep(60, 180, 1.2) * np.sin(np.linspace(0, np.pi, int(1.2 * SR))) * .7, filt(noise(int(1.2 * SR), 23), 700) * np.sin(np.linspace(0, np.pi, int(1.2 * SR))), at(chord((60, 67, 74), .1, d=1.6, v=.3), .5)), .4),
        click=lambda: bell(hz(84), .12, .4), hover=lambda: bell(hz(91), .07, .16), nope=lambda: mix(pluck(hz(48), .2, .5), at(pluck(hz(45), .25, .5), .09)), step_a=lambda: filt(noise(int(.09 * SR), 31), (180, 1300), 'band') * env(int(.09 * SR), .002, curve=7), step_b=lambda: filt(noise(int(.09 * SR), 32), (150, 1100), 'band') * env(int(.09 * SR), .002, curve=7), star_a=lambda: crunch(33, .13), star_b=lambda: crunch(34, .13),
        jump=lambda: whoosh(.2, 350, 800, 35) * .6, updraft=lambda: mix(whoosh(1.3, 250, 2200, 36, .7), at(chord((60, 67, 72, 79), .1, d=1.0, v=.18), .1)), gate=lambda: verb(mix(filt(noise(int(2.2 * SR), 37), (60, 420), 'band') * np.sin(np.linspace(0, np.pi, int(2.2 * SR))) * 1.4, at(chord((53, 60, 65, 69, 72, 77), .16, d=2.6, v=.4), .8)), .45), medal=lambda: verb(chord((77, 81, 84, 81, 89), .09, d=1.4, v=.4), .35, IRS), dropped=lambda: bell(hz(77), .3, .3),
        tide=lambda: filt(noise(int(9 * SR), 41), 900) * (.25 + .75 * np.sin(np.linspace(0, np.pi, 9 * SR)) ** 2) * 1.4, sea=lambda: loopify(filt(noise(int(9 * SR), 42), 500) * (.6 + .4 * np.sin(2 * np.pi * t_(9) / 8.65)), .35), wind=lambda: loopify(filt(noise(int(8 * SR), 43), (120, 520), 'band') * (.6 + .4 * np.sin(2 * np.pi * t_(8) / 7.65)), .35))
    for who, f, k, dur in (('moon', 330, (1, .35, .12, .05), .11), ('vellum', 147, (1, .7, .5, .3, .15), .09), ('tansy', 494, (1, .5, .3), .065), ('wick', 247, (1, .5, .25, .1), .1)):
        for i, r in enumerate((1, 1.122, .891, 1.26)): d[f'say_{who}_{i}'] = lambda f=f, k=k, dur=dur, i=i, r=r: talk(f * r, dur, k, i) * .6
    return d
LOOPS = {'vac', 'cyc', 'straw', 'swarm', 'sea', 'wind'}; LEVEL = dict(click=.35, hover=.2, step_a=.3, step_b=.3, star_a=.35, star_b=.35, grab=.5, spark=.45, ping=.35, swoop=.5, vac=.5, cyc=.55, straw=.55, swarm=.35, wind=.5, sea=.6, dropped=.4, nope=.5)
def job(name):
    fn = songs().get(name) or sfx()[name]; x = np.nan_to_num(fn()); mus = name.startswith('mus'); x = x / (np.abs(x).max() + 1e-9) * (LEVEL.get(name, .75) if not mus else .7)
    if mus: x = np.tanh(x * 1.1) * .8
    elif name not in LOOPS: k = min(len(x), 300); x[-k:] *= np.linspace(1, 0, k)
    w = tempfile.mktemp('.wav'); wavfile.write(w, SR, (np.clip(x, -1, 1) * 32767).astype(np.int16)); sub = 'Music' if mus else 'Sfx'; os.makedirs(f'{OUT}/{sub}', exist_ok=True)
    c = subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', w, *(['-c:a', 'libvorbis', '-q:a', '4'] if HAS else ['-c:a', 'vorbis', '-strict', '-2', '-ac', '2', '-q:a', '5']), f'{OUT}/{sub}/{name}.ogg'], capture_output=True, text=True); os.remove(w); return name, len(x) / SR, c.stderr[:200]
HAS = 'libvorbis' in subprocess.run(['ffmpeg', '-v', 'quiet', '-encoders'], capture_output=True, text=True).stdout
if __name__ == '__main__':
    names = list(songs()) + list(sfx())
    with ProcessPoolExecutor(12) as ex:
        for n, d, e in ex.map(job, names): print(f'{n}: {d:.1f}s {e}')
