"""The fourteen calibres. Each is one lathe profile lying along x, base first: how long the case is, how fat, where the nose
starts to narrow, how blunt it is. One vertex count fits all, so the GPU can draw any kind from the same mesh.

Writes shells.json. PileView turns it into a lookup texture for the pile and a mesh for anything in the air."""
import json, os
#        name               half length, case radius, mouth, nose radius, shoulder, shoulder radius   (mouth and shoulder: 0 = base, 1 = tip)
KINDS = [('Pip-Squeak',     1.12, .44, .60, .37, .82, .27), ('Tracer',        1.28, .38, .56, .33, .80, .21), ('Stinker',      1.05, .50, .52, .46, .80, .36), ('Woolly Bear',   1.10, .54, .55, .50, .84, .36), ('Whizz-Bang',   1.38, .39, .58, .32, .78, .20),
         ("Ship's Biscuit", 1.20, .46, .58, .43, .80, .30), ('Flying Fish',   1.40, .38, .50, .36, .76, .23), ("Pink 'Un",     1.12, .48, .62, .42, .84, .30), ('Dummy Round',   1.18, .44, .56, .40, .88, .32), ('Victory Round', 1.36, .40, .66, .44, .82, .30),
         ('Flying Pig',     1.18, .54, .50, .52, .78, .37), ('Ox-Heart',      1.14, .52, .54, .47, .80, .33), ('Coal Box',     1.24, .52, .60, .48, .82, .34), ('Last Word',     1.42, .44, .58, .38, .78, .24)]
def write(out):
    keys = ('name', 'half', 'r', 'mouth', 'nose', 'shoulder', 'neck'); os.makedirs(out, exist_ok=True)
    json.dump(dict(shells=[dict(zip(keys, k)) for k in KINDS]), open(os.path.join(out, 'shells.json'), 'w'), indent=0); print('SHELLS written')
if __name__ == '__main__': write(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'game', 'Assets', 'Resources'))
