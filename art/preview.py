"""Quick look at a model, lit roughly like the game."""
import bpy, math
from mathutils import Vector
def shot(name, path, res=360):
    sc = bpy.context.scene; m = bpy.data.materials['Paint']; m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    a = nt.nodes.new('ShaderNodeVertexColor'); a.layer_name = 'Col'; b = nt.nodes.new('ShaderNodeBsdfDiffuse'); e = nt.nodes.new('ShaderNodeEmission'); mx = nt.nodes.new('ShaderNodeMixShader'); o = nt.nodes.new('ShaderNodeOutputMaterial')
    nt.links.new(a.outputs['Color'], b.inputs['Color']); nt.links.new(a.outputs['Color'], e.inputs['Color']); e.inputs['Strength'].default_value = 1.6; nt.links.new(a.outputs['Alpha'], mx.inputs['Fac']); nt.links.new(b.outputs[0], mx.inputs[1]); nt.links.new(e.outputs[0], mx.inputs[2]); nt.links.new(mx.outputs[0], o.inputs['Surface'])
    lo = Vector((1e9,) * 3); hi = -lo
    for ob in bpy.data.objects:
        if ob.type == 'MESH':
            for v in ob.data.vertices: p = ob.matrix_world @ v.co; lo = Vector(map(min, lo, p)); hi = Vector(map(max, hi, p))
    c = (lo + hi) / 2; r = (hi - lo).length / 2; cam = bpy.data.objects.new('c', bpy.data.cameras.new('c')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 60
    d = Vector((.75, 1.0, .7) if name.startswith('tool') else (.55, -1, .45)).normalized(); cam.location = c + d * r * 3.7; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); cam.data.clip_end = 1000
    for rot, col, en in (((50, 0, 35), (1, .88, .72), 3.2), ((60, 0, -120), (.45, .55, 1), 2.0)):
        l = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); l.data.energy = en; l.data.color = col; l.rotation_euler = [math.radians(q) for q in rot]; sc.collection.objects.link(l)
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.09, .1, .2, 1); w.node_tree.nodes['Background'].inputs[1].default_value = 1.2
    sc.render.engine = 'BLENDER_EEVEE'; sc.render.resolution_x = sc.render.resolution_y = res; sc.view_settings.view_transform = 'Standard'; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
