# Seafront market. Static modules use the same centres as Layout.Town.
# Handheld boxes are centred at the grip with the lid along local +Z.
C.update({'jade2':'4AB799','celadon':'97D8BA','sandstone':'EECD9D','inkblue':'254967'})
group('plaza')
box(0,0,-.74,19.5,11.33,1.26,'oak',.41)
box(0,0,-.38,19.55,11.38,.39,'jade',.16)
box(0,0,-.156,19.43,11.29,.242,'cream',.095)
for j in range(11):
    for i in range(19):
        x=(i-9)*1.015;y=(j-5)*1.02
        tint=('EFC58F','F0CE9F','F8D5A9','F4CB96','F1CB99')[(i*5+j*9+i//3)%5]
        if abs(j-5)>2:tint=('D79C71','DFA674')[(i+j)%2]
        if i in (0,18):tint='maple'
        box(x,y,-.032,1.004,1.011,.064,tint,.023)
for sg in (-1,1):
    box(0,sg*2.99,.008,17.24,.108,.017,'paper',.007)
    for j in range(-8,9):
        box(j,sg*2.67,.009,.17,.17,.018,'paper',.006,(0,0,pi/4))
    for j in range(-3,4):
        tube(9.27*sg,1.45*j,.147,.18,.676,'oak',.183,n=12)
        ring(9.27*sg,1.45*j,.34,.18,.035,'brass')
    box(9.27*sg,0,.37,.144,9.23,.122,'wood')
# Compass mosaic, flush so that the player can pass across its centre.
tube(0,0,.008,1.746,.018,'F5B678',n=48)
tube(0,0,.018,1.654,.011,'FFDEA8',n=48)
for j in range(16):
    a=pi*j/8
    box(cos(a)*1.392,sin(a)*1.392,.029,.161,.161,.012,'EBA976',.005,(0,0,a+pi/4))
for j in range(5):
    a=pi*j*.4+.341
    ball(.58*cos(a),.58*sin(a),.026,.501,.366,.014,'FFF2CC',(0,0,a))
tube(0,0,.042,.459,.009,'FFC36A',n=32)
for j in (-1,1):tube(.146*j,.047,.052,.054,.012,'BD7650',n=10)
for j in range(5):
    a=pi+pi*(j+1)/6
    tube(cos(a)*.124,-.067+sin(a)*.095,.052,.024,.012,'BD7650',n=8)

def fruit(x,y,z,c,s=1):
    with place((x,y,z),s=(s,s,s)):
        ball(0,0,0,.14,.139,.16,c,n=10)
        ball(.059,0,.148,.093,.061,.042,'leaf',(0,-.52,0),n=8)
def basket(x,y,z,c):
    with place((x,y,z)):
        box(0,0,.125,.814,.66,.24,'lightwood')
        box(0,0,.18,.77,.63,.21,'wood')
        for m in [-1,1]:
            box(m*.37,0,.27,.064,.68,.12,'sand')
            box(0,m*.303,.27,.807,.057,.12,'sand')
        for i in [-1,0,1]:
            for j in [-1,1]:fruit(i*.229,j*.135,.341,c,.882)
        fruit(.066,0,.521,c)
def stall(paint,w):
    box(0,.946,1.264,w-.23,.25,2.5,paint,.095)
    box(0,.792,1.269,w-.43,.08,2.23,'ivory')
    for sg in [-1,1]:
        box(sg*(w/2-.214),.231,1.252,.132,1.58,2.506,paint,.032)
        box(sg*(w/2-.214),-.591,1.27,.156,.156,2.525,'wood')
        box(sg*(w/2-.214),-.591,.254,.23,.22,.51,'brass')
    box(0,.342,2.616,w+.102,1.873,.245,paint,.094)
    box(0,.38,2.762,w-.138,1.684,.121,tone(paint,1.18),.05)
    canopy(0,-.368,2.45,w+.274,(paint,'ivory'),10)
group('fruitshop')
stall('red',3.712)
panel(0,-.187,0,3.4,1.21,.674,'coral','maple')
for i,tint in enumerate(('gold','red','leaf','orange')):basket((i-1.5)*.805,-.38,.704,tint)
for i in [-1,1]:
    box(i*.832,.62,1.462,1.342,.31,.079,'maple')
    for j in range(5):fruit(i*.812+(j-2)*.211,.608,1.613,'pink' if i<0 else 'green',.766)
fruit(0,.18,3.132,'red',2.647)
for j in [-1,1]:fruit(j*.576,.209,3.01,'gold',1.848)
group('receiving')
stall('sea',3.526)
box(0,.713,1.218,2.799,.142,2.131,'deep')
for j in range(6):
    box(0,.61,1.51+.151*j,2.748,.118,.145,'metal' if j%2==1 else 'mirror',.031)
for i in range(3):
    crate((i-1)*.902,.065,.028,.83)
    if i<2:crate((i-.894)*.907,.035,.679,.766)
for sg in [-1,1]:
    box(sg*1.369,-.742,.026,.14,.723,.053,'gold')
    box(sg*1.369,-.487,.309,.147,.14,.561,'gold')
box(0,-.596,.112,2.538,.445,.184,'wood')
for i in range(-5,6):box(i*.216,-.596,.212,.195,.438,.071,'brass' if i%2 else 'inkblue',.018)
crate(0,.15,2.815,.784)
group('pricehouse')
stall('amber',3.43)
box(0,-.234,1.132,2.79,.354,1.845,'oak',.11)
box(0,-.428,1.132,2.57,.072,1.597,'spruce')
for j in range(3):
    for i in range(2):
        x=(i-.5)*1.188
        z=.617+j*.496
        tube(x-.386,-.481,z,.128,.045,['gold','red','leaf','cream','pink','orange'][j*2+i],r=(pi/2,0,0),n=12)
        box(x+.09,-.482,z+.044,.532,.027,.065,'ivory',.009)
        box(x+.021,-.482,z-.091,.386,.028,.05,'celadon',.009)
        box(x+.447,-.482,z,.123,.027,.179,'gold')
plant(-1.473,-.568,0,1.047,'cream',True)
plant(1.382,-.558,0,.859,'cream')
for i in [-1,0,1]:drink(.458*i,.322,2.809,1+i*.123,['red','orange','lime'][i+1],'teal')
group('teagate')
stall('jade2',3.837)
box(0,.689,1.204,2.994,.28,2.381,'deep')
for i in [-1,1]:
    box(i*.693,.505,1.126,1.341,.192,2.214,'maple')
    box(i*.694,.406,1.311,1.189,.127,1.682,'mirror')
    box(i*.698,.333,1.377,1.239,.054,.093,'cream')
    box(i*.411,.313,1.497,.063,.035,1.426,'cream')
    drop(i*.184,.251,1.025,.106,'brass')
    lantern(i*1.532,-.706,1.741,.751,'coral')
    plant(i*1.57,-.279,0,1.126,'ivory',True)
box(0,-.178,.04,2.427,1.04,.08,'red',.036)
box(0,-.178,.081,2.054,.677,.026,'coral',.023)
drink(0,.222,2.786,1.5,'tan','teal',True,True,True)
for sg in [-1,1]:logo(.548*sg,-.294,3.089,1.035)

# Low workbenches face the play area and leave every moving player visible.
for k,name in enumerate(['carpenter','engineer','postpier','branchdesk','clubdesk']):
    group(name)
    pigment=['wood','indigo','red','jade','berry'][k]
    panel(0,-.433,0,2.746,1.331,.608,pigment,'lightwood')
    if k==0:
        for j in range(4):
            box(-.556,-.43,.703+.125*j,1.316,.31,.128,['sand','wood'][j%2],.029,(0,0,.199*j))
        plant(.668,-.361,.652,.833,'paper',True)
        box(.222,-.659,.688,.142,.695,.13,'oak')
        box(.222,-.287,.749,.513,.171,.25,'metal')
    elif k==1:
        for i in [-1,1]:
            tube(i*.768,-.534,.839,.289,.427,'storm',.22,n=10)
            tube(i*.768,-.534,1.107,.24,.128,'amber',n=10)
            tube(i*.768,-.534,1.222,.151,.107,'mirror',n=10)
        for j in range(3):ring(0,-.457,.683+j*.088,.309,.046,'brass')
    elif k==2:
        box(0,-.396,.696,1.681,.957,.063,'ivory')
        for j in range(4):
            x=(j-1.5)*.349
            tube(x,-.435+.218*sin(j*2),.741,.19,.048,['jade','sky','amber','coral'][j],n=8)
        for i in [-1,1]:
            box(i*1.049,-.51,.941,.338,.52,.64,'red')
            box(i*1.049,-.51,1.266,.375,.576,.13,'coral')
    elif k==3:
        for j in range(3):
            x=(j-1)*.811
            box(x,-.41,.834,.623,.603,.444,'paper')
            box(x,-.41,1.089,.734,.749,.138,['teal','amber','red'][j])
            box(x,-.728,.861,.221,.036,.308,'oak')
    else:
        for j in range(4):
            x=(j-1.5)*.587
            box(x,-.415,.827,.526,.527,.356,['orange','pink','teal','violet'][j],.065)
            logo(x,-.711,.857,.439)
            ring(x,-.415,1.058,.111,.033,'brass')
group('closedstall')
for sg in (-1,1):box(.877*sg,0,.36,.118,.176,.726,'oak')
box(0,0,.529,2.054,.15,.326,'gold')
for i in range(-3,4):box(i*.288,-.079,.526,.162,.042,.317,'inkblue',.012,(0,-.459,0))
group('stockrack')
box(0,.073,.341,1.785,.759,.685,'oak',.054)
for j in range(3):
    box(0,.029,.068+.327*j,1.846,.842,.085,'maple')
for k in range(6):
    box((k%3-1)*.567,-.102,.226+(k//3)*.333,.493,.512,.248,['brown','cream','choc','coral','leaf','gold'][k],.039)
    box((k%3-1)*.567,-.363,.241+(k//3)*.333,.147,.034,.056,'ivory')
for k,color in enumerate(('C76E3B','FFF7D7','623546','FF6B72','7EBE52','FFB948')):
    group('cargo'+str(k))
    box(0,0,0,.762,.55,.48,color,.063)
    box(0,0,-.195,.784,.561,.087,'oak')
    box(0,0,.171,.792,.591,.113,'sand')
    for i in (-1,1):
        box(.286*i,0,0,.057,.592,.486,'cream',.023)
        box(.355*i,0,.004,.071,.26,.072,'oak')
    box(0,-.293,-.004,.297,.039,.235,'ivory')
    tube(0,-.317,-.004,.087,.024,color,r=(pi/2,0,0),n=12)
    for i in [-1,0,1]:
        if k==2:
            drop(i*.228,0,.24,.126,'ink')
        elif k in [0,1,4]:
            tube(i*.219,0,.226,.1,.29,color,.086,n=10)
            tube(i*.219,0,.382,.079,.066,'teal' if k==1 else 'cream',n=10)
        else:fruit(i*.219,0,.239,color,.919)
# Wearable chapter symbols and miniature keepsakes on club stands.
for j in range(4):
    group('relic'+str(j))
    tube(0,0,.066,.355,.117,'oak',.329)
    ring(0,0,.126,.311,.029,'gold')
    if j==0:
        with place((0,0,.71),r=(pi/2,0,0)):ring(0,0,0,.201,.051,'blue')
        logo(0,-.036,.69,.247)
        box(0,0,.359,.093,.098,.479,'brass')
        for z in [.22,.344]:box(.083,0,z,.181,.087,.063,'gold')
    if j==1:
        tube(0,0,.406,.292,.409,'brass',.148)
        ring(0,0,.208,.293,.038,'gold')
        with place((0,0,.691),r=(pi/2,0,0)):ring(0,0,0,.094,.024,'gold')
        ball(0,-.002,.173,.047,.047,.044,'gold')
        logo(0,-.237,.362,.392)
    if j==2:
        clockface(0,0,.473,.74)
    if j==3:lantern(0,0,.572,.919,'coral')

# Community projects. Keep their footprints clear of the two long player lanes.
group('fruitcart')
panel(0,0,.263,1.617,.801,.473,'berry','lightwood')
for j in [-1,1]:
    tube(j*.587,-.402,.233,.242,.116,'oak',r=(pi/2,0,0),n=12)
    tube(j*.587,-.474,.232,.128,.045,'brass',r=(pi/2,0,0),n=12)
    basket(j*.394,0,.764,'red' if j==1 else 'orange')
    stick((j*.703,.289,.747),(j*.703,.289,1.949),.043,'oak')
canopyline(0,.01,1.912,1.851,'berry')
group('lockers')
box(0,0,.817,1.464,.924,1.651,'pine',.1)
for k in range(6):
    x=(k%2-.5)*.668;z=k//2*.508+.308
    box(x,-.478,z,.612,.054,.453,['teal','jade2'][k%2],.042)
    box(x,-.51,z+.104,.215,.038,.083,'paper')
    box(x+.131,-.53,z-.078,.14,.055,.073,'brass')
plant(.216,0,1.633,.765,'paper',True)
group('postoffice')
tube(0,0,.164,.494,.322,'wine',.429)
tube(0,0,.84,.414,1.179,'red',.435)
tube(0,0,1.496,.502,.155,'berry')
ball(0,0,1.552,.471,.477,.215,'red')
box(0,-.419,1.161,.579,.073,.165,'wine')
box(0,-.438,1.269,.632,.202,.06,'gold')
box(0,-.411,.723,.437,.072,.337,'ivory')
for j in [-1,1]:stick((j*.199,-.454,.862),(0,-.454,.708),.026,'red',6)
group('icebarge')
box(0,0,.299,1.633,.973,.593,'sea',.138)
box(0,0,.596,1.67,.992,.19,'ivory',.082)
for i in range(8):
    box((i%4-1.5)*.338,(-1)**(i//4)*.211,.801,.351,.381,.376,'sky' if i%2 else 'aqua',.074,(.184*i,.167,i))
floater(0,-.51,.345,.551)
group('pinwheel')
tube(0,0,.834,.318,1.673,'cream',.232,n=10)
tube(0,0,1.746,.439,.58,'coral',0,n=10)
box(0,-.268,.424,.278,.064,.524,'sea')
group('blades')
for j in range(4):
    with place(r=(0,j*pi/2,0)):
        box(.459,0,0,.809,.106,.075,'oak')
        box(.576,-.02,.112,.578,.103,.188,'gold' if j%2 else 'ivory')
drop(0,-.068,0,.172,'red')
group('beacon')
for i in range(6):
    tube(0,0,.132+i*.246,.453-.04*i,.248,'red' if i%2 else 'cream',.413-.04*i)
tube(0,0,1.5,.351,.098,'navy')
tube(0,0,1.819,.228,.527,'lamp')
tube(0,0,2.156,.367,.359,'red',.029)
group('expresscart')
box(0,0,.307,1.572,.78,.175,'brass')
for j in (-1,1):
    tube(j*.537,-.397,.183,.179,.139,'ink',r=(pi/2,0,0),n=10)
    box(j*.476,0,.683,.63,.597,.623,'pink' if j==1 else 'blue',.079)
    box(j*.476,0,.694,.114,.616,.628,'cream')
    box(j*.476,0,1.012,.278,.131,.099,'oak')
stick((.742,0,.319),(.83,0,1.397),.057,'brass')
stick((.83,-.35,1.397),(.83,.35,1.397),.054,'ink')
group('minitrain')
box(0,0,.335,1.69,.804,.323,'red')
for j in (-1,0,1):
    tube(j*.54,-.419,.24,.232,.153,'ink',r=(pi/2,0,0))
    tube(j*.54,-.519,.24,.143,.06,'gold',r=(pi/2,0,0))
box(-.51,0,.863,.57,.743,1.143,'spruce')
box(-.51,-.397,1.072,.407,.068,.4,'sky')
box(-.514,0,1.455,.777,.891,.134,'red')
tube(.224,0,.769,.335,.916,'sea',r=(0,pi/2,0))
tube(.44,0,1.159,.132,.39,'ink',.183)
group('brazier')
tube(0,0,.587,.48,1.187,'brick',.363)
for z in (.138,.936,1.207):ring(0,0,z,.482-z*.08,.057,'brass')
box(0,-.427,.553,.494,.086,.472,'amber')
for i in (-1,0,1):box(i*.161,-.484,.557,.053,.044,.492,'oak')
tube(0,0,1.557,.169,.71,'inkblue',n=12)
tube(0,0,1.898,.248,.123,'brass')
group('lampgate')
for j in (-1,1):box(j*.715,0,1.01,.112,.112,2.01,'wine')
box(0,0,2.021,1.951,.254,.176,'red')
for j in (-1,0,1):lantern(.489*j,-.061,1.37+.19*(j%2),.777,'coral' if j else 'amber')
group('firetower')
crate(0,0,0,1.113)
for i in [-1,0,1]:
    x=.312*i
    tube(x,0,1.081,.147,.694,'red' if i else 'jade')
    tube(x,0,1.581,.224,.331,'gold',0)
    logo(x,-.144,1.079,.337)
group('tealodge')
panel(0,0,0,1.713,.914,.618,'cranberry','sand')
for j in [-1,1]:box(.727*j,0,1.239,.108,.122,1.273,'wine')
canopyline(0,0,1.842,1.882,'coral')
for j in [-1,0,1]:drink(.496*j,0,.654,.891,['pink','tan','lime'][j+1],'pine')

# Relics are modelled with independent display stands so they can rotate gently.
group('medalstand')
tube(0,0,.077,.622,.146,'oak',.603,n=40)
tube(0,0,.462,.523,.723,'jade2',.498,n=40)
for k in range(16):
    a=k*pi/8
    with place((.506*sin(a),-.506*cos(a),.443),r=(0,0,a)):
        box(0,0,0,.043,.049,.556,'celadon',.019)
ring(0,0,.141,.566,.045,'brass',40)
ring(0,0,.763,.534,.048,'brass',40)
tube(0,0,.852,.611,.117,'lightwood',.599,n=40)
tube(0,0,.928,.557,.064,'cream',.559,n=40)
box(0,-.541,.456,.372,.085,.323,'brass',.04)
box(0,-.588,.458,.317,.036,.266,'ivory',.03)
logo(0,-.621,.455,.434)

group('medalflag')
stick((0,0,0),(0,0,2.96),.045,'oak')
tube(0,0,.061,.211,.122,'brass')
ball(0,0,2.953,.104,.104,.104,'gold')
box(.365,0,2.21,.737,.041,.998,'ivory',.019)
box(.372,-.033,2.21,.657,.039,.913,'coral',.019)
for sg in (-1,1):box(.365,.006,2.207+.48*sg,.729,.066,.044,'brass')
logo(.365,-.073,2.344,.869)
for i in (-1,0,1):pearl(.36+i*.112,-.06,1.93,.029,'cream')
for i in [-1,1]:
    stick((.37+i*.226,-.01,1.712),(.37+i*.226,-.01,1.593),.025,'gold')
    ball(.37+i*.226,-.01,1.595,.045,.045,.063,'gold')

group('airmail')
box(0,0,0,.411,.076,.287,'cream',.026)
for j in [-1,1]:
    stick((j*.196,-.046,.123),(0,-.046,-.031),.014,'oak',8)
    stick((j*.192,-.043,-.123),(j*.076,-.043,.029),.012,'lightwood',8)
    for i in range(3):box(.18*j,-.042,-.099+.076*i,.026,.011,.041,'red' if i!=1 else 'blue',.004)
pearl(0,-.061,-.034,.039,'red')

# Individual wearables follow the same animated head mount as the four examiners.
group('blackcap')
tube(0,0,.018,.458,.063,'251F34',.464,n=32)
ring(0,0,.009,.449,.012,'57435A',32)
tube(0,0,.182,.311,.317,'382F44',.266,n=32)
ball(0,0,.316,.272,.264,.073,'382F44',n=20)
tube(0,0,.127,.314,.103,'A14350',.305,n=32)
box(.157,-.271,.123,.094,.037,.083,'gold',.012,(0,0,.44))
# Light paw emblem instead of text
for j in [-1,0,1]:oval(-.076+j*.054,-.303,.266-.015*abs(j),.023,.029,'ivory')
oval(-.076,-.303,.212,.053,.039,'ivory')
group('postpin')
box(0,0,0,.227,.04,.156,'ivory',.018)
for j in [-1,1]:stick((0,-.026,-.018),(j*.108,-.026,.062),.008,'berry',6)
pearl(0,-.029,-.019,.022,'berry')

group('mangohead')
ball(0,0,.012,.292,.265,.225,'gold',r=(.052,-.292,0),n=18)
ball(-.13,0,.193,.161,.075,.063,'leaf',r=(0,.363,0))
ball(.088,0,.199,.138,.062,.041,'lime',r=(0,-.29,0))
for j in [-1,1]:oval(j*.042,-.259,.023,.016,.019,'ink')
group('headset')
with place((0,0,-.29),r=(pi/2,0,0)):
    ring(0,0,0,.49,.031,'inkblue')
for j in [-1,1]:
    tube(j*.47,0,-.306,.169,.143,'berry',r=(0,pi/2,0),n=20)
    tube(j*.549,0,-.306,.123,.05,'gold',r=(0,pi/2,0),n=20)
    with place((j*.58,0,-.305),r=(0,0,j*pi/2)):logo(0,0,0,.293)
stick((-.477,-.022,-.32),(-.362,-.535,-.461),.017,'inkblue')
ball(-.339,-.538,-.485,.077,.054,.059,'inkblue')

group('artcap')
ball(0,0,.052,.349,.306,.132,'E36A49',r=(0,.167,0),n=20)
ball(0,0,.181,.04,.04,.037,'berry')
stick((.12,0,.01),(.429,.023,.341),.025,'gold')
ball(.44,.025,.366,.045,.045,.084,'teal',r=(0,.619,0))
for j,c in enumerate(['cream','sky','gold']):oval(-.17+j*.071,-.26,.076-.026*j,.029,.031,c)
group('postcap')
tube(0,0,.029,.292,.137,'pine',.348)
ball(0,0,.098,.363,.353,.091,'teal',n=20)
ball(0,-.23,-.039,.285,.221,.041,'inkblue',n=20)
box(0,-.336,.046,.136,.024,.092,'cream',.018)
for j in [-1,1]:stick((0,-.352,.033),(.062*j,-.353,.085),.008,'berry',6)
group('guestbell')
tube(0,0,.054,.348,.098,'oak',.335)
ring(0,0,.107,.327,.027,'gold')
ball(0,0,.121,.291,.291,.224,'brass',n=20)
stick((0,0,.33),(0,0,.421),.035,'choc')
tube(0,0,.434,.096,.034,'red')
logo(0,-.287,.158,.39)
