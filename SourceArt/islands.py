# The four chapters use different floorplans and deliberately different silhouettes.
# Modules are authored in metres. The same origins are used in Core/Layout.cs.
C.update({'brass':'E2A452','sea':'168993','navy':'224860','brick':'BD543E','sand':'F3CA8B',
          'jade':'239480','indigo':'414979','paper':'FFE8BF','night':'292C53','amber':'FFB733',
          'fawn':'BE8058','aqua':'59CADD','wine':'893357','cranberry':'B43B55','cedar':'954B38',
          'mirror':'9CD7DF','storm':'4C6979','stone':'BCC4C1','spruce':'194F4E','lamp':'FFF09D'})
def drop(x,y,z,r,c,n=12):ball(x,y,z,r,r,r,c,n=n)
def rivets(x,y,z,w,n=4):
    for j in range(n):
        pearl(x+(j/(n-1)-.5)*w,y,z,.031,'brass')
def band(x,y,z,s=1,c='brass'):
    with place((x,y,z),s=(s,s,s)):
        for a in (-1,1):
            stick((0,-.06,.15),(.16*a,-.06,0),.035,c)
            stick((0,-.06,-.15),(.16*a,-.06,0),.035,c)
        pearl(0,-.081,0,.05,'cream')
def clockface(x,y,z,s):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,0,.563,.22,'navy',r=(pi/2,0,0),n=32)
        tube(0,-.115,0,.511,.048,'brass',r=(pi/2,0,0),n=32)
        tube(0,-.15,0,.459,.041,'ivory',r=(pi/2,0,0),n=32)
        for i in range(12):
            a=i*pi/6
            box(.397*sin(a),-.179,.397*cos(a),.035,.029,.083,'navy',.008,(0,a,0))
        stick((0,-.203,0),(.173,-.203,.156),.029,'navy')
        stick((0,-.208,0),(-.167,-.208,.295),.021,'navy')
        pearl(0,-.223,0,.053,'red')
def lantern(x,y,z,s,c='coral'):
    with place((x,y,z),s=(s,s,s)):
        ball(0,0,0,.302,.292,.394,c,n=16)
        for j in (-1,1):
            tube(0,0,j*.338,.19,.08,'wine',n=12)
            tube(0,0,j*.293,.215,.027,'gold',n=14)
        stick((0,0,-.368),(0,0,-.55),.024,'gold')
        tube(0,0,-.577,.063,.154,'red',.046,n=8)
        logo(0,-.278,.036,.367)
def porthole(x,y,z,s):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,0,.706,.139,'navy',r=(pi/2,0,0),n=28)
        tube(0,-.089,0,.648,.07,'gold',r=(pi/2,0,0),n=28)
        tube(0,-.13,0,.561,.05,'aqua',r=(pi/2,0,0),n=28)
        for j in [-1,1]:
            box(.129*j,-.163,.005,.12,.033,.761,'sky',.013,(0,.639,0))
        for i in range(8):
            a=i*pi/4;pearl(.608*sin(a),-.14,.608*cos(a),.041,'ivory')
def wheel(x,y,z,s):
    with place((x,y,z),s=(s,s,s)):
        tube(0,0,0,.421,.235,'ink',r=(pi/2,0,0))
        tube(0,-.13,0,.269,.069,'cream',r=(pi/2,0,0))
        tube(0,-.177,0,.164,.043,'red',r=(pi/2,0,0))
        pearl(0,-.205,0,.076,'metal')
def floater(x,y,z,s):
    with place((x,y,z),s=(s,s,s)):
        with place(r=(pi/2,0,0)):
            ring(0,0,0,.406,.117,'coral',24)
            for j in range(4):
                a=j*pi/2+.68
                tube(.405*cos(a),.405*sin(a),0,.121,.153,'ivory',r=(pi/2,0,a))
