"""Publish edits from the master Blender library to the Godot TEA2 runtime file.

blender --background SourceArt/BobaBuds.blend --python-exit-code 1 --python SourceArt/publish.py -- --only tea0 tea1
Works on local mesh coordinates, corner normals and viewport diffuse colors.
Unselected and unedited records are preserved bit for bit. Use --rebuild to force rebaking. The .blend is never changed.
"""
import sys, struct, math, argparse, bpy, os
from pathlib import Path

art = Path(__file__).resolve().parent
exec(compile((art/'shading.py').read_text(encoding='utf8'),str(art/'shading.py'),'exec'))
exec(compile((art/'mesh_stamp.py').read_text(encoding='utf8'),str(art/'mesh_stamp.py'),'exec'))
base = art.parent/'Game'/'Art'/'atelier.boba'
parser = argparse.ArgumentParser()
parser.add_argument('--only',nargs='+',help='Names of library objects to export')
parser.add_argument('--rebuild',action='store_true',help='Rebuild even unchanged original meshes')
parser.add_argument('--out',type=Path,default=base)
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else [])
library = bpy.data.collections['99 · 原始网格 / Mesh library']
def srgb(a):
    a=min(max(a,0),1)
    return round(255*(12.92*a if a<=.0031308 else 1.055*a**(1/2.4)-.055))
def generate(name):
    obj=library.objects.get(name)
    if not obj or obj.type!='MESH':
        raise ValueError('Missing library mesh: '+name)
    mesh=obj.data
    if not mesh.polygons:
        raise ValueError('No faces: '+name)
    mesh.calc_loop_triangles()
    palette=[tuple(srgb(c) for c in mat.diffuse_color[:3]) if mat else (255,255,255) for mat in mesh.materials]
    coords=[tuple(v.co) for v in mesh.vertices]
    normals=[tuple(row.vector) for row in mesh.corner_normals]
    loops=[v.vertex_index for v in mesh.loops]
    vi={};points=[];colors=[];ns=[];faces=[]
    for tri in mesh.loop_triangles:
        tint=palette[tri.material_index] if tri.material_index<len(palette) else (255,255,255)
        face=[]
        for l in tri.loops:
            index=loops[l]
            normal=normals[l] if normals else tuple(tri.normal)
            key=(index,normal,tint)
            if key not in vi:
                if any(not math.isfinite(f) for f in (*coords[index],*normal)):raise ValueError('Invalid position: '+name)
                vi[key]=len(points)
                points.append(coords[index]);ns.append(normal);colors.append(tint)
            face.append(vi[key])
        faces.append(face)
    result=bytearray(struct.pack('<II',len(points),len(faces)))
    for point,normal,tint in zip(points,ns,ao(name,points,faces,ns,colors)):
        result.extend(struct.pack('<ffffffBBBB',*point,*normal,*tint,255))
    for face in faces:result.extend(struct.pack('<III',*face))
    return result
original=base.read_bytes()
if original[:4]!=b'TEA2':raise ValueError('Wrong input format')
count,=struct.unpack_from('<I',original,4)
start=8;records=[]
for _ in range(count):
    end=start+1+original[start]
    name=original[start+1:end].decode('utf8')
    v,tri=struct.unpack_from('<II',original,end)
    length=8+28*v+12*tri
    records.append((name,start,end,length))
    start=end+length
if start!=len(original):raise ValueError('Damaged template')
selected=set(args.only or (rec[0] for rec in records))
missing=selected.difference(name for name,_,_,_ in records)
if missing:raise KeyError(sorted(missing))
target=args.out.resolve()
if target.suffix.lower()!='.boba' or target==Path(bpy.data.filepath).resolve():raise ValueError('Target must be a .boba file')
target.parent.mkdir(parents=True,exist_ok=True)
temp=target.with_suffix('.boba.'+str(os.getpid())+'.tmp')
rebuilt = 0
with temp.open('xb') as packed:
    packed.write(original[:8])
    for name,start,end,length in records:
        packed.write(original[start:end])
        record = original[end:end+length]
        if name in selected:
            mesh = library.objects[name].data
            if args.rebuild or mesh.get('_boba_stamp') != mesh_stamp(mesh, record):
                record = generate(name)
                rebuilt += 1
        packed.write(record)
os.replace(temp,target)
print('Published',len(selected),'of',count,'mesh records to',target,'(rebuilt',rebuilt,')')
