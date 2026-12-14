"""Boba promenade. Mix-and-match shop façades face the plaza along -Y.
Centres are 4.42 m apart. The pavement and low stage are separate so the
same buildings can be seen beyond the market without changing its paths."""
C.update({'jadeglass':'7BC8BB','teafoam':'FFFBDA','spruce2':'27645E','navy2':'273E56',
          'winblue':'406C76','peach2':'FFAB81','marine2':'4187C4','lemon2':'FFD34B',
          'ember2':'F47736','lampink':'503246','clay2':'B94E39','brick2':'D25D41'})
def wheel(x,y,z,rad,depth,paint,n=18):
    tube(x,y,z,rad,depth,paint,r=(pi/2,0,0),n=n)
def hoop(x,y,z,radius,width,paint,n=24):
    with place((x,y,z),r=(pi/2,0,0)): ring(0,0,0,radius,width,paint,n)
def bun(x,y,z,s=1):
    with place((x,y,z),s=(s,s,s)):
        ball(0,0,0,.27,.174,.17,'toffee')
        for j in range(3):
            u=(j-1)*.113
            ball(u,-.083,.111,.028,.056,.052,'cream',(0,.34,0),n=8)
def croissant(s):
    with place(s=(s,s,s)):
        for j in range(-3,4):
            a=.356*j
            h=.29-.046*abs(j)
            ball(.685*sin(a),.0,.76*cos(a)-.553,.198-.019*abs(j),h,h*1.07,
                 'F7A736' if j%2==0 else 'E58320',(0,a,0),n=14)
            ball(.68*sin(a),-.74*h,.76*cos(a)-.55+.55*h,
                 .107-.014*abs(j),h*.19,h*.21,'FFD272',(0,a,0),n=10)
        for j in (-1,1):
            ball(j*.685,0,-.381,.084,.063,.12,'F0A130',(0,-j*.11,0),n=10)
def citrus():
    wheel(0,0,0,.627,.267,'FFA623',32)
    wheel(0,-.145,0,.608,.041,'lemon2',32)
    wheel(0,-.174,0,.53,.028,'ivory',32)
    wheel(0,-.202,0,.492,.033,'FFBE25',32)
    for j in range(8):
        a=j*pi/4+.15
        stick((0,-.232,0),(.507*cos(a),-.232,.507*sin(a)),.019,'ivory',8)
    wheel(0,-.241,0,.084,.018,'cream')
    ball(.422,-.035,.548,.28,.117,.121,'leaf',(0,-.432,0))
    ball(.22,-.026,.634,.103,.108,.18,'lime',(0,-.16,0))
def disc(x,y,z,s,center='red'):
    with place((x,y,z),s=(s,s,s)):
        wheel(0,0,0,.58,.101,'navy2',32)
        for r in (.462,.379,.295): hoop(0,-.055,0,r,.012,'winblue')
        wheel(0,-.072,0,.19,.035,center)
        wheel(0,-.095,0,.042,.025,'cream')
def gramophone():
    box(-.07,0,-.284,1.067,.459,.308,'oak',.059)
    box(-.07,-.047,-.129,1.16,.496,.115,'orange')
    disc(.401,-.291,-.25,.616,'orange')
    stick((-.467,0,-.221),(-.467,0,.301),.064,'brass')
    stick((-.467,0,.30),(-.168,-.02,.397),.096,'gold')
    tube(.10,-.075,.496,.106,.678,'brass',.457,r=(.38,1.266,0),n=16)
    with place((.408,-.219,.581),r=(1.484,.079,.642)):
        tube(0,0,0,.474,.119,'gold',.483,n=16)
        tube(0,0,.065,.421,.023,'ember2',n=16)
        tube(0,0,.086,.288,.019,'toffee',n=16)
        tube(0,0,.101,.132,.027,'oak',n=16)
        ring(0,0,.059,.477,.047,'cream')