def bunting(x,y,z,width,count=11):
    prev=None
    for j in range(count+1):
        u=j/count-.5;xx=x+width*u;zz=z+.46*(u*2)**2
        if prev:stick(prev,(xx,y,zz),.021,'ink',6)
        prev=(xx,y,zz)
        if j==0 or j==count:continue
        tube(xx,y,zz-.161,.009,.331,['coral','cream','gold','teal'][j%4],.217,(0,0,pi*.25),n=4)
def crate(x,y,z,w=1):
    with place((x,y,z),s=(w,w,w)):
        box(0,0,.391,1,.756,.782,'wood',.056)
        for j in [-1,1]:
            box(0,0,.388+j*.29,1.057,.811,.109,'lightwood')
            box(j*.42,-.395,.378,.103,.063,.686,'maple')
        box(0,-.392,.388,.101,.065,.962,'maple',.018,(0,-.94,0))
        box(.101,-.43,.408,.34,.032,.18,'cream')
def canopyline(x,y,z,w,c):
    n=round(w/.68)
    for j in range(n):
        xx=x-w*.5+(j+.5)*w/n
        box(xx,y,z,w/n-.016,.911,.154,c if j%2==0 else 'cream',.052,(.27,0,0))
        ball(xx,y-.423,z-.128,w/n*.488,.126,.154,c if j%2==0 else 'cream',n=10)
def seam(x,y,z,w,c='maple'):
    box(x,y,z,w,.075,.054,c,.012)
def blinds(x,y,z,w,c):
    for j in range(9):
        dx=(j-4)*w/9
        box(x+dx,y,z,w/9-.011,.116,.96,c if j%2==0 else tone(c,.962),.019)
def support(x,y,h,c):
    box(x,y,h/2,.205,.217,h,c,.051)
    box(x,y,.297,.346,.338,.594,tone(c,.8),.046)
    box(x,y,h-.139,.386,.391,.28,'brass',.061)
def rails(x,y,z,w):
    for sg in (-1,1):
        tube(x+sg*w*.5,y,z+.35,.108,.714,'wood',n=8)
        tube(x+sg*w*.5,y,z+.72,.135,.065,'brass',n=8)
    for j in (0,1):
        prev=None
        for k in range(7):
            a=(k-3)/6;pt=(x+a*w,y,z+.191+.262*j+a*a*.676)
            if prev:stick(prev,pt,.031,'cream',6)
            prev=pt
def deckplank(x,y,z,w,d,c):
    box(x,y,z,w-.009,d-.009,.095,c,.014)

