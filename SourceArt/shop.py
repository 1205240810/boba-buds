# Architectural pieces and prop kits
def tree(x,y,z,scale=1,pink=False):
    with place((x,y,z),s=(scale,scale,scale)):
        tube(0,0,.96,.24,1.99,'oak',.14,n=10)
        for j in range(5):
            a=j*1.26;xx,yy=cos(a)*.64,sin(a)*.64
            stick((0,0,.95),(xx,yy,1.84),.113,'wood',8)
            ball(xx,yy,2.13,.817,.797,.785,(['FF96AA','FFA9B1','F78099'] if pink else ['69BE78','8ACE68','52AC70'])[j%3],n=10)
            ball(xx*1.16,yy*1.16,2.42,.576,.591,.55,'soft' if pink else 'green',n=10)
        ball(0,.05,2.79,1.03,1.01,.924,'FFB8B9' if pink else '9DD957',n=12)
        for j in range(13):
            a=j*2.38;z=randomf(2.04,3.38);d=1.333-max(z-2.62,0)*.83
            ball(d*cos(a),d*sin(a),z,.137,.142,.147,'FFE0CC' if pink else 'lime',n=8)
def bench(x,y,z):
    for j in range(3):box(x,y+(j-1)*.26,z+.494,2.2,.249,.116,'maple',.046)
    for j in [-1,1]:
        box(x+j*.85,y,z+.27,.13,.677,.54,'pine')
        box(x+j*.85,y+.3,z+.92,.12,.13,.84,'pine')
    for j in range(2):box(x,y+.35,z+.89+j*.26,2.17,.14,.234,'lightwood')
def canopy(x,y,z,w,colors=('coral','cream'),count=16):
    with place((x,y,z)):
        for j in range(count):
            xx=(j-count/2+.5)*w/count;c=colors[j%2]
            box(xx,.01,.038,w/count+.005,1.42,.135,c,.03,(.31,0,0))
            box(xx,-.63,-.25,w/count,.159,.23,c,.022)
            ball(xx,-.632,-.352,w/count*.5,.081,w/count*.28,c,n=12)
def fridge(x,y,z,w=1.6):
    box(x,y,z+.733,w,.63,1.466,'pine',.11)
    box(x,y-.32,z+.735,w-.17,.042,1.286,'sky')
    for j in range(3):
        for i in range(4):
            xx=x+(i-1.5)*.276
            tube(xx,y-.365,z+.36+j*.37,.083,.22,['pink','ivory','orange','teal'][(i+j)%4],n=10)
            tube(xx,y-.364,z+.483+j*.37,.059,.073,'ivory',n=10)
        box(x,y-.391,z+.221+j*.37,w-.24,.083,.045,'ivory',.01)
    box(x,y-.43,z+.73,.063,.09,1.247,'pine')
    box(x+.096,y-.484,z+.857,.038,.049,.241,'gold')
def fbox(x,y,z,w):
    box(x,y,z+.242,w,.575,.479,'maple',.062)
    for j in range(2):box(x,y-.287,z+.15+j*.228,w+.047,.058,.086,'oak')
    for j in range(int(w*3.7)):
        xx=x-w*.41+j*.252
        ball(xx,y,z+.53,.221,.26,randomf(.2,.425),['green','leaf','lime'][j%3],n=8)
        if j%2==0:logo(xx,y-.174,z+randomf(.58,.746),randomf(.34,.54))
def frame(x,y,z,w,h):
    box(x,y,z,w,.18,h,'wood',.062)
    box(x,y-.089,z,w-.18,.062,h-.18,'cream')
    box(x,y-.127,z,w-.31,.052,h-.312,'sky')
    box(x,y-.173,z,.074,.077,h-.133,'ivory')
    box(x,y-.179,z+.17,w-.177,.064,.054,'ivory')
    for j in range(3):
        box(x-.29+j*.45,y-.165,z-.02,.104,.032,h*.6,'E1FFFF',.005,(0,.58,0))
    box(x,y-.177,z-h*.5,w+.19,.42,.16,'lightwood',.042)
