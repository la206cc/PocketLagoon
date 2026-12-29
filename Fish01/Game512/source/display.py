import bpy as B
from pathlib import Path
P=Path(B.data.filepath).parent
B.context.preferences.filepaths.save_version=0
sc=B.context.scene
for screen in B.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':
            sp=area.spaces.active
            sp.shading.type='SOLID';sp.shading.light='STUDIO'
            if 'paint.sl' in {light.name for light in B.context.preferences.studio_lights}:
                try:sp.shading.studio_light='paint.sl'
                except TypeError:pass
            sp.shading.color_type='TEXTURE'
            sp.shading.background_type='VIEWPORT'
            sp.shading.background_color=(.165,.197,.257)
            sp.shading.show_cavity=False
            sp.overlay.show_extras=False
            sp.overlay.show_text=True
            if screen.name=='Layout': print('Layout',sp.shading.studio_light)
        elif area.type=='OUTLINER' and area.spaces.active.display_mode=='VIEW_LAYER':
            area.spaces.active.show_restrict_column_hide=True
sc.render.filepath='//review/school.png'
for im in B.data.images:
    if im.packed_file: im.filepath='//BaseColor/'+im.name
B.context.view_layer.objects.active=B.data.objects['01_Tangerine · 蜜橙']
B.ops.wm.save_as_mainfile(filepath=str(P/'Fish01_Game512.blend'),compress=True)

