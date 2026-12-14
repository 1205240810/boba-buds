"""An original 16-bar seaside calypso loop and short synthesized interaction sounds."""
from pathlib import Path
import math,wave,random,struct
import numpy as np
out=Path(__file__).resolve().parents[1]/'Game'/'Art'
R=32000
rng=np.random.default_rng(152)
pi=math.pi
def blank(seconds):return np.zeros(round(seconds*R),dtype=np.float64)
def note(a,start,duration,freq,level,kind='pluck',bend=0):
    t=np.arange(int(R*duration))/R
    phi=2*pi*(freq*t+.5*bend*t*t/duration)
    env=np.minimum(1,t/.007)*np.minimum(1,(duration-t)/.032)
    if kind=='pluck':v=(np.sin(phi)+.29*np.sin(phi*2.007)+.127*np.sin(phi*3.99))*np.exp(-4.3*t/duration)
    elif kind=='bell':v=(np.sin(phi)+.27*np.sin(phi*3.01)+.12*np.sin(phi*4.12))*np.exp(-3.4*t/duration)
    elif kind=='wood':v=(np.sin(phi)+.21*np.sin(phi*1.49)+.17*np.sin(phi*2.72))*np.exp(-5*t/duration)
    elif kind=='bass':v=(np.sin(phi)+.25*np.sin(phi*2))*np.exp(-2.31*t/duration)
    elif kind=='pipe':v=(np.sin(phi+np.sin(t*33)*.124)+.11*np.sin(2*phi))*(1-np.exp(-52*t))*np.exp(-1.89*t/duration)
    elif kind=='noise':
        q=rng.normal(0,1,len(t));v=(q-np.roll(q,1))*.4*np.exp(-4*t/duration)
    elif kind=='swish':
        q=rng.normal(0,1,len(t));v=np.convolve(q,np.ones(8)*.135,mode='same')*np.sin(pi*t/duration)
    else:v=np.sin(phi)
    start=round(R*start)
    idx=(np.arange(len(t))+start)%len(a);a[idx]+=v*level*env
def save(name,a):
    signal=np.int16(32760*np.tanh(a))
    with wave.open(str(out/(name+'.wav')),'wb') as w:
        w.setnchannels(1);w.setsampwidth(2);w.setframerate(R);w.writeframes(signal.tobytes())
def hz(k):return 440*2**((k-69)/12)
steps=.5
track=blank(32)
progression=[(48,[64,67,71,74]),(45,[60,64,67,71]),(41,[60,64,67,69]),(43,[59,62,65,69]),
 (48,[62,64,67,71]),(40,[59,62,67,71]),(41,[57,60,64,67]),(43,[57,62,65,69]),
 (45,[60,64,67,71]),(40,[59,62,67,71]),(41,[60,64,67,69]),(48,[59,62,64,67]),
 (38,[57,60,64,65]),(43,[59,62,65,69]),(48,[60,64,67,71]),(43,[59,62,65,69])]
tune=[[76,79,81,79,76],[72,74,76,0,72],[69,72,76,79,76],[74,0,71,74,0],
 [76,0,79,83,81],[79,76,74,0,71],[72,74,76,72,69],[67,0,71,74,0],
 [81,76,72,76,79],[83,79,76,74,0],[81,79,77,76,72],[74,76,79,76,0],
 [69,72,74,77,76],[74,71,67,71,74],[72,0,67,72,76],[74,0,71,74,0]]