def shopset(index,half,depth):
    w=2*half+1.56;h=depth*2+4.182
    paint=['teal','sea','spruce','cranberry'][index]
    top=['lightwood','sand','fawn','cedar'][index]
    trim=['pine','navy','brass','wine'][index]
    face=['cream','ivory','paper','indigo'][index]
    # Slab, counter overhangs, tile edge and freestanding customer bar.
    group('deck'+str(index))
    box(0,0,-.586,w+.24,h+.19,.956,top,.221)
    box(0,0,-.185,w+.11,h+.08,.247,trim,.121)
    box(0,0,-.115,w+.046,h,.135,'paper',.061)
    group('tile'+str(index))
    cols=[13,15,16,18][index];rows=[9,16,11,12][index]
    for i in range(cols):
        for j in range(rows):
            xx=(i-(cols-1)*.5)*w/cols;yy=(j-(rows-1)*.5)*h/rows
            colors=[('E6B481','F5C597'),('D4A36D','E4B77B'),('B7C9B6','C8D6BF'),('BB7760','CD8B63')][index]
            color=colors[(i+j)%2]
            if index==1:
                if i%3:continue
                ww=min(3,cols-i)
                deckplank(xx+(ww-1)*w/cols*.5,yy,-.044,ww*w/cols,h/rows,random.choice(['D69A66','F0BD7C','E5B075','DBA36D']))
            else:
                deckplank(xx,yy,-.044,w/cols,h/rows,color)
                if index==2 and j>0 and i>0:box(xx-w/cols*.5,yy-h/rows*.5,.006,.162,.162,.012,'547A68',.006,(0,0,pi/4))
                if index==3 and j%3==1 and i%2==1:
                    box(xx,yy,.006,.19,.19,.011,'D59968',.004,(0,0,pi/4))
    group('counter'+str(index))
    y=-depth-1.118
    panel(0,y,0,w-.34,1.686,.759,paint,top)
    for j in range(-int(w/1.02),int(w/1.02)+1):
        box(j*.491,y-.845,.354,.064,.04,.469,trim,.01)
    seam(0,y-.858,.613,w-.51,'brass')
    for j in range(-2,3):
        xx=j*w*.184
        if index==1:floater(xx,y-.915,.367,.603)
        elif index==2:band(xx,y-.891,.386,1.3,'brass')
        elif index==3:lantern(xx,y-.952,.446,.632,'amber')
        else:logo(xx,y-.893,.38,.796)
    back=depth+1.138;by=depth+2.017
    panel(0,back,0,w-.637,1.579,.846,paint,'cream' if index!=3 else 'sand')
    for j in range(12):
        xx=(j-5.5)*(w-1)/12
        box(xx,back-.778,.409,(w-1)/12-.066,.052,.515,trim,.045)
        box(xx,back-.818,.412,(w-1)/12-.16,.04,.424,paint,.025)
        box(xx,back-.843,.51,.227,.043,.044,'brass',.022)
    # Integrated backdrop is kept low enough that customers never hide behind it.
    box(0,by,.651,w-.19,.196,1.364,paint,.041)
    box(0,by-.043,1.27,w-.21,.28,.129,top)
    if index==0:
        box(0,by,1.98,w-.16,.184,2.232,'F6CF97',.084)
        for sg in (-1,1): frame(sg*4.113,by-.125,2.124,3.52,1.64)
    elif index==1:
        for sg in (-1,1):
            box(sg*(half-.898),by,1.95,2.984,.269,1.856,'cream',.111)
            porthole(sg*(half-.95),by-.153,1.975,1.06)
        bunting(0,by,2.57,w-3,14)
    elif index==2:
        box(0,by,2.017,w-.19,.219,1.833,'CF8559',.056)
        for sg in (-1,1):
            frame(sg*(half-.973),by-.114,2.094,2.79,1.576)
            frame(sg*3.972,by-.114,2.094,2.013,1.576)
        clockface(0,by-.276,2.469,1.677)
    else:
        box(0,by,1.932,w-.213,.21,1.859,'wine',.086)
        for i in range(-6,7):
            xx=i*1.336;box(xx,by-.132,1.947,1.156,.073,1.516,'F1B96D',.038)
            for k in (-1,0,1):box(xx+k*.312,by-.195,1.94,.062,.086,1.571,'cedar')
            box(xx,by-.194,2.028,1.169,.089,.057,'cedar')
        for i in range(-5,6):
            lantern(i*1.613,by-.421,2.546,.925,'red' if i%2==0 else 'gold')
        box(0,by,3.043,w+.585,1.079,.247,'indigo',.081,(.26,0,0))
        for i in range(-18,19):
            tube(.496*i,by,3.141,.115,1.109,'night',r=(1.823,0,0),n=8)
    if index!=3:box(0,by,3.06,w+.232,.422,.283,top,.081)
    for sg in (-1,1):
        support(sg*(half+.558),by-.145,3.162,trim)
        plant((half-.23)*sg,back,.911,.932,'ivory',True)
        plant(sg*(half-.039),y,.832,.821,'ivory',True)
        if index in (0,2):
            box(sg*1.574,by-.203,2.035,2.033,.411,.126,'oak')
            for j in range(4):
                x=sg*(.91+.429*j)
                tube(x,by-.271,2.31,.154,.369,['pink','gold','teal','blue'][j],n=10)
                tube(x,by-.271,2.512,.173,.054,'ivory',n=10)
                box(x,by-.412,2.322,.174,.041,.156,'paper')
    group('wing'+str(index))
    box(0,0,-.477,1.174,h,.922,top,.077)
    for j in range(rows):
        deckplank(0,(j-(rows-1)*.5)*h/rows,-.036,1.14,h/rows,top if j%2==0 else 'lightwood')
    panel(0,back,0,1.175,1.581,.845,paint,'cream')
    panel(0,y,0,1.175,1.688,.759,paint,top)
    plant(.04,back,.913,1.18,paint,True)
    group('rail'+str(index))
    for j in range(11):
        y=(j-5)*h/11
        box(0,y,.258,.21,h/11-.022,.582,top,.045)
    box(0,0,.57,.295,h+.1,.115,trim,.036)
    for sg in (-1,1):
        support(0,sg*(h*.5-.181),1.23,trim)
        if index==3:lantern(0,sg*(h*.5-.175),1.441,.84,'amber')
        else:ball(0,sg*(h*.5-.172),1.307,.206,.206,.189,'gold')
