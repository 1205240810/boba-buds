"""Bake the game's font subset, sign lettering and vector HUD sprites into a shared portable atlas."""
from PIL import Image,ImageDraw,ImageFont
from pathlib import Path
import math,struct
root=Path(__file__).resolve().parents[1]
assets=root/'Game'/'Art'
atlas=Image.new('RGBA',(3072,4096),(255,255,255,0))
rows=[];x=y=pad=2;maxh=0
def pack(i,img,adv=0):
    global x,y,maxh
    w,h=img.size
    if x+w+pad>=atlas.width:x=2;y+=maxh+4;maxh=0
    if y+h>=atlas.height:raise RuntimeError('atlas overflow')
    atlas.paste(img,(x,y))
    rows.append((i,x,y,w,h,adv));maxh=max(maxh,h);x+=w+4
font=ImageFont.truetype(str(root/'.tools/Noto.ttf'),48)
font.set_variation_by_axes([750])
letter=ImageFont.truetype(str(root/'.tools/Kuaile.ttf'),184)
ink='#442D32';teal='#1EB49D';deep='#196A64';gold='#FFC443';cream='#FFF4DB';pink='#FF8CA5';red='#F96655';snow='#FFFFFF'
def drawlogo():
    im=Image.new('RGBA',(1130,415));d=ImageDraw.Draw(im)
    def text(p,s,f,c,b,edge):
        d.text(p,s,font=f,anchor='mm',fill=c,stroke_width=b,stroke_fill=edge)
    # thick offset outline like hand-lettered enamel signage
    for offset,b,c in [(28,29,ink),(12,27,ink),(0,24,cream),(0,13,ink),(0,5,None)]:
        for j,a in enumerate('摇摇茶社'):
            text((177+j*209,152+[9,-11,-17,3][j]+offset),a,letter,c or [gold,gold,'#6FDFB9','#6FDFB9'][j],b,c or [gold,gold,'#6FDFB9','#6FDFB9'][j])
    d.rounded_rectangle((200,269,881,394),radius=64,fill=ink,outline=cream,width=10)
    sub=ImageFont.truetype(str(root/'.tools/Noto.ttf'),47);sub.set_variation_by_axes([900])
    text((540,325),'海风合伙人  ·  BOBA',sub,cream,1,cream)
    for cx,cy,r in [(893,254,28),(968,204,37),(1002,124,21),(175,308,21),(117,304,12)]:
        d.ellipse((cx-r,cy-r,cx+r,cy+r),fill=ink,outline=cream,width=5)
        d.ellipse((cx-r*.49,cy-r*.54,cx-r*.09,cy-r*.16),fill=snow)
    for j in (-1,1):
        cx=540+j*283
        star=[(cx+math.cos(t*math.pi/4)*(26 if t%2==0 else 9),331+math.sin(t*math.pi/4)*(30 if t%2==0 else 10)) for t in range(8)]
        d.polygon(star,fill=gold)
    pack(-100,im)