for n,(bass,chord) in enumerate(progression):
    b=2*n
    for k in [0,1]:
        note(track,b+k,.178,134,.143,'wood',-85)
        note(track,b+.5+k,.152,217,.05,'wood',-49)
        note(track,b+.5+k,.086,0,.034,'noise')
        for j in [0,.286,.5,.786]:
            note(track,b+k+j,.067,0,.022 if j==0 else .012,'noise')
    for j,p in [(0,bass),(.765,bass+7),(1.5,bass+12)]:
        note(track,b+j,.72,hz(p),.148,'bass')
    for j in [.262,.756,1.25,1.758]:
        for i,p in enumerate(chord):note(track,b+j+i*.008,.294,hz(p),.057,'pluck')
    for i,p in enumerate(tune[n]):
        if not p:continue
        j=[0,.289,.759,1.026,1.506][i]
        note(track,b+j,.54,hz(p),.108 if n%4!=3 else .085,'bell' if n<8 else 'pipe')
        note(track,b+j+.173,.371,hz(p),.018,'bell')
save('lantern',track)
sfx={
'Click':[(0,.074,554,.35,'wood',120)],
'Coin':[(0,.21,987,.305,'bell',0),(.079,.4,1480,.31,'bell',0),(.147,.39,1976,.106,'bell',0)],
'Pop':[(0,.153,412,.398,'bass',552)],
'Pour':[(0,.29,0,.2,'swish',0)]+[(i*.062,.092,690-i*60,.14,'wood',280) for i in range(5)],
'Shake':[(0,.106,0,.235,'noise',0),(.033,.103,0,.25,'swish',0),(.086,.092,986,.114,'wood',-300)],
'Dash':[(0,.144,0,.344,'swish',0),(0,.119,162,.104,'bass',284)],
'Slip':[(0,.316,737,.144,'pipe',-586),(.208,.166,176,.286,'bass',-50)],
'Ding':[(0,.401,1046,.263,'bell',0),(.069,.432,1318,.218,'bell',0)],
'Finish':[(i*.125,.573,hz(k),.273,'bell',0) for i,k in enumerate([72,76,79,84,88,91])],
'Lose':[(0,.265,388,.177,'bass',-105),(.144,.379,272,.184,'pipe',-100)],
'Buy':[(0,.15,421,.31,'wood',0),(.065,.213,687,.34,'pluck',0)],
'Bell':[(0,.386,784,.25,'bell',0),(.154,.421,1046,.18,'bell',0)],
'Pass':[(0,.163,364,.255,'pipe',353)],
'Ready':[(0,.184,523,.22,'pluck',0),(.094,.29,783,.24,'pluck',0)]}
for n,notes in sfx.items():
    a=blank(max(row[0]+row[1] for row in notes)+.04)
    for row in notes:note(a,*row)
    save(n,a)
print('Rendered music +',len(sfx),'effects')
# Three distinct loopable location scores, all written for this game.
# A light pan-flute rhythm on the quay, shuffling three-beat rail music,
# and a pentatonic bell / plucked-string round under the lanterns.
def refrain(file,beat,measures,beats,sequence,melodies,feel):
    length=beat*beats*measures
    song=blank(length)
    for m in range(measures):
        offset=beat*beats*m
        root,intervals=sequence[m%len(sequence)]
        tune=melodies[m%len(melodies)]
        for i in range(beats):
            clock=offset+i*beat
            if feel=='port':
                if i in [0,2]:note(song,clock,.23,113,.12,'wood',-64)
                if i in [1,3]:note(song,clock+.013,.088,0,.075,'noise')
                note(song,clock+.58*beat,.124,327,.046,'wood',-128)
                for j,n in enumerate(intervals):
                    note(song,clock+.56*beat+.011*j,.335,hz(root+n+12),.046,'pluck')
                if i!=1:note(song,clock,.54,hz(root+([0,0,7,12][i])),.13,'bass')
            elif feel=='rail':
                if i==0:note(song,clock,.81,hz(root),.136,'bass')
                else:
                    for j,n in enumerate(intervals):note(song,clock+.011*j,.336,hz(root+n+12),.054,'pluck')
                for j in range(2):note(song,clock+.529*beat*j,.131,215+j*164,.067 if j==0 else .035,'wood',-64)
                note(song,clock+.491*beat,.066,0,.021,'noise')
            else:
                if i in (0,3):note(song,clock,.376,85,.152,'wood',-39)
                if i==0:note(song,clock,.98,hz(root),.135,'bass')
                if i==2:note(song,clock,.744,hz(root+7),.084,'bass')
                note(song,clock+.5*beat,.132,0,.019,'noise')
                for a in range(2):
                    n=intervals[(a+i*2+m)%len(intervals)]+root+12
                    note(song,clock+(.5*a)*beat,.54,hz(n),.049,'pluck')
            for a in range(2):
                k=tune[i*2+a]
                if k==0:continue
                tt=clock+a*beat*(.586 if feel in ('port','rail') else .503)
                duration=beat*(1.32 if not a else .891)
                if i*2+a<len(tune)-1 and tune[i*2+a+1]==0:duration*=1.42
                timbre=('pipe' if m%8<4 else 'bell') if feel!='fair' else ('pluck' if m<8 else 'pipe')
                note(song,tt,duration,hz(k),.098 if i%2==0 else .088,timbre)
                note(song,tt+beat*.48,duration,hz(k),.019,'bell')
                if feel=='fair' and m>=8:note(song,tt,.64,hz(k+12),.035,'bell')
    song+=np.roll(song,int(.298*R))*.083
    save(file,song)
