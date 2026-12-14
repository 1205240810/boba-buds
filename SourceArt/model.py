"""Blender 4.5 • Boba Buds model workshop. Units are metres; forward faces -Y."""
import bpy,bmesh,os,sys,math,random,struct,functools
from math import sin,cos,pi,sqrt,radians
from mathutils import Matrix,Vector,Euler
from pathlib import Path
root=Path(__file__).resolve().parents[1]
art=root/'SourceArt'
out=root/'Game'/'Art'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version=0
random.seed(733)
randomf=random.uniform
C={'cream':'FFF0C7','ivory':'FFFCF0','gold':'FFC851','orange':'FF9143','toffee':'DD8A47','wood':'C3774D','maple':'E7A067','lightwood':'F3BC7D','oak':'995837','choc':'673D34','ink':'492F36','teal':'24AC98','pine':'147B72','deep':'235E60','green':'9BD563','lime':'C0E678','leaf':'5BB85E','blue':'76C9D3','sky':'BAEEEA','glass':'8DE4DF','metal':'9FC6CC','shadow':'568C9C','pink':'FF93A9','soft':'FFBAC1','red':'EB5551','berry':'D03A57','coral':'FF7866','violet':'9285D9','lavender':'CFBDF4','brown':'A45025','tan':'F5BA77','black':'362933','dark':'46303A'}
def rgb(c):
    if type(c)!=str:return c
    c=C.get(c,c).lstrip('#')
    return tuple(bytes.fromhex(c))
def mix(c,d,t):return tuple(int(x*(1-t)+y*t) for x,y in zip(rgb(c),rgb(d)))
def tone(c,t):return tuple(min(255,round(x*t)) for x in rgb(c))
def lin(a):
    a/=255
    return a/12.92 if a<.04045 else ((a+.055)/1.055)**2.4
meshes={}; poses={}; m=False
def group(name,position=(0,0,0),angle=0):
    global g,m
    g=name;m=Matrix.Identity(4);meshes[g]=[[],[],[],[],[]];poses[g]=(position,angle)
def trs(p=(0,0,0),r=(0,0,0),s=(1,1,1)):
    return Matrix.Translation(p)@Euler(r,'XYZ').to_matrix().to_4x4()@Matrix.Diagonal((*s,1))
class place:
    def __init__(self,p=(0,0,0),r=(0,0,0),s=(1,1,1)):self.m=trs(p,r,s)
    def __enter__(self):
        global m
        self.old=m;m=m@self.m
    def __exit__(self,*args):
        global m
        m=self.old
def part(data,c,p,r=(0,0,0),s=(1,1,1)):
    v,n,f=data;t=m@trs(p,r,s)
    norm=t.to_3x3().inverted().transposed()
    V,N,F,A,K=meshes[g]
    j=len(V)
    V.extend(tuple(t@Vector(q)) for q in v)
    N.extend(tuple((norm@Vector(q)).normalized()) for q in n)
    F.extend((j+a,j+b,j+h) for a,b,h in f)
    A.extend([rgb(c) for i in v])
    K.extend([rgb(c) for i in f])
@functools.lru_cache(None)
def brick(x,y,z,b):
    bm=bmesh.new()
    bmesh.ops.create_cube(bm,size=1)
    for v in bm.verts:v.co.x*=x;v.co.y*=y;v.co.z*=z
    if b>0:bmesh.ops.bevel(bm,geom=list(bm.edges),offset=min(x*.47,y*.47,z*.47,b),segments=3 if b>.04 else 2,affect='EDGES',profile=.5)
    bmesh.ops.triangulate(bm,faces=list(bm.faces));bm.normal_update();bm.verts.index_update()
    v=[];n=[];f=[]
    if b==0:
        for face in bm.faces:
            j=len(v);v.extend(tuple(i.co) for i in face.verts);n.extend([tuple(face.normal)]*3);f.append((j,j+1,j+2))
    else:
        for a in bm.verts:
            v.append(tuple(a.co))
            q=Vector(tuple((1 if w>=0 else -1)*max(0,abs(w)-max(0,h*.5-min(x*.47,y*.47,z*.47,b))) for w,h in zip(a.co,(x,y,z))))
            n.append(tuple(q.normalized()))
        f=[tuple(a.index for a in face.verts) for face in bm.faces]
    bm.free()
    return v,n,f
def box(x,y,z,w,d,h,c,b=.035,r=(0,0,0)):
    part(brick(w,d,h,b),c,(x,y,z),r)
