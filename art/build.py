"""Run inside Angelo:  Angelo --background --factory-startup --python art/build.py -- [--only name,name] [--shard i/n] [--sheet out.png]"""
import sys, os, traceback
here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here)
import bpy, kit, tools, folk, places, stars
argv = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
def opt(n): return argv[argv.index(n) + 1] if n in argv else None
out = os.path.join(here, '..', 'game', 'Assets', 'Art', 'Models'); everything = {**tools.ALL, **folk.ALL, **places.ALL}; names = list(everything)
if opt('--only'): names = opt('--only').split(',')
if opt('--shard'): i, n = map(int, opt('--shard').split('/')); names = names[i::n]
if opt('--shard') in (None,) or opt('--shard').startswith('0/'): stars.write(os.path.join(here, '..', 'game', 'Assets', 'Resources'))
sheet = opt('--sheet'); fails = 0
for n in names:
    try:
        kit.reset(); kit.random.seed(n); root = kit.finish(n, everything[n](), out)
        os.makedirs(os.path.join(here, 'blend'), exist_ok=True)
        if sheet: 
            import preview; preview.shot(n, os.path.join(sheet, n + '.png'))
    except Exception: fails += 1; print('FAILED', n); traceback.print_exc()
print('DONE', len(names), 'fails', fails)