for j,(b,d) in enumerate(zip([6.95,7.8,8.52,9.18],[2.73,3.16,3.62,3.98])):
    shopset(j,b,d)
# Playable shop appliances. Their handles and moving parts stay separate.
group('mixerstand')
panel(0,0,0,1.74,1.278,.856,'coral','cream')
for j in [-1,1]:box(j*.687,-.628,.396,.078,.041,.52,'berry')
logo(0,-.619,.402,.765)
group('twinstand')
panel(0,0,0,3.4,1.278,.856,'coral','cream')
logo(0,-.619,.412,.809)
group('motor')
box(0,0,.073,1.259,.954,.152,'teal',.068)
box(0,.239,.365,1.206,.37,.643,'pine',.11)
box(0,.21,.698,1.25,.49,.189,'teal',.085)
box(0,-.461,.113,.673,.079,.129,'deep',.038)
for j in (-1,0,1):pearl(j*.135,-.506,.119,.043,'green' if j<1 else 'gold')
for j in (-1,1):box(j*.661,.116,.152,.118,.322,.183,'metal',.052)
group('canister')
tube(0,0,0,.17,.529,'shadow',.211,n=18)
tube(0,0,.044,.18,.367,'metal',.214,n=18)
ball(0,0,.235,.21,.21,.142,'ivory')
tube(0,0,.368,.104,.114,'orange',n=16)
ring(0,0,-.174,.169,.017,'ivory',16)
group('ice')
panel(0,0,0,1.279,1.314,.788,'sea','ivory')
box(0,0,.909,1.138,1.062,.318,'aqua',.088)
box(0,.486,1.417,1.189,.211,.832,'metal',.067,(-.268,0,0))
box(0,.385,1.415,1.005,.109,.672,'sky',.034,(-.268,0,0))
for j in range(-1,2):
    for i in range(-1,2):
        box(.311*j,.266*i,1.085+randomf(.046,.186),.269,.274,.256,['ivory','mirror','sky'][j%3],.064,(.167*j,.24*i,.27*i))
for a in (0,pi/3,2*pi/3):
    box(0,-.644,.414,.056,.07,.561,'ivory',.023,(0,a,0))
group('press')
panel(0,0,0,1.279,1.314,.789,'wine','sand')
box(0,.25,1.238,.24,.313,.89,'brass')
box(0,.062,1.67,.688,.732,.135,'red',.048)
tube(0,0,1.425,.102,.394,'navy',n=12)
tube(0,0,1.274,.263,.135,'red',n=16)
tube(0,.006,.875,.366,.081,'cranberry')
logo(0,-.616,.423,.809)
for j in (-1,1):tube(.47*j,.198,1.111,.112,.54,'cream',n=12)
group('sleeve')
panel(0,0,0,1.279,1.314,.789,'navy','paper')
for j in (-1,0,1):
    for i in range(4+j):
        tube(.355*j,0,.989+i*.108,.154,.283,'fawn',.175,n=10)
        tube(.355*j,0,1.103+i*.108,.177,.055,'paper',n=10)
    logo(.355*j,-.153,.973,.226)