@functools.lru_cache(None)
def lathe(profile,segments):
    v=[];n=[];f=[]
    for j,(radius,z,u,w) in enumerate(profile):
        for i in range(segments):
            a=2*pi*i/segments;v.append((radius*cos(a),radius*sin(a),z));n.append((cos(a)*u,sin(a)*u,w))
            if j and (radius,z)!=profile[j-1][0:2]:
                b=(j-1)*segments+i;d=(j-1)*segments+(i+1)%segments
                if profile[j-1][0]>0:f.append((b,d,d+segments))
                if radius>0:f.append((b,d+segments,b+segments))
    return v,n,f
def ball(x,y,z,a,b,h,c,r=(0,0,0),n=12):
    k=n//2
    prof=tuple((max(0,cos(t)),sin(t),cos(t),sin(t)) for t in [pi*j/k-pi/2 for j in range(k+1)])
    part(lathe(prof,n),c,(x,y,z),r,(a,b,h))
def tube(x,y,z,rad,h,c,top=None,r=(0,0,0),n=20):
    if top==None:top=rad
    t=(rad-top)/h; k=1/sqrt(1+t*t)
    prof=((0,-h/2,0,-1),(rad,-h/2,0,-1),(rad,-h/2,k,t*k),(top,h/2,k,t*k),(top,h/2,0,1),(0,h/2,0,1))
    part(lathe(prof,n),c,(x,y,z),r)
def ring(x,y,z,a,b,c,n=20):
    prof=tuple((a+cos(t)*b,sin(t)*b,cos(t),sin(t)) for t in [2*pi*i/8 for i in range(9)])
    part(lathe(prof,n),c,(x,y,z))
def stick(a,b,r,c,n=10):
    A=Vector(a);B=Vector(b);q=B-A
    tube(*((A+B)*.5),r,q.length,c,r,tuple(q.to_track_quat('Z','Y').to_euler()),n)
def oval(x,y,z,w,h,c,d=.014):
    ball(x,y,z,w,d,h,c)
def pearl(x,y,z,r=.04,c='ink'):
    ball(x,y,z,r,r,r,c,n=8)
def eye(x,y,z,size=1):
    oval(x,y,z,.048*size,.067*size,'black',.022*size)
    oval(x-.011*size,y-.019*size,z+.023*size,.015*size,.016*size,'ivory',.007*size)
def smile(x,y,z,s=1):
    for j in range(6):
        a=pi+j*pi/6;b=a+pi/6
        stick((x+cos(a)*.058*s,y,z+sin(a)*.042*s),(x+cos(b)*.058*s,y,z+sin(b)*.042*s),.012*s,'ink',6)
def logo(x,y,z,s):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,.02,.165,.09,'gold',r=(pi/2,0,0))
        for j in range(5):
            a=pi*j*2/5+.32
            ball(cos(a)*.19,-.055,sin(a)*.19,.139,.055,.139,'ivory',n=10)
        ball(0,-.102,0,.146,.044,.146,'gold')
def drink(x,y,z,s=1,liquid='tan',band='teal',lid=True,boba=True,face=False):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,.28,.173,.53,liquid,.227)
        if boba:
            for i in range(10):
                a=pi*2*i/10
                pearl(.164*cos(a),.164*sin(a),.094+.043*(i%2),.049)
        ring(0,0,.037,.164,.016,'cream')
        tube(0,0,.33,.198,.185,band,.223)
        if face:
            for sign in (-1,1):
                eye(sign*.084,-.204,.34,.52);oval(sign*.142,-.17,.298,.034,.016,'pink')
            smile(0,-.224,.326,.62)
        else:logo(0,-.206,.33,.225)
        ring(0,0,.56,.223,.026,'ivory')
        if lid:
            ball(0,0,.56,.213,.213,.135,'cream')
            tube(.052,.033,.747,.028,.37,band,r=(0,.23,0),n=10)
            tube(.094,.033,.929,.019,.006,'ink',r=(0,.23,0),n=10)
            pearl(-.145,-.096,.638,.027,'ivory')
def plant(x,y,z,s=1,c='ivory',flowers=False):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,.19,.195,.37,c,.262,n=12)
        tube(0,0,.368,.27,.066,c,n=12)
        tube(0,0,.41,.227,.026,'choc',n=12)
        for i in range(8):
            a=pi*2*i/8;l=.25 if i%2==0 else .175
            ball(.157*cos(a),.157*sin(a),.49+l*.46,.106,.074,l,'leaf' if i%3==0 else 'green',(0,.94,a),n=8)
        for j in range(3):
            a=j*2*pi/3;ball(.062*cos(a),.062*sin(a),.7,.081,.10,.29,'lime' if j==0 else 'leaf',(0,.34,a),n=8)
            if flowers:logo(.145*cos(a),.14*sin(a),.824+.123*(j%2),.32)
