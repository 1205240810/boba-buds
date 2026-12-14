# Arrange an editable, animated studio scene alongside the source meshes.
# All copies are linked to the unique art library, so a material edit updates every shop.
scene=bpy.context.scene
scene.name='Boba Buds | 海风合伙人'
assets=bpy.data.collections.new('99 · 原始网格 / Mesh library')
scene.collection.children.link(assets)
library={}
for tag in meshes:
    obj=bpy.data.objects[tag]
    library[tag]=obj
    for col in list(obj.users_collection):col.objects.unlink(obj)
    assets.objects.link(obj)
    obj.location=(0,0,0);obj.rotation_euler=(0,0,0)
assets.hide_render=True;assets.hide_viewport=True
def folder(name):
    col=bpy.data.collections.new(name)
    scene.collection.children.link(col)
    return col
def newobject(name,data,p=(0,0,0),parent=None):
    item=bpy.data.objects.new(name,data)
    collection.objects.link(item);item.location=p
    if parent:item.parent=parent
    if not data:item.empty_display_type='PLAIN_AXES';item.empty_display_size=.18
    return item
def copy(tag,p=(0,0,0),scale=1,angle=0,parent=None):
    obj=newobject('· '+tag,library[tag].data,p,parent)
    obj.rotation_euler[2]=angle
    obj.scale=scale if type(scale)==tuple else (scale,)*3
    return obj
def animate(obj,path,idx,frames,values):
    for frame,value in zip(frames,values):
        getattr(obj,path)[idx]=value
        obj.keyframe_insert(data_path=path,index=idx,frame=frame)
def performer(k,x,y,az=0,scale=1,wave=False,carry=False):
    root=newobject(['橘团','桃桃','薄荷','芝麻'][k]+' | actor',None,(x,y,.036))
    root.rotation_euler[2]=az;root.scale=(scale,)*3
    key=str(k)
    body=copy('crew'+key,parent=root)
    seq=[1,16,31,46,61,76,91,106,121]
    animate(body,'location',2,seq,[.019,.053,.019,.053,.019,.053,.019,.053,.019])
    head=copy('face'+key,(0,0,.825),parent=body)
    animate(head,'rotation_euler',1,seq,[0,.081,0,-.079,0,.072,0,-.081,0])
    copy('cap'+key,(0,0,.597),parent=head)
    copy('catmouth'+key,(0,-.478,.089),parent=head)
    if k==1:
        ears=copy('ears1',(0,0,.515),parent=head)
        animate(ears,'rotation_euler',0,seq,[0,-.115,0,.091,0,-.121,0,.091,0])
    if k!=2:
        tail=copy('tail'+key,(0,.13,.38),parent=body)
        animate(tail,'rotation_euler',2,seq,[0,.71,0,-.68,0,.71,0,-.68,0])
    for sg in (-1,1):
        look=copy('stafflook'+key+('a' if sg<0 else 'b'),(.183*sg,-.444,.214),parent=head)
        animate(look,'scale',2,[1,31+k*10,34+k*10,37+k*10,121],[1,1,.044,1,1])
        copy('shoe',(.166*sg,-.033,.129),parent=root)
        copy('leg',(.163*sg,0,.266),parent=body)
        arm=copy('arm',(.322*sg,-.057,.603),parent=body)
        copy('paw',(0,0,-.224),parent=arm)
        if carry:arm.rotation_euler=(-1.476,-sg*.269,0)
        elif wave and sg==1:
            arm.rotation_euler[0]=-.481
            animate(arm,'rotation_euler',1,seq,[-1.67,-2.32,-1.67,-2.32,-1.67,-2.32,-1.67,-2.32,-1.67])
        else:arm.rotation_euler[1]=-sg*.146
    if carry:copy('tea'+key,(0,-.521,.314),.791,parent=body)
    return root