group('plinth')
box(0,.12,-.567,13.83,9.52,.94,'wood',.247)
box(0,.12,-.245,13.8,9.47,.338,'lightwood',.109)
box(0,.12,-.131,13.71,9.409,.23,'cream',.087)
for j in range(13):
    box((j-6)*1.04,4.487,1.33,1.034,.271,2.786,'FFE0A8',.022)
box(0,4.401,2.76,13.83,.42,.259,'wood')
box(0,4.334,.499,13.692,.284,.93,'teal')
box(0,4.198,.993,13.71,.189,.117,'pine')
for a in (-1,1):
    frame(a*4.2,4.394,1.893,3.16,1.556)
    box(6.651*a,4.319,1.471,.22,.45,3.021,'maple')
    plant(6.012*a,4.053,1.025,.854,'teal')
    box(1.488*a,4.213,2.248,2.936,.372,.104,'oak')
    for j in range(6):
        x=a*(.386+.407*j)
        c=['orange','pink','pine','blue','gold','red'][j]
        if j==5:plant(x,4.15,2.32,.559)
        else:
            tube(x,4.165,2.48,.142,.344,c,n=12)
            tube(x,4.165,2.669,.148,.063,'ivory',n=12)
            box(x,4.014,2.487,.186,.021,.126,'ivory',.009)
for a in (-1,1):
    panel(3*a,3.481,0,6.053,1.658,.83,'teal','cream')
    for j in range(5):box(3*a+(j-2)*1.14,2.671,.431,.994,.057,.437,'pine',.026)
group('floor')
for j in range(9):
    for i in range(13):
        box((i-6)*1.036,(j-4)*1.011+.107,-.04,1.03,1.004,.088,'F6C88B' if (i+j)%2==0 else 'FFD59C',.017)
group('aqua')
for j in range(9):
    for i in range(13):
        box((i-6)*1.036,(j-4)*1.011+.107,-.039,1.03,1.004,.088,'81D4C4' if (i+j)%2==0 else 'ACE6CC',.017)
group('wing')
box(0,.124,-.543,1.195,9.27,1.006,'wood',.089)
for j in range(9):box(0,(j-4)*1.011+.107,-.047,1.13,1.004,.096,'lightwood',.017)
panel(0,3.481,0,1.172,1.658,.83)
plant(.12,3.394,.91,1.44,'pink',True)
panel(0,-3.653,0,1.136,1.636,.827)
plant(.09,-3.664,.905,1.091,'ivory',True)
group('fence')
for j in range(10):
    y=(j-4.5)*.974
    box(0,y,.306,.248,.86,.664,'maple',.06)
box(0,0,.696,.384,9.854,.147,'lightwood')
for j in [1,-1]:
    box(0,j*4.443,.533,.451,.451,1.079,'oak')
    ball(0,j*4.443,1.119,.259,.259,.202,'gold')
group('bar',(0,-3.44,0))
panel(0,-.075,0,13.107,1.719,.759,'teal','lightwood')
for j in range(-11,12):
    box(j*.536,-.92,.345,.073,.049,.475,'pine',.014)
for j in range(-2,3):logo(j*2.648,-.984,.371,.732)
for j in [-1,1]:plant(6.065*j,-.072,.812,.962,'ivory',True)
group('cash',(-4.7,-3.29,.821))
box(0,0,.079,1.246,.744,.157,'pine',.071)
box(0,.122,.193,.955,.417,.139,'ivory')
for i in range(7):
    for j in range(2):box((i-3)*.119,j*.121+.078,.278,.095,.08,.037,'teal' if i<5 else 'coral',.008)
