exec(compile((art/'shading.py').read_text(encoding='utf8'),str(art/'shading.py'),'exec'))
materials={}
def material(c):
    if c in materials:return materials[c]
    col=(*map(lin,c),1)
    mat=bpy.data.materials.new('#'+bytes(c).hex().upper())
    mat.diffuse_color=col;mat.roughness=.76
    materials[c]=mat;return mat
def save():
    nverts=0
    with (out/'atelier.boba').open('wb') as f:
        f.write(b'TEA2');f.write(struct.pack('<I',len(meshes)))
        for name,(v,n,faces,colors,k) in meshes.items():
            geom=bpy.data.meshes.new(name)
            geom.from_pydata(v,[],faces)
            geom.update()
            matkeys=list(dict.fromkeys(k));idx={c:i for i,c in enumerate(matkeys)}
            for c in matkeys:geom.materials.append(material(c))
            geom.polygons.foreach_set('material_index',[idx[c] for c in k])
            geom.polygons.foreach_set('use_smooth',[True]*len(k))
            geom.normals_split_custom_set_from_vertices(n)
            obj=bpy.data.objects.new(name,geom)
            bpy.context.collection.objects.link(obj)
            obj.location=poses[name][0];obj.rotation_euler[2]=poses[name][1]
            if name in ['aqua','awning','lamps','plants','wing','fence','wingtray','tree','sakura','garden','bench','parasol','locked','bubble','mark','target','shade','arrow','flower','spark','coast','islet']:
                obj.location=(18+(list(meshes).index(name)%5)*4,11+(list(meshes).index(name)//5)*6,0)
            if name=='islet':obj.location=(20,0,0)
            if name=='coast':obj.location=(0,0,0)
            f.write(struct.pack('<B',len(name)));f.write(name.encode())
            f.write(struct.pack('<II',len(v),len(faces)))
            for a,b,c in zip(v,n,ao(name,v,faces,n,colors)):f.write(struct.pack('<ffffffBBBB',*a,*b,*c,255))
            for t in faces:f.write(struct.pack('<III',*t))
            nverts+=len(v)
    print(len(meshes),'models',nverts,'vertices')
save()
bpy.ops.object.light_add(type='SUN',location=(0,-2,10),rotation=(.44,-.46,-.25))
bpy.context.object.data.energy=2.15
bpy.ops.object.light_add(type='AREA',location=(0,0,11));bpy.context.object.data.energy=1420;bpy.context.object.data.size=9
bpy.ops.object.camera_add(location=(0,-13,16),rotation=(.72,0,0));cam=bpy.context.object
cam.data.type='ORTHO';cam.data.ortho_scale=21;bpy.context.scene.camera=cam
scene=bpy.context.scene;scene.world=bpy.data.worlds.new('Apricot Sky');scene.world.color=(.6,.74,.8)
scene.view_settings.view_transform='Standard'
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        a.spaces.active.shading.color_type='MATERIAL';a.spaces.active.overlay.show_overlays=False
        a.spaces.active.region_3d.view_distance=16
exec(compile((art/'workshop.py').read_text(encoding='utf8'),str(art/'workshop.py'),'exec'))