def camera(name,aim,distance,pitch,yaw,extent):
    data=bpy.data.cameras.new(name);data.type='ORTHO';data.ortho_scale=extent
    eye=Vector(aim)+Vector((sin(yaw)*cos(pitch),-cos(yaw)*cos(pitch),sin(pitch)))*distance
    obj=newobject(name,data,eye)
    obj.rotation_euler=(Vector(aim)-eye).to_track_quat('-Z','Y').to_euler()
    return obj
collection=folder('00 · 门面 / Introduction')
copy('islet');copy('storefront')
copy('tree',(-5.11,.456,0),1.483);copy('sakura',(5.351,1.36,0),1.44)
copy('pier',(0,-7,-.097),1.19)
for j in [-1,1]:
    copy('garden',(j*5.321,-1.347,.044),1.431)
    copy('garden',(j*5.283,-2.489,.027),1.486)
for i,k in enumerate([3,0,1,2]):performer(k,(i-1.5)*1.706,-4.41,.58-.196*i,1.302,i%2==0,i%2==1)
copy('palmtree',(-5.656,-1.859,0))
copy('van',(-7.872,-4.171,-.166),1.12,.251)
copy('pier',(-8.009,-4.069,-.219),1.05)
copy('boat',(7.358,-5.981,-.595),.864,.918)
copy('lighthouse',(-7.718,4.618,-.127),.947)
copy('sandbank',(-7.66,4.61,-.689),.98)
scene.camera=camera('主镜头 · 门面',(0,-.661,2.431),30,.48,.327,18.842)
for zone,(cx,cy,h,d) in enumerate([(-13.01,17.4,6.95,2.73),(11.013,17.413,7.8,3.16),(-13.626,38.456,8.52,3.62),(11.018,38.446,9.18,3.98)]):
    collection=folder(['01 · 花信街角','02 · 柠檬港湾','03 · 云雀车站','04 · 流萤灯市'][zone])
    def put(tag,x=0,y=0,z=0,s=1,a=0):return copy(tag,(x+cx,y+cy,z),s,a)
    for name in ('deck','tile','counter'):put(name+str(zone))
    for j in [-1,1]:
        put('rail'+str(zone),j*(h+.626))
        put('garden',j*(h+1.212),-2.826,.021,1.436)
        put(['sakura','palmtree','clocktower','pagoda'][zone],j*(h+2.125),2.732,-.467,1.146,j*.137)
    for k in range(6):put('jar'+str(k) if zone or k<4 else 'locked',(k-2.5)*(h-.903)/2.5,d+.95,.912)
    for k,name in enumerate(['cash','stockrack','tray','serve']):put(name,(k-1.5)*h*.52,-d-.84,.818)
    if zone==0:put('twinstand',0,.12)
    for sg in (-1,1):
        vx=[.91,2.34,3.35,3.72][zone]*sg
        vy=.12 if zone==0 else ([0,0,.38,.82][zone]*-sg)
        if zone:put('mixerstand',vx,vy)
        put('motor',vx,vy,.911)
        for j in [-1,1]:put('canister',vx+j*.275,vy-.127,1.366)
    if zone==2:
        put('belt')
        for j in range(11):put('roller',0,.97-.197*j,.818)
        put('track',0,6.981,-.382);put('locomotive',.412,6.987,-.122)
    if zone:
        put(['','ice','sleeve','press'][zone],-h-.45,.73,0,1,.29);put('pickup',h+.45,.73,0,1,-.27)
    for k in range(4):performer(k,cx+(k-1.5)*2.741,cy-d+.533,-.124,.974,k==1,k==2)
    for j in range(-1,2):put('pier',j*5.867,-d-3.749,-.249)
    camera('店铺相机 '+str(zone+1),(cx,cy,.935),33,.822,.052,(h+2.551)*2.12)