box(0,-.146,.432,.918,.157,.557,'ivory',.055,(-.24,0,0))
box(0,-.066,.448,.807,.044,.421,'deep',.022,(-.24,0,0))
box(0,-.039,.485,.579,.049,.192,'glass',.012,(-.24,0,0))
box(0,-.237,.445,.433,.053,.158,'deep')
for i in range(3):box((i-1)*.118,-.272,.446,.071,.034,.082,'lime',.004)
tube(.822,0,.047,.201,.1,'oak');ball(.822,0,.126,.177,.177,.145,'gold');pearl(.822,0,.289,.042,'choc')
group('tray',(-1.6,-3.15,.84))
box(0,0,.045,1.778,.996,.09,'oak')
box(0,0,.099,1.655,.88,.076,'cream')
for sg in [-1,1]:box(.844*sg,0,.149,.107,.985,.22,'wood')
tube(0,0,.131,.333,.029,'maple')
group('serve',(1.6,-3.15,.84))
box(0,0,.062,2.04,1.01,.123,'coral',.05)
for j in [-1,1]:
    tube(.419*j,0,.124,.359,.044,'cream')
    tube(.419*j,0,.15,.265,.032,'orange')
    ring(.419*j,0,.178,.242,.024,'ivory')
for sg in [-1,1]:box(.968*sg,0,.361,.118,.92,.61,'red')
group('crate',(4.7,-3.15,.84))
box(0,0,.302,1.547,.94,.64,'wood')
for j in range(3):
    for i in [-1,1]:box(0,.448*i,.133+j*.199,1.692,.088,.151,'maple',.018)
for i in range(4):
    x=(i-1.5)*.352
    tube(x,.097,.71,.143,.472,['pink','gold','ivory','glass'][i],.157,n=10)
    tube(x,.097,.976,.113,.111,'ivory',n=10)
    ball(x,-.205,.719,.171,.162,.138,'green' if i%2 else 'coral')
box(0,-.506,.308,.417,.03,.297,'cream')
box(0,-.54,.311,.237,.026,.065,'red')
box(0,-.54,.311,.063,.026,.227,'red')
group('shaker',(0,.12,0))
panel(0,0,0,3.381,1.288,.873,'coral','cream')
for a in [-1,1]:
    x=a*.899
    box(x,0,.98,1.156,.862,.158,'teal')
    box(x,.227,1.222,1.119,.332,.61,'pine',.07)
    box(x,.211,1.536,1.13,.424,.166,'teal')
    for i in [-1,1]:
        tube(x+i*.224,-.117,1.304,.154,.504,'shadow',.189,n=16)
        tube(x+i*.224,-.117,1.358,.157,.37,'metal',.192,n=16)
        ball(x+i*.224,-.117,1.552,.19,.19,.128,'ivory')
        tube(x+i*.224,-.117,1.688,.105,.104,'orange',n=16)
    box(x,-.464,.971,.48,.078,.094,'deep',.018)
    for j in range(3):pearl(x+(j-1)*.102,-.52,.981,.037,'lime' if j!=2 else 'gold')
logo(0,-.625,.487,.833)
for k,c in enumerate(['B9562C','ivory','704437','F9515D','78AB55','FFB727']):
    group('jar'+str(k),(k*2-5,3.31,.91))
    box(0,.168,.107,1.179,.97,.208,'pine',.057)
    box(0,.331,.491,.914,.568,.739,'teal',.085)
    tube(0,.089,.479,.391,.437,'shadow',n=16)
    tube(0,.089,.982,.47,.764,'sky',.496,n=20)
    tube(0,.089,.991,.485,.582,c,.507,n=20)
    if k==2:
        for j in range(11):
            a=j*pi*2/11
            for l in range(2):pearl(.437*cos(a),.089+.437*sin(a),.862+l*.234,.124,'ink' if (l+j)%2==0 else 'choc')
    tube(0,.089,1.359,.533,.129,'ivory',n=20)
    ball(0,.089,1.421,.416,.416,.113,c,n=16)
    pearl(0,.089,1.568,.114,'gold')
    box(-.238,-.356,1.091,.093,.052,.324,'ivory',.022,(0,0,-.35))
    box(0,-.325,.582,.247,.356,.169,'deep')
    tube(0,-.419,.447,.069,.23,'metal',n=10)
    ball(0,-.485,.595,.117,.053,.092,'gold')
    box(0,-.388,.193,.577,.374,.066,'ivory')
    if k==3 or k==5:
        for j in range(3):
            xx=.663 if j!=1 else -.62;yy=.126-j*.212
            ball(xx,yy,.179,.175,.167,.189,c)
            ball(xx+.056,yy,.373,.124,.05,.044,'leaf',(0,.274,0))