refrain('SaltAir',.55,16,4,
 [(45,[4,7,11,14]),(42,[3,7,10,14]),(38,[4,7,11,14]),(40,[4,7,10,14]),
  (45,[4,7,11,14]),(40,[4,7,10,14]),(38,[4,7,11,14]),(40,[4,7,10,14])],
 [[73,76,78,0,76,73,71,0],[69,0,73,76,78,0,0,76],
  [74,0,73,71,69,0,71,73],[71,0,68,0,0,0,69,71],
  [73,0,76,0,81,0,80,76],[71,0,0,68,71,73,76,0],
  [74,73,71,69,66,0,69,0],[68,0,71,0,0,0,0,71]],'port')
refrain('RailWaltz',.4375,24,3,
 [(43,[4,7,11]),(40,[3,7,10]),(45,[3,7,10]),(38,[4,7,10]),
  (43,[4,7,11]),(47,[3,7,10]),(36,[4,7,11]),(38,[4,7,10])],
 [[71,0,74,71,67,0],[64,0,67,0,71,0],[72,74,76,0,72,0],[69,0,0,66,69,0],
  [71,0,74,0,79,0],[78,0,74,71,69,0],[67,0,72,0,76,0],[74,0,0,0,0,69]],'rail')
refrain('Fireflies',.5,16,4,
 [(45,[3,7,10,14]),(41,[4,7,11,14]),(43,[5,7,10,14]),(40,[3,7,10,12]),
  (45,[3,7,10,14]),(41,[4,7,11,14]),(38,[3,7,10,12]),(40,[3,7,10,12])],
 [[76,0,72,0,69,72,76,0],[79,0,76,0,72,69,0,0],
  [67,69,72,0,74,0,72,74],[76,0,0,0,0,0,72,74],
  [76,0,81,0,79,0,76,72],[74,76,72,0,69,0,67,0],
  [65,0,69,72,74,0,72,0],[71,0,67,0,64,0,0,0]],'fair')