for j in [-1,0,1]:
    box(j*.116,-.637,.381,.052,.069,.37,'brass',.023,(0,.127*j,0))
group('breaker')
box(0,.02,.391,1.062,.853,.722,'navy',.084)
box(0,-.403,.402,.901,.05,.54,'metal')
box(0,-.449,.39,.293,.055,.482,'ink')
for j in (-1,1):
    tube(j*.325,-.459,.48,.081,.068,'red' if j==-1 else 'lime',r=(pi/2,0,0),n=10)
    pearl(j*.308,-.473,.222,.049,'paper')
for j in [-1,0,1]:box(j*.213,.029,.76,.116,.578,.035,'brass',.018,(0,0,.371))
group('lever')
stick((0,0,0),(0,-.259,.295),.047,'shadow')
stick((-.19,-.263,.309),(.19,-.263,.309),.082,'coral')
group('pickup')
panel(0,0,0,1.279,1.314,.789,'orange','paper')
box(0,0,.833,1.114,1.09,.08,'coral')
tube(0,-.079,.917,.348,.081,'ivory')
tube(0,0,.966,.247,.049,'amber')
for j in (-1,1):
    tube(j*.484,.401,1.28,.049,.872,'oak',n=8)
    pearl(j*.487,.402,1.764,.087,'gold')
    box(.487*j,-.098,1.018,.081,.845,.319,'red')
for j in range(5):box((j-2)*.162,.4,1.532,.158,.095,.252,'coral' if j%2 else 'cream')
group('belt')
panel(0,0,0,1.074,2.472,.69,'navy','metal')
box(0,0,.731,.92,2.439,.099,'storm',.028)
for i in [-1,1]:
    box(.48*i,0,.815,.063,2.397,.164,'brass')
    for j in [-1,1]:
        box(i*.513,j*.9,.439,.086,.375,.319,'orange')
for j in (-1,1):box(0,j*1.141,.805,.916,.123,.103,'gold')
group('roller')
box(0,0,0,.805,.176,.094,'stone',.032)
for i in [-1,1]:box(.079*i,-.025,.039,.053,.041,.168,'spruce',.006,(pi/2,.0,-i*.903))
group('icing')
for j in range(3):box(.08*(j-1),.006,.05*(j%2),.103,.108,.117,'aqua',.026,(j*.32,-j*.33,j))
group('stamp')
logo(0,0,0,.39)
group('paperwrap')
tube(0,0,0,.217,.211,'maple',.229,n=20)
logo(0,-.225,.007,.265)
group('supply')
crate(0,.042,0,.83)
for i in range(-1,2):ball(i*.224,0,.753,.127,.146,.144,['green','orange','pink'][i])
group('speedmark')
for j in [-1,1]:
    ball(j*.187,0,.025,.057,.64,.041,'ivory')
group('puff')
ball(0,0,0,1,1,1,'ivory',n=10)
group('drop')
ball(0,0,0,.019,.019,.209,'A8DDFE',(.24,-.346,0),n=6)
group('glow')
drop(0,0,0,1,'ivory',8)
group('lamp')
lantern(0,0,0,1,'coral')
group('goldlamp')
lantern(0,0,0,1,'amber')
group('award')
box(0,0,.12,.806,.604,.238,'cedar')
tube(0,0,.318,.221,.205,'gold',.149)
tube(0,0,.549,.18,.41,'gold',.356)
ring(0,0,.76,.359,.036,'brass')
for j in [-1,1]:
    with place((j*.33,0,.594),r=(pi/2,0,0)):ring(0,0,0,.126,.038,'gold')