def panel(x,y,z,w,d,h,paint='teal',surface='lightwood'):
    box(x,y,z+.076,w-.08,d-.1,.15,'oak',.05)
    box(x,y,z+h*.49,w-.05,d-.066,h-.12,paint,.09)
    box(x,y,z+h-.157,w,d,.079,tone(paint,.8))
    box(x,y,z+h-.04,w+.04,d+.045,.177,surface,.059)
def mascot(kind,work):
    fur=['F8A353','FFF4E4','9BDA7C','C9B7DC','B37C58','FFF4DF'][kind]
    patch=['FFF0D3','FFF7E7','DAEE9C','F8E9FF','F7CC92','FFF4E0'][kind]
    coat=['teal','berry','blue','violet','orange','pink'][kind] if work else ['blue','violet','orange','pink','teal','berry'][kind]
    ball(0,0,.475,.352,.295,.366,'ivory' if work else coat,n=16)
    if work:
        tube(0,0,.403,.346,.29,coat,.325,n=16)
        box(0,-.264,.568,.39,.088,.28,coat,.042)
        logo(0,-.31,.524,.32)
        for sg in (-1,1):box(.188*sg,-.233,.662,.074,.085,.28,coat,.028,(0,-sg*.18,0))
    else:
        box(0,-.267,.536,.37,.055,.088,'cream')
    global m
    ox,oy=origin
    headname=('face' if work else 'friend')+str(kind)
    group(headname,(ox,oy,.825))
    m=trs((0,0,-.825))
    ball(0,-.026,1,.534,.43,.47,fur,n=24)
    if kind in [0,3]:
        for sg in (-1,1):
            tube(.34*sg,0,1.354,.193,.433,fur,.039,(0,sg*.31,0),n=8)
            ball(.373*sg,-.093,1.413,.088,.045,.12,'pink',(0,sg*.3,0))
            for k in range(2):oval(.433*sg,-.253,1.064+k*.084,.055,.019,tone(fur,.77),.024)
        for k in [-1,0,1]:ball(k*.099,-.271,1.33,.032,.033,.10,tone(fur,.79),(-.68,0,0),10)
    elif kind==1:
        group('ears'+str(int(work)),(ox,oy,1.34))
        m=trs((0,0,-1.34))
        for sg in (-1,1):
            ball(.23*sg,0,1.499,.151,.121,.358,fur,(0,.21*sg,0),16)
            ball(.245*sg,-.097,1.553,.073,.036,.244,'soft',(0,.21*sg,0))
    elif kind==2:
        for sg in (-1,1):
            ball(.313*sg,-.024,1.318,.177,.154,.19,fur)
            if not work:
                ball(.286*sg,-.175,1.36,.123,.071,.124,'ivory')

    else:
        for sg in (-1,1):
            ball(.405*sg,0,1.268,.175,.132,.183,'ink' if kind==5 else fur)
            oval(.412*sg,-.112,1.267,.108,.102,'soft',.033)
    if kind==1:
        select_piece(headname)
        m=trs((0,0,-.825))
    ball(0,-.301,.913,.416,.168,.273,patch,n=20)
    for sg in (-1,1):
        if kind==5:ball(.188*sg,-.442,1.047,.134,.052,.166,'choc',(0,sg*.42,0))
        oval(.304*sg,-.418,.934,.077,.039,'pink',.017)
    if kind!=2:oval(0,-.476,.964,.042,.026,'ink')
    if work:
        group('cap'+str(kind),(ox,oy,1.422))
        m=trs((0,0,-1.422))
        ball(0,-.048,1.422,.338,.317,.128,coat,n=16)
        ball(0,-.267,1.377,.348,.268,.056,tone(coat,1.12),(.06,0,0),16)
        logo(0,-.322,1.473,.303)
        pearl(0,0,1.557,.041,'gold')
    elif kind in (0,1,3):logo(.33,-.257,1.311,.44)
    if kind in (0,1,3):
        group(('tail' if work else 'tuft')+str(kind),(ox,oy+.13,.38))
        m=trs((0,-.13,-.38))
    if kind in (0,3):
        stick((0,.13,.38),(.06,.433,.38),.084,fur)
        stick((.06,.433,.38),(.23,.593,.547),.084,fur)
        ball(.23,.593,.554,.088,.086,.096,patch)
    elif kind==1:ball(.04,.28,.38,.145,.145,.145,patch)
def select_piece(name):
    global g
    g=name