def carp():
    for e in (-1,1):
        ball(.64,0,.152*e,.273,.113,.125,'ember2',(0,-e*.63,0))
        ball(.128,0,.381*e,.31,.088,.128,'red',(0,-e*.31,0))
    ball(-.076,0,.016,.647,.302,.453,'F87A29',n=20)
    ball(-.155,-.043,-.18,.521,.245,.196,'gold')
    eye(-.419,-.262,.106,1.43)
    ball(-.694,-.043,-.062,.085,.084,.067,'red')
    for i in range(2):
        for j in (-1,0,1):
            ball(.105+.213*i,-.281+.036*i,.172*j,.1,.044,.076,'FFD255',n=10)
    ball(-.133,-.278,-.053,.139,.061,.076,'red',(0,-.294,0))
    for i in range(3):pearl(-.884-i*.146,-.08,.176+i*.153,.052+i*.011,'lemon2')
def paperbook():
    for sg in (-1,1):
        box(sg*.334,.0,0,.693,.16,.91,'red',.068,(0,sg*-.17,0))
        box(sg*.314,-.094,.068,.584,.087,.808,'paper',.042,(0,sg*-.17,0))
        for j in range(4):
            box(sg*.322,-.152,.224-j*.125,.362,.024,.033,'toffee',.007,(0,sg*-.17,0))
    logo(0,-.221,0,.53)
def trade_mark(k):
    if k==0:croissant(1.06)
    elif k==1:citrus()
    elif k==2:gramophone()
    elif k==3:carp()
    elif k==4:drink(0,0,-.563,1.46,'tan','teal',True,True,True)
    else:paperbook()
def stripe_shade(width,paint):
    for j in range(13):
        col=paint if j%2==0 else 'teafoam'
        u=(j-6)*width/13
        box(u,-.507,2.438,width/13+.005,.937,.128,col,.019,(.365,0,0))
        box(u,-.937,2.213,width/13,.088,.171,col,.018)
        oval(u,-.947,2.139,width/26,.128,col,.053)
    for x in (-1.831,1.831):
        stick((x,-.137,1.826),(x,-.865,2.229),.029,'brass')
def skywindow(x,z,trim,light,style):
    box(x,-.096,z,.934,.107,1.109,'cream')
    wheel(x,-.087,z+.492,.472,.128,'cream',18)
    box(x,-.155,z,.771,.043,.982,light,.017)
    wheel(x,-.149,z+.466,.384,.067,light,16)
    box(x,-.203,z+.157,.041,.039,1.319,trim,.009)
    for h in (-.138,.437):box(x,-.206,z+h,.811,.039,.043,trim,.008)
    box(x,-.166,z-.587,1.124,.295,.124,'cream')
    if style:
        box(x,-.242,z-.581,.996,.292,.23,trim)
        for j in range(5):
            ball(x+(j-2)*.188,-.338,z-.427,.142,.113,.102,'leaf' if j%2 else 'green',n=8)
            if j%2:logo(x+(j-2)*.19,-.438,z-.397,.222)
    else:
        for j in range(-3,4):
            box(x+j*.141,-.228,z-.317,.025,.042,.424,'inkblue',.009)
        box(x,-.222,z-.107,1.036,.062,.069,'brass')
def display(x,k,c):
    with place((x,-.116,0)):
        box(0,-.007,1.32,1.198,.145,1.564,'cream')
        box(0,-.091,1.32,1.075,.065,1.463,'winblue' if k not in (0,3) else 'A85436')
        for j in (-1,1):
            box(0,-.213,1.17+j*.249,1.134,.329,.069,'lightwood')
            if k==0:
                for b in (-1,1):bun(b*.237,-.226,1.343+j*.249,.803)
            elif k==1:
                for b in (-1,0,1):fruit(.29*b,-.206,1.347+j*.249,'lemon2' if (b+j)%2 else 'orange',.818)
            elif k==2:
                for b in (-1,1):disc(b*.249,-.221,1.415+j*.249,.363,'coral' if b+j==0 else 'lemon2')
            elif k==3:
                for b in (-1,1):lantern(b*.235,-.217,1.403+j*.249,.578,'red' if b+j else 'gold')
            elif k==4:
                for b in (-1,0,1):drink(.303*b,-.228,1.213+j*.249,.437,'gold' if b<0 else 'pink','teal' if b>=0 else 'red')
            else:
                for b in range(6):
                    box((b-2.5)*.16,-.234,1.376+j*.249,.126,.173,.337 if b%2 else .294,('red','lime','gold','marine2','tan','pink')[(b+j)%6],.007)
        box(0,-.218,.677,1.342,.492,.101,'paper')
        box(0,-.074,1.924,1.193,.121,.09,c)