drawlogo()
def icon(i):
    im=Image.new('RGBA',(384,384));d=ImageDraw.Draw(im)
    def q(coords):return tuple(round(t*4) for t in coords)
    def e(x,y,a,b,c,o=ink,w=4):d.ellipse(q((x-a,y-b,x+a,y+b)),fill=c,outline=o,width=w*4)
    def box(x,y,w,h,r,c,o=ink,b=4):d.rounded_rectangle(q((x,y,x+w,y+h)),radius=r*4,fill=c,outline=o,width=b*4)
    def line(p,c=ink,w=4):d.line(q(p),fill=c,width=w*4,joint='curve')
    def poly(p,c,o=ink,w=4):
        d.polygon(q(p),fill=c)
        if o:line(p+p[:2],o,w)
    def check(x,y,s,c,w=7):line([x-s,y,x-s*.22,y+s*.72,x+s,y-s*.76],c,w)
    if i==0:e(48,48,48,48,snow,None)
    elif i==1:
        e(48,51,38,39,'#F58A2E');e(48,45,38,37,gold);e(48,45,27,26,'#FFB32A','#FFE894',4)
        line([35,31,48,45,60,31],ink,5);line([48,44,48,65],ink,6);line([34,47,62,47],ink,4);line([34,55,62,55],ink,4)
    elif i==2 or i==28:
        pts=[]
        for j in range(10):
            a=j*math.pi/5-math.pi/2;r=44 if j%2==0 else 24
            pts.extend([48+r*math.cos(a),51+r*math.sin(a)])
        poly(pts,gold if i==2 else '#D7C7AE',ink,5)
        if i==2:line([38,42,46,32,48,27],cream,5)
    elif i==3:
        box(34,5,28,15,5,teal)
        line([69,27,80,16],ink,8);e(48,54,37,37,snow);e(48,54,29,29,'#FFDF8B',None)
        line([48,30,48,54,66,61],ink,6);e(48,54,5,5,red,None)
    elif i==4:
        box(18,11,61,78,9,snow);box(34,5,29,14,5,gold)
        for y in [33,51,69]:
            check(34,y,7,teal,4);line([47,y,67,y],ink,4)
    elif i==5:
        poly([17,37,79,37,70,88,26,88],gold)
        for x0 in (36,49,62):line([x0,48,x0,75],ink,4)
        box(10,30,76,16,6,teal);line([29,34,40,9],ink,7);line([66,34,55,9],ink,7)
    elif i==6:
        box(14,38,68,48,6,cream);box(27,53,17,31,2,teal);box(51,53,21,18,3,'#84E1E6')
        for k in range(5):
            x=9+k*15.5;poly([x+6,14,x+15,14,x+16,39,x,39],red if k%2==0 else cream)
            e(x+8,39,8,8,red if k%2==0 else cream,ink,3)
    elif i==7:
        e(48,47,38,38,teal);e(48,47,26,37,None,cream,4)
        line([10,47,86,47],cream,4);line([18,26,78,26],cream,4);line([18,68,78,68],cream,4)
        e(48,47,38,38,None,ink,4)
    elif i==8:
        e(47,48,39,39,cream)
        d.text((189,173),'?',fill=ink,font=ImageFont.truetype(str(root/'.tools/Kuaile.ttf'),270),anchor='mm',stroke_width=5,stroke_fill=ink)
    elif i==9:line([22,22,74,74],ink,11);line([22,74,74,22],ink,11)
    elif i==10:
        box(19,39,59,47,9,'#F6C355')
        d.arc(q((27,7,69,62)),180,360,fill=ink,width=7*4)
        e(48,59,8,8,ink);line([48,59,48,74],ink,7)
    elif i in (11,12):
        poly([9,36,25,36,48,17,48,79,25,59,9,59],gold)
        if i==11:
            for k in (19,33):d.arc(q((51-k,48-k,51+k,48+k)),-49,49,fill=ink,width=6*4)
        else:line([60,34,85,61],red,7);line([60,61,85,34],red,7)
    elif i==13:
        poly([22,13,22,83,83,48],cream,ink,6)
    elif i==14:
        for k in (-1,1):box(37+k*17,15,21,66,6,red)
    elif i==15:check(47,49,32,deep,11)
    elif i==16:
        for j in range(6):
            a=j*math.pi/3;e(48+25*math.sin(a),48+25*math.cos(a),16,16,cream)
        e(48,48,21,21,gold)
    elif i==17:
        line([49,14,15,48,49,81],ink,9);line([16,48,86,48],ink,9)
    elif i==18:
        box(10,15,76,55,15,snow)
        poly([25,68,25,87,46,68],snow)
        for k in range(3):e(30+k*18,42,5,5,teal,None)
    elif i==19:
        box(20,17,56,59,7,gold);box(29,3,39,15,3,snow);box(11,66,74,19,5,teal)
        for a in range(3):
            for b in range(2):box(28+a*15,29+b*15,10,10,3,ink,None)
    elif i in range(20,26):
        k=i-20
        if k==0:
            box(15,27,65,53,13,'#D28042');box(19,16,57,17,5,'#FED793')
            e(48,51,16,14,cream);e(43,48,5,3,teal,None)
        if k==1:
            poly([22,30,35,9,63,9,76,30,76,85,22,85],cream);box(20,30,58,51,4,'#8DDEF2');e(49,55,16,17,snow,None);line([32,10,64,10],ink,6)
        if k==2:
            for a,b in [(48,28),(25,62),(69,62)]:
                e(a,b,21,21,'#643E3D');e(a-6,b-6,5,4,cream,None)
        if k==3:
            e(48,48,33,36,red);poly([48,32,23,22,34,9,48,17,59,7,72,21],'#84CA58')
            for a,b in [(32,41),(50,47),(65,42),(39,63),(55,66)]:e(a,b,2,4,cream,None)
        if k==4:
            e(41,53,29,32,'#ACD66D');e(62,32,20,24,'#84C45C');line([25,77,66,23],deep,5);line([44,53,31,35],deep,4)
        if k==5:
            e(50,51,29,36,gold);e(32,22,22,11,'#95D168');e(59,59,8,14,'#FF9B33',None)
    elif i==26:
        for a in (-1,1):
            e(48+a*19,40,15,18,cream)
            box(11 if a<0 else 47,53,38,27,12,teal if a<0 else pink)
    elif i==27:
        poly([19,29,78,29,69,87,28,87],'#F1BB73')
        line([57,22,66,3],ink,8);box(13,21,71,16,7,teal)
        for a,b in [(38,73),(51,66),(61,75)]:e(a,b,5,5,ink,None)
    elif i==29:
        box(18,12,61,73,8,teal);box(31,10,32,12,4,snow);box(27,59,42,21,6,cream);line([27,34,67,34],cream,5)
    elif i==30:poly([52,6,17,53,42,53,35,89,80,36,54,36],gold,ink,5)
    elif i==31:poly([6,21,90,21,48,81],gold,ink,7)
    elif i==32:
        poly([48,87,12,49,9,30,18,14,35,12,48,25,61,12,79,14,88,30,85,49],red,ink,5)
        line([20,32,25,24,32,24],cream,5)
    elif i==33:
        poly([7,21,32,9,63,22,86,10,86,75,64,87,32,74,7,86],cream)
        line([32,9,32,74],ink,4);line([64,22,64,87],ink,4);line([15,57,28,38,56,61,76,38],teal,7)
        e(73,35,11,11,red)
    elif i==34:
        poly([13,29,47,10,82,26,84,66,48,85,13,68],'#91DDF4')
        poly([13,29,47,10,82,26,47,45],'#D2FBFF')
        line([47,44,48,85],ink,4);line([26,44,26,59],snow,6)
    elif i==35:
        box(26,24,44,33,5,snow);box(43,9,18,18,5,red)
        poly([8,49,87,49,75,75,26,75],red)
        for j in [0,1,2]:e(34+j*14,36,4,4,teal,None)
        line([9,79,25,74,41,81,57,74,71,81,88,74],deep,6)
    elif i==36:
        box(18,7,60,69,15,teal);box(23,17,50,27,8,snow)
        for sg in (-1,1):
            e(48+sg*15,59,6,6,gold);line([48+sg*14,74,48+sg*24,88],ink,6)
        line([29,84,67,84],ink,4)
    elif i==37:
        box(7,52,82,27,13,'#849AA7');box(24,12,46,37,5,'#F9AD64');box(42,13,9,14,2,cream,None)
        for j in range(4):e(19+j*19,65,6,6,cream)
    elif i==38:
        for j in range(5):
            a=j*math.pi*.4-math.pi*.5
            e(48+math.cos(a)*24,48+math.sin(a)*24,19,19,pink)
        e(48,48,17,17,gold)
    elif i==39:
        line([17,78,73,20],ink,21);line([17,78,73,20],gold,12)
        box(20,16,44,22,4,'#7FC8D9');box(54,10,21,35,4,'#81B9CC')
    elif i==40:
        box(12,22,72,60,8,cream);poly([13,22,84,22,48,56],snow)
        e(48,57,12,12,red)
    elif i==41:
        box(11,23,51,45,6,'#F5B76E');box(59,38,28,30,5,gold)
        for x in [26,68]:e(x,70,11,11,ink);e(x,70,5,5,cream,None)
    elif i==42:
        poly([15,34,35,15,48,28,61,15,82,34,74,52,67,45,67,83,29,83,29,45,21,52],teal)
        e(48,53,10,10,gold)
    elif i==43:
        box(20,31,56,43,18,red);box(38,9,20,21,5,gold)
        e(48,51,15,15,cream);line([48,74,48,88],gold,6)
    if i==27:im.resize((256,256),Image.Resampling.LANCZOS).save(assets/'cup.png')
    pack(-i,im.resize((96,96),Image.Resampling.LANCZOS))
for i in range(44):icon(i)
chars={chr(x) for x in range(32,127)}
for file in (root/'Game').rglob('*.cs'):chars.update(a for a in file.read_text(encoding='utf8') if ord(a)>=128 and ord(a)<65536)
for c in sorted(chars):
    adv=round(font.getlength(c));w=adv+8
    im=Image.new('RGBA',(w,64),(255,255,255,0));d=ImageDraw.Draw(im)
    d.text((w/2,28.5),c,anchor='mm',font=font,fill=snow)
    pack(ord(c),im,adv)
atlas.save(assets/'bakery.png',compress_level=6)
with open(assets/'glyphs.bin','wb') as f:
    f.write(struct.pack('<i',len(rows)))
    for row in rows:f.write(struct.pack('<iHHHHH',*row))
print('Glyphs and sprites:',len(rows),'rows used',y+maxh)