group('locked')
box(0,.101,.337,1.292,.834,.696,'maple')
for j in range(3):
    box(0,-.333,.119+j*.218,1.384,.11,.181,'lightwood')
    box(0,(j-1)*.311+.084,.723,1.242,.294,.086,'lightwood')
for j in [-1,1]:box(j*.492,.057,.779,.083,1.033,.038,'wood')
box(0,-.412,.395,.273,.061,.211,'gold')
oval(0,-.453,.399,.043,.069,'ink')
group('plants')
for a in [-1,1]:
    fbox(a*6.31,1.473,.73,1.263)
    plant(6.148*a,-1.68,.029,1.63,'cream',True)
group('awning');canopy(0,4.536,3.057,13.696,('coral','cream'))
group('lamps')
for a in range(-4,5):
    x=a*1.453
    stick((x,3.381,3.345+.044*abs(a)),(x+1.453,3.381,3.345+.044*abs(a+1)),.029,'ink')
    tube(x,3.381,3.283+.044*abs(a),.068,.134,'oak')
    ball(x,3.381,3.1+.044*abs(a),.155,.155,.172,'gold')
group('wingtray')
panel(0,0,0,1.258,1.39,.759)
group('tree');tree(0,0,0)
group('sakura');tree(0,0,0,1,True)
group('bench');bench(0,0,0)
group('garden')
for j in range(8):
    a=j*.833
    ball(.32*cos(a),.258*sin(a),.14,.311,.312,randomf(.26,.47),['leaf','green','lime'][j%3],n=8)
for j in [-1,0,1]:logo(.287*j,-.272,.49+.1*(j%2),.37)
group('parasol')
tube(0,0,.427,.131,.849,'maple')
tube(0,0,.844,1.014,.157,'lightwood')
tube(0,0,1.292,.057,2.6,'wood')
drink(.529,0,.93,.77,'tan','coral');drink(-.409,.24,.93,.85,'pink')
for i in range(12):
    a=i*2*pi/12
    with place(r=(0,0,a)):
        ball(.866,0,2.371,.982,.474,.133,'coral' if i%2==0 else 'cream',(0,.33,0))
ball(0,0,2.66,.35,.35,.143,'gold')
for a in (0,pi/2,pi,3*pi/2):
    x=1.35*cos(a);y=1.35*sin(a)
    tube(x,y,.246,.166,.501,'wood',.123)
    tube(x,y,.51,.359,.13,'teal')
group('coast')
# The surrounding ocean is a dynamic Godot shader.
box(0,0,-.913,32,21.45,.981,'89D479',.465)
box(0,-5.84,-.47,32,3.4,.271,'E1AF81',.093)
for i in range(-11,12):
    for j in range(3):box(i*1.424+.704*(j%2),-4.838-j*1.026,-.346,1.391,.997,.103,random.choice(['FAD5A6','FFDDAF','F5CB98']),.031)
for j in range(265):
    x=randomf(-16,16);y=randomf(-10.41,10.41)
    if -7.46<y<-4.195:continue
    if abs(x)<6 and abs(y)<4:continue
    ball(x,y,-.425,randomf(.059,.198),.086,.043,random.choice(['C6EB7A','6EBE72','A6E178']),n=6)
for i in range(170):
    x=randomf(-31,31);y=randomf(-29,29)
    if abs(x)<16 and abs(y)<11:continue
    randomf(.434,1.305)
