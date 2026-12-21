"""Small modelling kit for Angelo (https://angelo.studio), headless.

Everything is vertex painted: RGB is the colour, alpha is how much the surface glows.
Author with -Y as the front and +Z up; that arrives in Unity as +Z front and +Y up.
"""
import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix, Euler, noise
from mathutils.bvhtree import BVHTree

def rgb(h):
    c = [((h >> s) & 255) / 255 for s in (16, 8, 0)]
    return [(x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4) for x in c]

P = dict(navy=0x1F2A3A, ink=0x15151B, black=0x0E0D12, cream=0xEFE2C2, white=0xFBF6E6, coral=0xC9302C, red=0xA8161C, blood=0xB3060F, gore=0x7D0A12, meat=0xC8474A, fat=0xF0CDA0, teal=0x2F6B66, deep=0x20484A, mustard=0xD79A28,
         wood=0x7A5236, wood2=0x4E3326, wood3=0x9A6C42, brass=0xD8A03A, iron=0x3B3F4A, iron2=0x24262E, steel=0x7C8490, rope=0xB89B66, pink=0xE59A92, sky=0x8FB3C6,
         stone=0xA8A292, stone2=0x6E6A62, sand=0xB89B70, bone=0xE8DCBD, green=0x5C6B3C, moss=0x3E4A2E, lamp=0xFFD27A, glow=0xFFF0B8, rust=0x9A4623,
         skin=0xDDA27E, skin2=0xB98B78, grey=0x9AA79A, grey2=0x7E8F86, plum=0x5A2E4A, lilac=0x9A86B8, leather=0x5E3A26, canvas=0xA08C62)
# Hard-edged on purpose: the game shades in flat steps, so every model is a few big planes.
def LOW(n): return max(5, min(12, int(n * .62)))

def T(loc=(0, 0, 0), rot=(0, 0, 0), sc=(1, 1, 1)):
    return Matrix.Translation(loc) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4() @ Matrix.Diagonal((*sc, 1))

