from pathlib import Path
import bpy as B
P=Path(__file__).resolve().parents[1]
for path in sorted((P/'GLB').glob('*.glb')):
    B.ops.wm.read_factory_settings(use_empty=True)
    B.context.scene.render.fps=24
    B.ops.import_scene.gltf(filepath=str(path))
    ob,=[o for o in B.context.scene.objects if o.type=='MESH' and o.find_armature()]
    rig,=[o for o in B.context.scene.objects if o.type=='ARMATURE']
    assert ob.find_armature()==rig
    def sample(f):
        B.context.scene.frame_set(f)
        m=ob.evaluated_get(B.context.evaluated_depsgraph_get()).data
        return [v.co.copy() for v in m.vertices]
    aa,bb,cc=map(sample,[0,6,48])
    delta=max((a-b).length for a,b in zip(aa,bb))
    err=max((a-b).length for a,b in zip(aa,cc))
    print('Import',path.stem,round(delta,4),round(err,7))
    assert delta>.04 and err<.0001