def boutique(k):
    paper,trim,shade,tile = (
      ('FFCF9A','brass','coral','clay2'),
      ('FFE679','marine2','marine2','brass'),
      ('82C4A2','spruce2','spruce2','navy2'),
      ('FFBC92','AB3C3A','red','493F67'),
      ('94E4CB','pine','teal','spruce2'),
      ('F3AB93','9A5144','berry','brick2'))[k]
    box(0,1.5,2.28,4.362,3,4.56,paper,.075)
    box(0,1.453,.24,4.393,3.17,.474,trim,.036)
    box(0,-.132,.514,4.316,.227,.114,'paper')
    box(0,.804,2.689,4.378,2.162,.201,'cream',.045)
    box(0,1.42,4.553,4.463,3.31,.17,trim,.031)
    for j in (-1,1):
        box(2.035*j,-.084,2.287,.189,.259,4.371,trim)
        box(2.035*j,-.154,.241,.273,.356,.466,'sand')
        if k!=3:
            box(0,1.455+.935*j,4.976,4.473,1.986,.15,tile,.044,(-j*.362,0,0))
        else:
            box(0,1.455+1.047*j,4.91,4.47,2.199,.201,tile,.055,(-j*.291,0,0))
    for j in range(17):
        x=(j-8)*.263
        stick((x,-.47,4.599),(x,1.467,5.32 if k!=3 else 5.16),.081,tone(tile,1.17 if j%2 else 1.07),n=8)
        if k==3:wheel(x,-.505,4.597,.059,.035,'brass',8)
    box(0,1.447,5.356 if k!=3 else 5.24,4.52,.217,.186,tile)
    if k in (0,2,5):
        box(1.471,1.744,5.312,.495,.453,1.202,trim,.047)
        box(1.471,1.744,5.919,.619,.54,.158,'cream')
        box(1.471,1.744,5.969,.432,.331,.088,'ink')
    for j in (-1,0,1):
        skywindow(1.246*j,3.446,trim,'FFD689' if k==3 or (j+k)%4==0 else 'jadeglass',j!=0)
    # Recessed front door and flanking windows. Projecting sill below the awning.
    box(0,-.112,1.144,1.202,.238,2.264,trim,.065)
    box(0,-.256,1.089,1.017,.075,1.943,'wood',.048)
    box(0,-.299,1.431,.891,.052,1.116,'jadeglass',.036)
    box(0,-.34,1.445,.042,.031,1.118,'cream',.012)
    box(0,-.341,1.498,.875,.037,.046,'cream',.012)
    box(0,-.321,.489,.817,.049,.495,'maple')
    pearl(.381,-.399,.857,.079,'gold')
    box(0,-.422,.081,1.379,.644,.162,'paper')
    box(0,-.738,.03,1.197,.53,.058,shade)
    for j in (-1,1):display(1.284*j,k,trim)
    stripe_shade(4.387,shade)
    stick((-.384,-.156,3.842),(-.384,-.871,3.667),.036,'oak')
    stick((.384,-.156,3.842),(.384,-.871,3.667),.036,'oak')
    for j in (-1,1):
        stick((j*.384,-.87,3.68),(j*.384,-.87,3.197),.026,'brass')
    wheel(0,-.882,3.209,.826,.128,trim,32)
    wheel(0,-.961,3.209,.768,.076,'teafoam',32)
    hoop(0,-1.007,3.209,.728,.023,'brass')
    with place((0,-1.155,3.201)):
        trade_mark(k)
    for j in (-1,1):
        lantern(j*1.778,-.387,1.808,.695,shade if k==3 else 'amber')
    if k==1:
        for i in range(14):
            x=-1.797+i*.136
            ball(x,-.375,4.408-.19*sin(i*.67),.151,.148,.18,'leaf' if i%3 else 'green',n=8)
            if i%3==1:fruit(x,-.537,4.235-.19*sin(i*.67),'lemon2',.85)
    if k==3:
        for x in (-1.79,-1.24,-.785,.785,1.24,1.79):lantern(x,-.481,4.079,.742,'red' if abs(x)>1.3 else 'amber')

for k in range(6):
    group('boutique'+str(k))
    boutique(k)