class Part:
    """One object. `at` is its pivot."""
    def __init__(s, name, at=(0, 0, 0)):
        s.name, s.at, s.bm = name, Vector(at), bmesh.new(); s.col = s.bm.loops.layers.float_color.new('Col')
    def _merge(s, b, m, c, e, vary=0):
        c = rgb(P[c] if isinstance(c, str) else c); lay = b.loops.layers.float_color.get('Col') or b.loops.layers.float_color.new('Col')
        b.transform(m)
        if m.determinant() < 0: bmesh.ops.reverse_faces(b, faces=b.faces[:])
        for f in b.faces:
            v = 1 + random.uniform(-vary, vary)
            for l in f.loops: l[lay] = (c[0] * v, c[1] * v, c[2] * v, e)
        me = bpy.data.meshes.new('t'); b.to_mesh(me); b.free(); s.bm.from_mesh(me); bpy.data.meshes.remove(me); return s
    def box(s, size, loc=(0, 0, 0), rot=(0, 0, 0), c='wood', bev=.02, e=0, taper=1, vary=0):
        b = bmesh.new(); bmesh.ops.create_cube(b, size=1)
        for v in b.verts:
            k = taper if v.co.z > 0 else 1; v.co = Vector((v.co.x * size[0] * k, v.co.y * size[1] * k, v.co.z * size[2]))
        bev = min(bev, min(size) * .45)
        if bev > 0: bmesh.ops.bevel(b, geom=b.edges[:], offset=bev, segments=1, profile=.6, affect='EDGES')
        return s._merge(b, T(loc, rot), c, e, vary)
    def cyl(s, r, h, loc=(0, 0, 0), rot=(0, 0, 0), c='wood', r2=None, seg=14, bev=0, e=0, sc=(1, 1, 1)):
        b = bmesh.new(); bmesh.ops.create_cone(b, cap_ends=True, segments=LOW(seg), radius1=r, radius2=r if r2 is None else r2, depth=h)
        if bev: bmesh.ops.bevel(b, geom=[x for x in b.edges if abs(x.verts[0].co.z - x.verts[1].co.z) < 1e-5], offset=bev, segments=1, profile=.6, affect='EDGES')
        return s._merge(b, T(loc, rot, sc), c, e)
    def ball(s, r, loc=(0, 0, 0), sc=(1, 1, 1), rot=(0, 0, 0), c='cream', sub=2, e=0, rough=0):
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=min(sub, 2), radius=r)
        if rough:
            for v in b.verts: v.co *= 1 + rough * noise.noise(v.co * 1.7 / r + Vector(loc))
        return s._merge(b, T(loc, rot, sc), c, e)
    def lathe(s, prof, loc=(0, 0, 0), rot=(0, 0, 0), c='cream', seg=18, e=0, sc=(1, 1, 1), arc=360):
        seg = LOW(seg) if arc == 360 else seg; b = bmesh.new(); rings = []; n = seg if arc == 360 else seg + 1
        for r, z in prof:
            rings.append([b.verts.new((max(r, 1e-4) * math.cos(math.radians(arc) * i / seg), max(r, 1e-4) * math.sin(math.radians(arc) * i / seg), z)) for i in range(n)])
        for a, d in zip(rings, rings[1:]):
            for i in range(seg): b.faces.new((a[i], a[(i + 1) % n], d[(i + 1) % n], d[i]))
        bmesh.ops.remove_doubles(b, verts=b.verts[:], dist=5e-4); bmesh.ops.dissolve_degenerate(b, edges=b.edges[:], dist=1e-5)
        return s._merge(b, T(loc, rot, sc), c, e)
    def tube(s, pts, r, c='brass', seg=8, e=0, closed=False, loc=(0, 0, 0), rot=(0, 0, 0), sc=(1, 1, 1)):
        seg = max(4, min(6, seg)); b = bmesh.new(); pts = [Vector(p) for p in pts]; rings = []; n = len(pts); up = Vector((0, 0, 1)); prev = None
        for i, p in enumerate(pts):
            a = pts[(i - 1) % n] if closed or i > 0 else p; d = pts[(i + 1) % n] if closed or i < n - 1 else p; t = (d - a).normalized()
            if prev is None: u = t.cross(up); u = t.cross(Vector((1, 0, 0))) if u.length < .1 else u
            else: u = prev - t * prev.dot(t)
            u.normalize(); prev = u; w = t.cross(u); rr = r(i / max(1, n - 1)) if callable(r) else r
            rings.append([b.verts.new(p + (u * math.cos(2 * math.pi * k / seg) + w * math.sin(2 * math.pi * k / seg)) * rr) for k in range(seg)])
        for i in range(n if closed else n - 1):
            a, d = rings[i], rings[(i + 1) % n]
            for k in range(seg): b.faces.new((a[k], a[(k + 1) % seg], d[(k + 1) % seg], d[k]))
        if not closed: b.faces.new(list(reversed(rings[0]))); b.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(b, faces=b.faces[:]); return s._merge(b, T(loc, rot, sc), c, e)
    def torus(s, R, r, loc=(0, 0, 0), rot=(0, 0, 0), c='brass', seg=20, ring=8, e=0, sc=(1, 1, 1), arc=360):
        seg = LOW(seg) if arc == 360 else seg; n = seg if arc == 360 else seg + 1
        return s.tube([(R * math.cos(math.radians(arc) * i / seg), R * math.sin(math.radians(arc) * i / seg), 0) for i in range(n)], r, c, ring, e, arc == 360, loc, rot, sc)
    def prism(s, poly, depth, loc=(0, 0, 0), rot=(0, 0, 0), c='wood', bev=0, e=0, sc=(1, 1, 1)):
        """poly is drawn in X,Z as seen from the front and extruded along Y."""
        b = bmesh.new(); f = [b.verts.new((x, -depth / 2, z)) for x, z in poly]; k = [b.verts.new((x, depth / 2, z)) for x, z in poly]; n = len(poly)
        b.faces.new(f); b.faces.new(list(reversed(k)))
        for i in range(n): b.faces.new((f[(i + 1) % n], f[i], k[i], k[(i + 1) % n]))
        bmesh.ops.recalc_face_normals(b, faces=b.faces[:])
        if bev: bmesh.ops.bevel(b, geom=b.edges[:], offset=bev, segments=1, profile=.6, affect='EDGES')
        bmesh.ops.triangulate(b, faces=[q for q in b.faces if len(q.verts) > 4]); return s._merge(b, T(loc, rot, sc), c, e)
    def sheet(s, fn, nu, nv, c='cream', thick=.01, e=0, loc=(0, 0, 0), rot=(0, 0, 0), stripe=None):
        """A cloth-like surface: fn(u,v) -> (x,y,z)."""
        b = bmesh.new(); g = [[b.verts.new(fn(i / nu, j / nv)) for j in range(nv + 1)] for i in range(nu + 1)]
        lay = b.loops.layers.float_color.new('Col'); marks = {}
        for i in range(nu):
            for j in range(nv):
                f = b.faces.new((g[i][j], g[i + 1][j], g[i + 1][j + 1], g[i][j + 1])); marks[f] = (i, j)
        m = T(loc, rot); b.transform(m); c1 = rgb(P[c] if isinstance(c, str) else c); c2 = rgb(P[stripe[0]]) if stripe else c1
        for f, (i, j) in marks.items():
            q = c2 if stripe and ((i if stripe[2] == 'u' else j) // stripe[1]) % 2 else c1
            for l in f.loops: l[lay] = (*q, e)
        if thick:
            r = bmesh.ops.solidify(b, geom=b.faces[:], thickness=thick)
        me = bpy.data.meshes.new('t'); b.to_mesh(me); b.free(); s.bm.from_mesh(me); bpy.data.meshes.remove(me); return s

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def finish(name, parts, out, ao=.16, rays=18, smooth=16):
    """Bakes soft occlusion into the paint, builds the hierarchy, exports an FBX and keeps the .blend scene."""
    random.seed(name); root = bpy.data.objects.new(name, None); bpy.context.collection.objects.link(root); objs = [root]
    whole = bmesh.new()
    for p in parts:
        me = bpy.data.meshes.new('t'); p.bm.to_mesh(me); whole.from_mesh(me); bpy.data.meshes.remove(me)
    tree = BVHTree.FromBMesh(whole); size = max((max(v.co[i] for v in whole.verts) - min(v.co[i] for v in whole.verts)) for i in range(3)); whole.free()
    dirs = []
    for i in range(rays):
        z = 1 - (i + .5) / rays; a = i * 2.399963; r = math.sqrt(1 - z * z); dirs.append(Vector((r * math.cos(a), r * math.sin(a), z)))
    reach = min(size * .35, 2.5)
    tris = 0
    for p in parts:
        bm = p.bm; lay = bm.loops.layers.float_color['Col']; bm.normal_update()
        if ao:
            cache = {}
            for f in bm.faces:
                q = f.normal.to_track_quat('Z', 'Y'); mid = f.calc_center_median()
                for l in f.loops:
                    key = (l.vert.index, round(f.normal.x, 1), round(f.normal.y, 1), round(f.normal.z, 1)); k = cache.get(key)
                    if k is None:
                        o = l.vert.co.lerp(mid, .12) + f.normal * (size * .003 + .001); hit = 0
                        for d in dirs:
                            h = tree.ray_cast(o, q @ d, reach)
                            if h[0] is not None: hit += 1 - h[3] / reach
                        k = 1 - ao * min(1, hit / rays * 1.5); cache[key] = k
                    c = l[lay]; g = c[3]; kk = k + (1 - k) * g; l[lay] = (c[0] * kk, c[1] * kk, c[2] * kk, c[3])
        for e in bm.edges: e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0) < math.radians(smooth)
        for f in bm.faces: f.smooth = True
        bmesh.ops.triangulate(bm, faces=bm.faces[:]); tris += len(bm.faces)
        bm.transform(Matrix.Translation(-p.at)); me = bpy.data.meshes.new(p.name); bm.to_mesh(me); bm.free()
        ob = bpy.data.objects.new(p.name, me); bpy.context.collection.objects.link(ob); ob.location = p.at; ob.parent = root; objs.append(ob)
        m = bpy.data.materials.get('Paint') or bpy.data.materials.new('Paint'); me.materials.append(m)
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    os.makedirs(out, exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'EMPTY', 'MESH'}, axis_forward='-Z', axis_up='Y', bake_space_transform=True,
                             apply_scale_options='FBX_SCALE_ALL', colors_type='SRGB', mesh_smooth_type='OFF', add_leaf_bones=False, bake_anim=False)
    print(f'MODEL {name}: {tris} tris, {len(parts)} parts, {size:.2f} m')
    return root

def shell(p, loc, rot=(0, 0, 0), s=.1, body='brass', nose='rust', seg=10):
    """One live round, standing on its base before rot: rim, case, mouth, driving band, nose. Same proportions as the ones in the pile."""
    m = T(loc, rot); at = lambda z: tuple(m @ Vector((0, 0, z * s)))
    p.cyl(.49 * s, .13 * s, at(.065), rot, 'brass', seg=seg); p.cyl(.44 * s, 1.24 * s, at(.75), rot, body, seg=seg); p.cyl(.465 * s, .07 * s, at(1.36), rot, 'brass', seg=seg); p.cyl(.40 * s, .16 * s, at(1.48), rot, 'brass', seg=seg)
    p.lathe([(.37 * s, 0), (.35 * s, .18 * s), (.25 * s, .46 * s), (0, .78 * s)], at(1.54), rot, nose, seg=seg)