logo(0,-.307,.604,.42)
# Boats, trains and the little yellow removals truck are also used in the narrative interludes.
group('van')
box(0,0,.669,3.913,1.661,.665,'orange',.181)
box(0,0,.476,4.014,1.713,.186,'ivory',.082)
box(1.035,0,1.315,1.618,1.669,1.467,'gold',.247)
box(1.079,0,2.033,1.578,1.722,.143,'cream',.066)
box(1.801,0,1.546,.166,1.388,.733,'mirror',.077,(0,-.164,0))
box(-.926,0,.968,2.127,1.794,.178,'wood')
for i in (-1,1):
    box(1.024,.824*i,1.547,1.124,.091,.689,'navy',.044)
    box(1.033,.863*i,1.544,1.052,.059,.617,'mirror',.033)
    box(1.145,.905*i,1.556,.095,.035,.52,'sky',.012,(0,.463,0))
    pearl(1.926,i*.498,.951,.162,'lamp')
    for j in (-1,1):
        with place((1.244*j,i*.806,.416),r=(0,0,pi if i==1 else 0)):wheel(0,0,0,1)
    for j in range(3):box(-.906,i*.853,1.114+j*.186,2.157,.095,.143,'lightwood')
    for j in range(3):box(-.926+j*.847-.847,i*.872,1.251,.098,.127,.728,'oak')
box(1.965,0,.837,.174,.62,.243,'ink',.047)
logo(1.067,-.826,.936,.602)
crate(-1.367,.337,1.065,1.04);crate(-.51,.207,1.074,.736);crate(-1.267,-.409,1.077,.834)
plant(-.522,-.412,1.083,1.441,'teal',True)
drink(-1.206,0,1.817,1.193,'tan','cream',True,True,True)
group('locomotive')
box(0,0,.659,5.077,1.826,.437,'brick',.108)
box(0,0,.945,4.966,1.917,.183,'navy')
box(-1.447,0,1.868,1.793,1.841,1.909,'red',.128)
box(-1.437,0,2.89,2.1,2.093,.229,'navy',.107)
box(-1.469,0,2.769,2.011,2.03,.084,'brass')
tube(.856,0,1.508,.691,2.83,'spruce',r=(0,pi/2,0),n=20)
for x in (-.311,.761,1.73,2.284):
    tube(x,0,1.508,.726,.102,'brass',r=(0,pi/2,0))
tube(2.362,0,1.507,.616,.156,'navy',r=(0,pi/2,0))
tube(2.461,0,1.611,.267,.121,'gold',r=(0,pi/2,0))
tube(2.535,0,1.611,.195,.083,'lamp',r=(0,pi/2,0))
tube(1.544,0,2.384,.186,.598,'navy',.326)
tube(1.544,0,2.658,.366,.152,'brick')
ball(.116,0,2.219,.264,.251,.31,'amber')
for j in (-1,1):
    box(-1.466,.926*j,2.093,1.089,.118,.885,'brass',.058)
    box(-1.466,.957*j,2.098,.921,.121,.741,'sky',.053)
    box(-1.466,.996*j,2.073,.085,.073,.811,'brass')
    for i in [-1.702,-.68,.463,1.677]:
        with place((i,.923*j,.48),r=(0,0,pi if j==1 else 0)):wheel(0,0,0,1.149)
    stick((-1.623,j*1.161,.411),(1.701,j*1.161,.411),.083,'metal')
logo(-1.466,-.916,1.337,.623)
group('carriage')
box(0,0,.693,5.063,1.827,.456,'navy')
box(0,0,1.755,4.91,1.822,2.056,'cream',.214)
box(0,0,1.132,4.921,1.877,.673,'teal',.087)
box(0,0,2.813,5.101,2.017,.341,'spruce',.154)
for j in (-1,1):
    for i in range(-2,3):
        box(i*.92,j*.913,2.027,.797,.097,.896,'brass',.047)
        box(i*.92,j*.947,2.027,.685,.081,.776,'mirror',.039)
        box(i*.92-.137,j*.991,2.041,.096,.022,.613,'sky',.011,(0,.424,0))
    for i in (-1,1):
        with place((i*1.536,j*.859,.409),r=(0,0,pi if j==1 else 0)):wheel(0,0,0,.936)
