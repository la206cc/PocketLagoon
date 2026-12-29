"""Promote the mesh to a scene root only when the armature wrapper is static identity."""
from pathlib import Path
import struct,json
def promote(path):
    b=path.read_bytes()
    n=struct.unpack_from('<I',b,12)[0];j=json.loads(b[20:20+n])
    roots=j['scenes'][j['scene']]['nodes']
    mesh,=[i for i,o in enumerate(j['nodes']) if 'skin' in o]
    if mesh in roots:return
    parent,=[i for i in roots if mesh in j['nodes'][i].get('children',[])]
    wrapper=j['nodes'][parent]
    assert not set(wrapper).intersection(('translation','rotation','scale','matrix'))
    assert not any(c['target'].get('node')==parent for a in j['animations'] for c in a['channels'])
    wrapper['children'].remove(mesh);roots.append(mesh)
    text=json.dumps(j,ensure_ascii=False,separators=(',',':')).encode()
    text+=b' '*((-len(text))%4)
    path.write_bytes(struct.pack('<4sIII4s',b'glTF',2,len(b)+len(text)-n,len(text),b'JSON')+text+b[20+n:])
if __name__=='__main__':
    for p in (Path(__file__).resolve().parents[1]/'GLB').glob('*.glb'):promote(p)