group('islet')
box(0,0,-.962,13.77,11.96,1.428,'6DBF72',.565)
box(0,0,-.5,13.559,11.871,.758,'99D868',.376)
for j in range(11):
    for i in range(11):box((i-5)*1.083,(j-5)*.91,-.087,1.07,.895,.182,'F4CA96' if (j+i)%2 else 'FFDBA2',.028)
group('storefront',(20,0,0))
# Rounded facade, lit display bays, striped canopy and large pearl-tea roof sign.
box(0,1.02,1.638,8.76,4.612,3.298,'cream',.212)
box(0,.966,3.422,9.14,5.301,.513,'pine',.254)
box(0,1.004,3.679,8.888,5.12,.28,'teal',.136)
for j in range(13):box((j-6)*.676,1.041,3.84,.623,4.891,.128,'32BFA7',.062)
for sg in [-1,1]:
    box(sg*4.33,1,.604,.22,4.508,1.18,'teal')
    box(sg*4.342,.855,2.052,.152,3.072,1.387,'deep')
    for i in [-1,0,1]:
        box(sg*4.406,.89+i*.925,2.06,.1,.833,1.164,'sky')
    box(sg*4.013,-1.348,1.69,.456,.298,3.38,'wood')
    box(sg*3.876,-1.532,1.748,.121,.194,3.4,'maple')
box(0,-1.314,1.91,7.69,.221,2.594,'oak')
box(0,-1.417,1.938,7.454,.167,2.384,'deep')
for j in range(3):
    for k in range(10):
        xx=-3.332+k*.721
        tube(xx,-1.575,1.273+j*.573,.169,.38,['pink','gold','teal','coral','ivory'][(k+j*3)%5],n=12)
        tube(xx,-1.575,1.489+j*.573,.172,.07,'cream',n=12)
    box(0,-1.596,1.091+j*.573,7.199,.353,.07,'maple')
for sg in (-1,1):box(sg*1.953,-1.73,1.934,.164,.21,2.48,'maple')
canopy(0,-1.903,3.262,9.016,('coral','cream'),14)
panel(0,-2.039,0,8.991,1.184,1.101,'teal','lightwood')
for j in range(-10,11):box(j*.407,-2.617,.456,.089,.05,.78,'pine')
for j in [-1,1]:logo(2.924*j,-2.691,.609,1.15)
box(0,-2.681,.546,3.802,.14,.835,'pine',.079)
for i in [-1,0,1]:drink(i*.711,-2.814,.22,.736,['gold','tan','pink'][i+1],'coral' if i else 'teal',True,True,True)
for sg in (-1,1):
    plant(sg*3.91,-2.097,1.142,1.226,'ivory',True)
    fbox(sg*3.647,-3.012,.03,2.013)
    for j in range(3):drink(sg*(2.15+.439*j),-2.172,1.155,.727,['pink','tan','gold'][j],'teal' if j%2 else 'coral')
    for j in range(3):
        x=sg*(.596+j*1.171)
        stick((x,-2.231,3.09),(x,-2.231,2.533),.022,'choc')
        tube(x,-2.231,2.488,.138,.153,'gold',.064)
        ball(x,-2.231,2.389,.114,.114,.119,'cream')
# Hero cup
with place((0,-.41,3.89),(0,-.108,0)):
    drink(0,0,0,3.321,'F6B158','cream',True,True,True)
for sg in [-1,1]:
    for j in range(3):
        with place((sg*(1.667+j*.661),-.43,4.33+sin(j*.911)*.256),r=(.21,0,0)):logo(0,0,0,1.12 if j!=1 else 1.67)
group('bubble')
ball(0,0,0,1,1,1,'ink')
group('spark')
ball(0,0,0,1,1,1,'gold',n=8)
group('arrow')
tube(0,0,.156,.017,.312,'gold',.191,n=4)
group('target')
ring(0,0,0,.66,.058,'gold',32)
group('mark')
tube(0,0,.012,.579,.024,'teal',n=32)
group('flower')
logo(0,0,0,1)
group('shade')
tube(0,0,0,1,.002,'ink',n=28)
