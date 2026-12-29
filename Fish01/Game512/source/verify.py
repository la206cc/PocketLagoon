import bpy as B, numpy as np,json,struct
from pathlib import Path
P=Path(B.data.filepath).parent
result=[]
def glb(name):
    blob=(P/'GLB'/(name+'.glb')).read_bytes()
    n=struct.unpack_from('<I',blob,12)[0]
    data=json.loads(blob[20:20+n])
    def buf(i):
        b=data['bufferViews'][i];a=28+n+b.get('byteOffset',0)
        return blob[a:a+b['byteLength']]
    def accessor(i):
        a=data['accessors'][i]
        return np.frombuffer(buf(a['bufferView']),{5126:'f',5123:'H',5121:'B'}[a['componentType']]).reshape(a['count'],-1)
    assert all(len(data[k])==1 for k in ['meshes','materials','skins','animations','textures','images'])
    assert buf(data['images'][0]['bufferView'])==(P/'BaseColor'/(name+'_BC.png')).read_bytes()
    a=data['animations'][0]
    tim=[]
    for samp in a['samplers']:
        v=accessor(samp['output'])
        assert np.max(abs(v[0]-v[-1]))<.00001
        if np.max(abs(v[0]-v))>.001:
            t=accessor(samp['input']).ravel()
            tim.append([float(t.min()),float(t.max())])
    assert len(tim)>5
    pr=data['meshes'][0]['primitives'][0]
    weights=accessor(pr['attributes']['WEIGHTS_0'])
    assert np.allclose(weights.sum(1),1)
    J=accessor(pr['attributes']['JOINTS_0'])
    assert J.max()<len(data['skins'][0]['joints'])
    assert len(data['meshes'][0]['primitives'])==1
    assert struct.unpack_from('>II',buf(data['images'][0]['bufferView']),16)==(512,512)
    assert np.allclose(tim,[0,2])
    assert 'WEIGHTS_1' not in pr['attributes']
    assert 'TEXCOORD_0' in pr['attributes']
    return dict(engine_vertices=len(weights),max_influences=int((weights>0).sum(axis=1).max()),glb_bytes=len(blob),map_size=512,glb_triangles=data['accessors'][pr['indices']]['count']//3,joints=len(data['skins'][0]['joints']),animated_channels=len(tim),times=tim[0],loop=True)
for ob in sorted(B.context.scene.objects,key=lambda o:o.name):
    if ob.type!='MESH':continue
    m=ob.data;key=m.name.split(' ')[0]
    uv=np.empty(len(m.loops)*2,'f');m.uv_layers.active.uv.foreach_get('vector',uv)
    uv=uv.reshape(-1,2)
    m.calc_loop_triangles()
    tri=np.empty(len(m.loop_triangles)*3,'i');m.loop_triangles.foreach_get('loops',tri)
    a,b,c=uv[tri.reshape(-1,3)].transpose(1,0,2)
    d,e=b-a,c-a
    areas=.5*abs(d[:,0]*e[:,1]-d[:,1]*e[:,0])
    info=dict(name=ob.name,vertices=len(m.vertices),quads=sum(len(p.vertices)==4 for p in m.polygons),polys=len(m.polygons),uv_coverage=round(float(areas.sum()),4),degenerate_uv=int((areas<1e-11).sum()),uv_range=[float(uv.min()),float(uv.max())],**glb(key))
    assert info['glb_triangles']==len(m.loop_triangles)
    assert ob.active_material.node_tree.nodes.get('Image Texture').image.packed_file
    assert info['degenerate_uv']==0 and uv.min()>0 and uv.max()<1
    assert tuple(ob.active_material.node_tree.nodes.get('Image Texture').image.size)==(512,512)
    print(info);result.append(info)
(P/'review'/'stats.json').write_text(json.dumps(result,indent=2,ensure_ascii=False),'utf8')

