import bpy as B
from pathlib import Path
P=Path(__file__).resolve().parents[1]
for key in ('53_SheerGown','P01_Jelly'):
 path=P/'Blend'/(key+'.blend');B.ops.wm.open_mainfile(filepath=str(path),load_ui=False,use_scripts=False)
 ob=next(o for o in B.context.scene.objects if o.type=='MESH' and o.parent and o.parent.type=='ARMATURE');mat=ob.data.materials[0];nt=mat.node_tree
 tn=next(n for n in nt.nodes if n.type=='TEX_IMAGE');tn.image=B.data.images.load(str(P/'BaseColor'/(key+'_BC.png')),check_existing=False);tn.image.pack()
 nt.links.new(tn.outputs['Alpha'],nt.nodes.get('Principled BSDF').inputs['Alpha'])
 try:mat.surface_render_method='BLENDED'
 except Exception:pass
 B.context.preferences.filepaths.save_version=0;B.ops.wm.save_as_mainfile(filepath=str(path),compress=True)
 print(key,'editable material updated')