collection=folder('05 · 模型陈列室 / Props')
for i,n in enumerate(['float','van','boat','lighthouse','clocktower','train' if 'train' in meshes else 'locomotive','carriage','pavilion','pagoda','themePeach','speaker','themeMint','luggage','themeSky','picnic','palmtree','letterbox','press','breaker','award','dj','sleeve','ice','schoolhat']):
    copy(n,(31+6.773*(i%4),1.77+6.543*(i//4),0))
collection=folder('06 · 饮料菜单 / Recipes')
for i in range(20):copy('tea'+str(i),(27.899+i*1.233,-4.31,.04),1.475)
collection=folder('07 · 海风 / Sea')
copy('wavelet',(0,18,-.785),(115,539,2.77))
collection=folder('08 · 海风商街 / Supply market')
copy('plaza',(-36,0,0))
for x,name in zip([-6.72,-2.4,2.18,6.5],['fruitshop','receiving','pricehouse','teagate']):
    copy(name,(-36+x,3.86,.02))
for i,name in enumerate(['carpenter','engineer','postpier','branchdesk','clubdesk']):
    copy(name,(-36+(i-2)*3.55,-3.35,.02))
for k in range(6):copy('cargo'+str(k),(-38.8+k*.942,2.431,.27))
for k in range(4):
    performer(k,-36+(k-1.5)*1.385,.25,.122,.967,k==0,k==3)
    copy('relic'+str(k),(-37.8+k*1.157,-2.13,.066))
collection=folder('09 · 街坊共建 / District projects')
for i,tag in enumerate(('fruitcart','lockers','postoffice','icebarge','pinwheel','beacon','expresscart','minitrain','brazier','lampgate','firetower','tealodge')):
    a,b=-42+(i%6)*2.476,9+(i//6)*3.342
    copy(tag,(a,b,0))
    if tag=='pinwheel':
        rotor=copy('blades',(a,b-.34,1.685))
        animate(rotor,'rotation_euler',1,[1,60,120],[0,pi,2*pi])
camera('商街相机',(-36,0,.63),31,.793,0,22.01)
collection=folder('10 · 街角合奏 / Street sessions')
for j in range(4):
    for k in range(4):
        w=-63+(k-1.5)*4.42; y=15*j-20
        copy('lane',(w,y,0))
        copy('boutique'+str(((j+1)%4,j,4,5)[k]),(w,y+2.412,.01))
    copy('busk',(-63,y-1.27,0))
    copy('fanstring',(-63,y+.622,0))
    for side in (-1,1):
        copy('streetlight',(-63+side*8.126,y+1.13,0))
        copy('cabinet',(-63+side*5.646,y-1.533,0),1,-side*.403)
    for i in range(4):
        who=performer(i,-63+(i-1.5)*2.11,y-1.27,-(i-1.5)*.078,1.194,i%2==1,i%2==0)
        who.location.z+=.212
    camera('合奏相机 '+str(j+1),(-63,y-.4,2.01),29,.335,.048,18.86)
scene.frame_start=1;scene.frame_end=120;scene.render.fps=30;scene.frame_set(1)
scene.render.resolution_x=1920;scene.render.resolution_y=1080;scene.render.resolution_percentage=100
scene.world.color=(.374,.698,.752)
for a in bpy.context.screen.areas:
    if a.type=='VIEW_3D':
        a.spaces.active.shading.color_type='MATERIAL'
        a.spaces.active.overlay.show_overlays=False
        a.spaces.active.region_3d.view_perspective='CAMERA'
        a.spaces.active.region_3d.view_camera_zoom=8
for item in bpy.context.selected_objects:item.select_set(False)
bpy.context.view_layer.objects.active=scene.camera
exec(compile((art/'mesh_stamp.py').read_text(encoding='utf8'),str(art/'mesh_stamp.py'),'exec'))
stamp_originals(out/'atelier.boba', assets)
bpy.ops.wm.save_as_mainfile(filepath=str(art/'BobaBuds.blend'),compress=True)