signals={
 'Horn':[(0,.64,197,.268,'pipe',-6),(.013,.65,247,.168,'pipe',-6),(.47,.48,196,.148,'pipe',-12)],
 'Chime':[(i*.198,.684,hz(n),.276,'bell',0)for i,n in enumerate((79,74,76,83))],
 'Firework':[(0,.478,641,.079,'pipe',812),(.438,.531,94,.218,'wood',-52),(.433,.43,0,.161,'swish',0)]+[(.515+i*.074,.286,hz(n),.101,'bell',0)for i,n in enumerate((91,84,88,81,83,79))],
 'Stamp':[(0,.13,252,.35,'wood',-125),(.073,.185,513,.22,'wood',234),(.144,.222,1046,.111,'bell',0)],
 'Cheer':[(i*.054,.389,hz(n),.162,'bell',0) for i,n in enumerate((64,67,69,72,76,79,84))],
 'Storm':[(0,.773,114,.186,'wood',-72),(.024,.54,0,.144,'swish',0),(.104,.672,88,.183,'wood',-54)],
 'Sweep':[(i*.056,.102,361+i*92,.193,'wood',211) for i in range(5)],
 'Bird':[(0,.158,1581,.094,'pipe',529),(.149,.158,1842,.082,'pipe',-144)],
 # Two tactile shaker strokes, a foamy miss, a harmony and a trick catch.
 'TapLow':[(0,.208,458,.29,'wood',-102),(.013,.095,0,.13,'noise'),(.024,.17,hz(72),.116,'pluck',24)],
 'TapHigh':[(0,.191,682,.25,'wood',63),(.014,.109,0,.136,'swish'),(.041,.223,hz(79),.157,'bell',33)],
 'Fizz':[(0,.255,0,.166,'swish'),(.022,.185,494,.112,'pipe',-233),(.143,.164,338,.117,'wood',275),(.242,.138,218,.121,'wood',421)],
 'Harmony':[(i*.033,.402,hz(n),.156,'bell',0)for i,n in enumerate((69,76,81,84))]+[(0,.216,270,.207,'wood',-131)],
 'Rim':[(0,.152,241,.194,'wood',-93),(.02,.142,676,.09,'pluck',-72)],
 'Whoosh':[(0,.245,0,.19,'swish'),(.02,.236,491,.151,'pipe',748)]+[(.18+i*.07,.21,hz(n),.117,'bell',0)for i,n in enumerate((76,79,84))],
}
for n,notes in signals.items():
    a=blank(max(row[0]+row[1] for row in notes)+.04)
    for row in notes:note(a,*row)
    save(n,a)
print('Rendered 3 regional scores and',len(signals),'event cues')
# Companion music for the street bandstand, in seconds from the host count-in.
# The tin hits themselves come from the players. Bass and soft reed answers
# cue both windows even for a soloist. Keep timing aligned with StreetSession.
patterns = ((.28,.72),(.245,.605),(.376,.754),(.197,.814))
arrangements = (
    ((0,0,0,0), (48,45,41,43), (72,76,79,76,77,81,79,72), 'pluck'),
    ((0,1,0,1), (45,41,43,48), (76,81,84,81,79,74,76,72), 'pipe'),
    ((2,0,2,0), (41,43,40,45), (69,72,74,79,76,71,72,69), 'wood'),
    ((3,0,1,2), (48,43,45,48), (79,84,86,79,81,76,79,84), 'bell'),
)
for zone,(bars,roots,lead,voice) in enumerate(arrangements):
    song=blank(8.25)
    for n in range(4):
        b=1.46+n*1.58
        note(song,b,.629,hz(roots[n]),.221,'bass')
        note(song,b,.192,134,.177,'wood',-89)
        note(song,b+.79,.534,hz(roots[n]+7),.187,'bass')
        for s in range(8):
            note(song,b+s*.1975,.063,0,.033 if s%2==0 else .019,'noise')
        for j,pos in enumerate(patterns[bars[n]]):
            clock=b+pos*1.58
            k=lead[n*2+j]
            note(song,clock-.185,.148,hz(k-2),.105,voice)
            note(song,clock,.402,hz(k),.184,voice)
            note(song,clock+.022,.31,hz(k-12),.114,'pluck')
            note(song,clock+.137,.191,hz(k+12),.062,'bell')
    for i,k in enumerate((60,64,67,72)):
        note(song,7.79+.051*i,.301,hz(k),.113,'bell')
    save('StreetJam'+str(zone),song)
print('Rendered 4 street arrangements')
