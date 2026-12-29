import bpy as B, sys,math
from pathlib import Path
from mathutils import Vector
P=Path(B.data.filepath).parent/'review'
sc=B.context.scene
sc.render.engine='BLENDER_WORKBENCH'
sc.render.film_transparent=False
sc.world.color=(.9,.924,.971)
s=sc.display.shading
s.color_type='TEXTURE';s.light='STUDIO';s.show_specular_highlight=True
s.studio_light='paint.sl';s.show_cavity=False;s.cavity_type='WORLD';s.curvature_ridge_factor=.75
sc.display.render_aa='8'
if 'wire' in sys.argv:
    sc.render.resolution_x=sc.render.resolution_y=3200
    s.color_type='OBJECT';s.show_cavity=False
    sc.frame_set(1)
    dep=B.context.evaluated_depsgraph_get()
    rigs=[o for o in sc.objects if o.type=='ARMATURE']
    for rig in rigs:
        rig.data.pose_position='REST'
        rig.rotation_euler.z=math.radians(-12 if 'Lantern' not in rig.name else -166)
    B.context.view_layer.update()
    for ob in list(sc.objects):
        if ob.type!='MESH':continue
        ob.color=(.45,.698,.774,1)
        cv=B.data.curves.new('Cage','CURVE')
        cv.dimensions='3D';cv.bevel_depth=.00265;cv.bevel_resolution=0
        edge=B.data.objects.new('Topology',cv);sc.collection.objects.link(edge)
        edge.matrix_world=ob.matrix_world;edge.color=(.008,.025,.059,1)
        for e in ob.data.edges:
            a,b=e.vertices
            poly=cv.splines.new('POLY');poly.points.add(1)
            poly.points[0].co=(*ob.data.vertices[a].co,1);poly.points[1].co=(*ob.data.vertices[b].co,1)
    sc.render.filepath=str(P/'Topology.png')
    B.ops.render.render(write_still=True)
else:
    sc.render.resolution_x=sc.render.resolution_y=1280
    sc.view_settings.exposure=.38
    sc.render.filepath=str(P/'frames'/'swim_')
    sc.render.image_settings.color_mode='RGB'
    B.ops.render.render(animation=True)