for k in range(6):
    for work in ([True,False] if k<4 else [False]):
        origin=(k*1.6-4,9 if work else 11)
        group(('crew' if work else 'guest')+str(k),(*origin,0))
        mascot(k,work)
        for sign in (-1,1):
            group(('stafflook' if work else 'look')+str(k)+('a' if sign<0 else 'b'),(origin[0]+sign*(.286 if k==2 and not work else .183),origin[1]-(.244 if k==2 and not work else .49 if k==5 else .444),1.36 if k==2 and not work else 1.039))
            eye(0,0,0,1.16)
            if k==5:oval(-.003,-.024,.025,.019,.021,'ivory')
        group(('catmouth' if work else 'mouth')+str(k),(origin[0],origin[1]-.478,.914))
        smile(0,0,0,1.3)
group('laugh',(0,14,.15))
oval(0,0,-.017,.077,.06,'ink',.016)
oval(0,-.013,-.037,.046,.026,'pink',.012)
group('oops',(0,14,.15))
oval(0,0,0,.042,.051,'ink',.019)
group('blink',(0,14,.16))
for i in (-1,1):stick((0,-.021,.013),(i*.047,-.021,-.014),.014,'black')
group('arm',(0,9,.81))
ball(0,0,-.099,.122,.129,.159,'ivory')
tube(0,0,-.14,.125,.055,'cream',.121)
group('paw',(0,9,.55))
ball(0,-.012,-.081,.126,.135,.149,'cream')
ball(.073,-.077,-.072,.067,.052,.065,'ivory')
group('leg',(0,9,.29))
ball(0,0,-.059,.121,.122,.136,'cream')
group('shoe',(0,9,.17))
ball(0,-.035,0,.156,.203,.136,'choc')
ball(0,-.079,.045,.153,.167,.108,'cream')
box(0,-.176,.096,.19,.059,.036,'lightwood',.014)
group('necker',(0,12,.5))
for j in [-1,1]:
    ball(.09*j,-.019,0,.10,.048,.069,'ivory',(0,-.22*j,0))
ball(0,-.055,0,.057,.04,.052,'ivory')
group('crown',(0,13,.5))
ring(0,0,.023,.191,.038,'gold')
for i in range(6):
    a=i*pi/3
    tube(.164*cos(a),.164*sin(a),.093,.079,.169,'gold',.026,n=6)
    pearl(.164*cos(a),.164*sin(a),.182,.038,'red' if i%2 else 'cream')
group('sailhat',(0,13,.65))
tube(0,0,.063,.281,.153,'ivory',.346)
tube(0,0,.018,.29,.045,'deep',.31)
logo(0,-.319,.061,.26)
group('garland',(0,13,.59))
ring(0,0,.013,.283,.041,'leaf')
for i in range(8):
    a=i*pi/4
    with place((.285*cos(a),.285*sin(a),.065),r=(0,0,a+pi/2)):
        logo(0,0,0,.284)
group('ribbon',(0,13,.78))
for i in [-1,1]:
    ball(.13*i,0,.033,.148,.07,.11,'berry',(0,-.25*i,0))
    box(.089*i,0,-.087,.101,.046,.18,'red',.019,(0,-i*.54,0))
pearl(0,-.044,0,.077,'gold')
for k,c in enumerate(['C36837','cream','choc','red','leaf','gold']):
    group('raw'+str(k),(k*1.1-3,12.5,0));drink(0,0,0,1,c,'teal',False,k==2)
for k,(c,b) in enumerate(zip(['E4A469','CD8949','FF8E9D','F66F65','93CA7C','75B967','FBC447','FF9958','E98698','FBB441','CADB64','FF906F','F58E8E','A8C280','EE8397','F99A42','76A665','BDD665','FFB439','E57B94'],['orange','teal','berry','coral','pine','teal','orange','pink','leaf','brown','gold','berry','coral','pine','berry','orange','lime','teal','brown','violet'])):
    group('tea'+str(k),(k*.78-4,14,0));drink(0,0,0,1,c,b,True,k in (1,5,9,14,16,18),True)
exec(compile((art/'shop.py').read_text(encoding='utf8'),str(art/'shop.py'),'exec'))
exec(compile((art/'islands.py').read_text(encoding='utf8'),str(art/'islands.py'),'exec'))
exec(compile((art/'festive.py').read_text(encoding='utf8'),str(art/'festive.py'),'exec'))
exec(compile((art/'market.py').read_text(encoding='utf8'),str(art/'market.py'),'exec'))
exec(compile((art/'street.py').read_text(encoding='utf8'),str(art/'street.py'),'exec'))
exec(compile((art/'export.py').read_text(encoding='utf8'),str(art/'export.py'),'exec'))