# A strip of sun-warmed cobbles with contrasting bands, modular along X.
group('lane')
box(0,0,-.275,4.421,11.894,.456,'C28663',.061)
for i in range(5):
    for j in range(14):
        x=(i-2)*.884
        y=(j-6.5)*.846
        c=('E3AB79','FFDAAA','F6BF8E','FFCE96','FBD3AC','E9B788')[(i*13+j*7+i*j)%6]
        if j in (3,10):c='C27A53'
        box(x,y,-.069,.872,.837,.129,c,.024)
for j in (-1,1):
    box(0,j*3.21,-.002,4.418,.077,.017,'teafoam',.006)
    for i in range(-2,3):box(i*.884,j*2.957,.003,.135,.135,.016,'sand',.005,(0,0,.787))
group('busk')
# Mounted ovoid stage with brass studs and gold rimmed carpet.
with place(s=(1,.294,1)):
    tube(0,0,.017,5.27,.112,'wood',n=56)
    tube(0,0,.088,5.15,.095,'brass',n=56)
    tube(0,0,.151,5.057,.056,'spruce2',n=56)
    tube(0,0,.185,4.77,.032,'lemon2',n=56)
    tube(0,0,.207,4.704,.028,'teal',n=56)
for j in range(42):
    a=j*pi/21
    pearl(4.93*cos(a),4.93*.294*sin(a),.185,.058,'gold' if j%2 else 'teafoam')
group('cabinet')
box(0,0,.764,1.084,.766,1.528,'navy2',.117)
box(0,-.381,.764,.961,.077,1.415,'inkblue',.081)
for r,z in ((.356,.526),(.209,1.189)):
    wheel(0,-.448,z,r,.052,'ink',24)
    hoop(0,-.476,z,r,.027,'brass')
    wheel(0,-.481,z,r*.47,.039,'gold',18)
box(0,-.38,1.427,.214,.117,.053,'teal')
group('streetlight')
tube(0,0,.203,.168,.397,'navy2',.131,n=10)
tube(0,0,1.361,.083,2.34,'navy2',.057,n=10)
for h in (.381,.534,2.323,2.468):ring(0,0,h,.094,.032,'brass',n=12)
tube(0,0,2.52,.279,.126,'navy2',n=6)
tube(0,0,2.84,.212,.554,'FFE391',.318,n=6)
for j in range(6):
    a=pi*j/3
    stick((.22*cos(a),.22*sin(a),2.57),(.326*cos(a),.326*sin(a),3.119),.023,'navy2',6)
tube(0,0,3.14,.391,.114,'navy2',n=6)
tube(0,0,3.328,.36,.313,'navy2',.048,n=6)
pearl(0,0,3.53,.073,'gold')
group('fanstring')
for j in range(20):
    a=j*.943-9.43
    cord=lambda u: 4.694+.57*(u/9.43)**2
    stick((a,0,cord(a)),(a+.943,0,cord(a+.943)),.016,'oak',6)
    u=a+.471
    tube(u,0,cord(u)-.148,.026,.303,('red','gold','ivory','teal')[j%4],.189,n=4)
    pearl(u+.36,0,cord(u)-.026,.062,'teafoam')
group('whip')
for j in range(5):
    a=2*pi*j/5
    ball(.194*cos(a),.189*sin(a),0,.218,.184,.169,'ivory',(0,.14,a))
for j in range(8):
    a=j*.827
    r=.179-j*.011
    ball(.119*cos(a),.119*sin(a),.097+.033*j,r,r,r,'teafoam',n=10)
pearl(.053,-.042,.469,.124,'red')
ball(.117,-.03,.573,.107,.045,.058,'leaf',(0,-.59,0),n=8)
group('shakertin')
tube(0,0,.226,.156,.45,'shadow',.213)
tube(0,0,.23,.161,.418,'metal',.21)
tube(0,0,.32,.201,.157,'teal',.217)
tube(0,0,.477,.22,.121,'ivory',.159)
ring(0,0,.426,.218,.021,'brass')
tube(0,0,.563,.118,.091,'pine')
tube(0,0,.621,.131,.058,'teal')
logo(0,-.211,.316,.22)
group('quaver')
ball(-.051,0,.027,.118,.053,.079,'ivory',(0,-.326,0))
box(.037,0,.194,.041,.061,.362,'ivory',.015)
ball(.093,0,.326,.107,.043,.052,'ivory',(0,.393,0))