logo(0,-.916,1.138,.677)
group('track')
for i in range(-5,5):
    box(.644*(i+.5),0,.059,.271,2.391,.126,'oak',.022)
for j in (-1,1):
    box(0,j*.751,.147,6.44,.128,.131,'storm')
    box(0,j*.751,.24,6.44,.183,.084,'metal')
group('clocktower')
support(0,0,3.129,'spruce')
clockface(0,0,2.947,1.527)
box(0,0,1.681,1.312,.168,.646,'navy')
box(0,-.081,1.669,1.222,.078,.553,'cream')
for i in [-1,1]:
    box(i*.324,-.12,1.678,.229,.044,.102,'red',.02)
logo(0,-.117,1.682,.492)
group('luggage')
for j in range(3):
    xx=[-.35,.358,-.159][j];z=[.467,.408,1.262][j];w=[.711,.631,1.091][j]
    box(xx,0,z,w,.743,.819 if j<2 else .672,['coral','blue','maple'][j],.112)
    box(xx,0,z+.453,.255,.177,.148,'choc')
    for sg in [-1,1]:box(xx+w*.292*sg,0,z,.087,.766,.824 if j<2 else .688,'oak')
    box(xx,-.372,z,.24,.048,.139,'gold')
group('boat')
# rounded hull with a proud cabin and pennant
ball(0,0,.318,2.444,1.091,.612,'navy',n=24)
ball(0,0,.526,2.471,1.121,.438,'ivory',n=24)
box(-.115,0,.818,3.692,1.736,.221,'red',.103)
box(-.133,0,1.351,2.193,1.489,1.044,'cream',.173)
box(-.136,0,1.917,2.443,1.646,.14,'teal',.068)
box(.978,0,1.467,.089,1.296,.523,'mirror')
for sg in (-1,1):
    for i in range(-1,2):porthole(i*.643-.132,.745*sg,1.463,.384)
    floater(1.483,.812*sg,.834,.592)
    for i in range(7):
        x=(i-3)*.504
        tube(x,.899*sg,.942,.019,.377,'ivory',n=6)
    box(0,.899*sg,1.145,3.519,.066,.057,'cream')
tube(-.74,0,2.253,.191,.517,'red')
tube(-.74,0,2.481,.228,.141,'navy')
tube(.137,0,2.488,.034,1.159,'wood',n=8)
box(-.166,0,2.81,.619,.061,.368,'gold',.03)
logo(-.183,-.029,2.812,.396)
group('lighthouse')
tube(0,0,.232,1.166,.487,'stone',1.093,n=12)
for j in range(5):
    tube(0,0,.897+j*.858,.987-.078*j,.879,'ivory' if j%2==0 else 'brick',.916-.078*j,n=16)
    if j%2==0:box(0,-.957+.079*j,.841+j*.858,.312,.105,.441,'navy',.048)
tube(0,0,4.814,.968,.245,'navy')
tube(0,0,5.376,.576,1.059,'lamp',n=16)
for i in range(8):
    a=i*pi/4
    tube(.61*cos(a),.61*sin(a),5.355,.042,1.202,'choc',n=6)
    tube(.883*cos(a),.883*sin(a),5.078,.035,.417,'ivory',n=6)
ring(0,0,5.254,.89,.041,'ivory')
tube(0,0,5.937,.896,.149,'navy')
tube(0,0,6.319,.883,.716,'red',.118,n=12)
pearl(0,0,6.729,.151,'gold')
group('buoy')
ball(0,0,.196,.329,.326,.293,'coral')
tube(0,0,.249,.334,.103,'ivory')
tube(0,0,.478,.055,.476,'brass')
pearl(0,0,.716,.137,'gold')
group('pier')
box(0,0,-.285,5.884,3.388,.446,'oak')
for j in range(12):deckplank(.49*(j-5.5),0,-.047,.491,3.433,'maple' if j%2 else 'lightwood')
for i in (-1,1):
    for j in (-1,1):
        tube(i*2.556,j*1.454,-.262,.191,1.667,'wood',n=8)
        for k in range(2):ring(i*2.556,j*1.454,.191+.071*k,.193,.04,'cream',10)
group('palmtree')
for i in range(8):
    tube(.361*sin(i*.198),0,i*.389+.197,.238-.012*i,.413,'wood' if i%2 else 'maple',.186-.011*i,r=(0,.193*cos(i*.198),0),n=9)
for j in range(9):
    a=j*pi*2/9
    with place((.379,0,3.121),r=(0,(j%3)*.231-.207,a)):
        ball(.586,0,.186,.836,.306,.147,'leaf' if j%2 else 'green',(0,-.122,0),10)
        ball(1.386,0,0,.686,.231,.109,'leaf' if j%2 else 'green',(0,.511,0),10)
for j in range(3):drop(.359+.23*cos(j*2.09),.213*sin(j*2.09),3,.223,'choc')
group('reef')
for j in range(7):
    a=2.37*j
    ball(.99*cos(a),1.044*sin(a),.186,.814,.723,.46+.069*(j%3),'8EAFB2' if j%2 else 'ACC9C9',n=8)
group('sandbank')
ball(0,0,-.367,3.594,2.765,.766,'sand',n=24)
group('wavelet')
ball(0,0,0,.617,.113,.037,'ivory',n=12)
group('bird')
ball(0,0,0,.231,.121,.141,'ivory')
ball(.162,0,.089,.132,.117,.129,'cream')
tube(.298,0,.085,.068,.189,'amber',.01,(0,pi/2,0),8)
for j in (-1,1):pearl(.206,j*.093,.123,.023,'ink')
group('feather')
ball(0,.247,.049,.151,.331,.062,'cream')
ball(-.051,.463,.075,.121,.166,.047,'navy')
group('pavilion')
panel(0,0,0,3.19,1.499,1.113,'wine','lightwood')
for sign in (-1,1):
    support(1.383*sign,.436,2.826,'cedar')
    lantern(1.273*sign,-.468,2.169,.813,'amber')
box(0,.066,2.779,3.608,2.16,.291,'indigo',.107,(.126,0,0))
for i in range(-5,6):tube(.333*i,.075,2.847,.144,2.277,'night',r=(pi/2+.126,0,0),n=8)
for j in range(5):
    drink(.437*(j-2),-.203,1.165,.732,['pink','teal','gold'][j%3],'cream')
    box(.428*(j-2),-.781,2.423,.409,.123,.576,'cranberry' if j%2 else 'red')
    band(.429*(j-2),-.824,2.422,.66,'cream')
for i in range(5):ball((i-2)*.591,.036,3.073,.301,.241,.096,'gold')
group('lily')
tube(0,0,.015,.49,.045,'jade',n=10)
for i in range(5):
    a=i*pi*2/5
    ball(.101*cos(a),.101*sin(a),.119,.089,.083,.152,'pink' if i%2 else 'soft',(0,.914,a),8)
pearl(0,0,.176,.098,'gold')
group('pagoda')
for i in range(3):
    z=1.953*i;s=1-i*.163
    box(0,0,z+.859,3.06*s,2.51*s,1.722,'brick')
    for k in [-1,0,1]:box(.831*k*s,-1.265*s,z+1.016,.451*s,.111,.954,'lamp')
    box(0,0,z+1.731,3.97*s,3.544*s,.198,'cedar')
    box(0,0,z+1.914,4.13*s,3.66*s,.236,'night',.101)
    for j in (-1,1):lantern(j*1.55*s,-1.534*s,z+1.387,.669,'orange')
tube(0,0,6.078,1.613,1.142,'indigo',.143,(0,0,pi/4),4)
tube(0,0,6.737,.073,.796,'brass')
pearl(0,0,7.183,.161,'gold')
