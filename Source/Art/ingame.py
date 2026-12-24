"""The animation's scene: one small colony, put together from base game and mod textures by the game's own drawing rules.

Positions are in map cells from the top left. Sizes, offsets, colours and layers come from the game's defs and code.
"""
import math,os,random
from PIL import Image,ImageChops,ImageDraw,ImageFont
import base_game
C=40; COLS,ROWS=16,9; W,S=C*COLS,C*ROWS
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
SUN=(.45,.9); SHADE=.27 # where a one-cell-high shadow ends, and how dark a clear day's shadow is
SPEED=4.6 # cells per second, a healthy human's
FACES=("south","north","east")
HUM="Things/Pawn/Humanlike/"
PEOPLE=dict( # body, skin, hair, hair colour, shirt, shirt colour, coat, coat colour
    colonist=("Female",(249,219,165),"Wavy",(105,62,38),"ShirtButton",(92,128,158),None,None),
    recruit=("Male",(130,91,48),"Shaved",(45,38,34),"ShirtBasic",(150,146,110),"Jacket",(96,104,74)),
    listener=("Thin",(242,199,140),"Mop",(150,126,84),"ShirtBasic",(158,96,82),None,None))
HEAD=dict(Male=.04,Female=.10,Thin=.09) # sideways head offset, by body
WALLS={(x,y) for x in range(11) for y in range(9) if x in(0,10) or y in(0,4,8) or(x==5 and y<4)}
DOORS={(4,4):0,(9,4):0,(10,7):1} # 1: in a wall that runs up and down
WALLS-=set(DOORS)
LISTENING,RADIO,TOWER=(2.5,1.5),(7.5,1.5),(13.5,2.5)
WOOD=(133,97,67)
TERRAIN="Terrain/Surfaces/"

def names():
    n=[TERRAIN+t for t in("Soil","Concrete","WoodFloor")]+["Things/Plant/Grass/Grass"+x for x in "AB"]
    n+=["Things/Building/Linked/Wall/Wall_Atlas_Bricks","Things/Building/Door/DoorSimple_Mover","Things/Special/DropPod","Things/Skyfaller/SkyfallerShadowDropPod","Things/Item/Resource/Silver/Silver_c","Things/Mote/DustPuff"]
    n+=["UI/Overlays/"+x for x in("SelectionBracket","GrayTextBG")]+["UI/Letters/LetterUnopened","UI/Widgets/DesButBG","UI/Developer/CheckOn","UI/Developer/CheckOff","UI/Cursors/CursorCustom","UI/Icons/QuestionMark"]
    n+=["Things/Building/Furniture/"+x for x in("Table2x2_north","DiningChair_east","DiningChair_north","LampStanding")]
    for b,_,hair,_,shirt,_,coat,_ in PEOPLE.values():
        for f in FACES: n+=[HUM+"Bodies/Naked_%s_%s"%(b,f),HUM+"Heads/%s/%s_Average_Normal_%s"%((("Female" if b=="Female" else "Male"),)*2+(f,)),HUM+"Hairs/%s_%s"%(hair,f)]+[HUM+"Apparel/%s/%s_%s_%s"%(a,a,b,f) for a in(shirt,coat) if a]
    return n
def tint(im,col):
    """What the game's shaders do with a thing's colour: multiply."""
    a=im.getchannel("A"); r=ImageChops.multiply(im.convert("RGB"),Image.new("RGB",im.size,tuple(col))); r.putalpha(a); return r
def fade(im,a):
    if a>=1: return im
    im=im.copy(); im.putalpha(im.getchannel("A").point(lambda v:int(v*max(0,a)))); return im
def size(im,w,h=None): return im.resize((max(1,round(w*C)),max(1,round((h or w)*C))),Image.LANCZOS)
def put(im,sp,x,y):
    """Pastes a sprite centred on a map position."""
    X,Y=round(x*C-sp.width/2),round(y*C-sp.height/2); l,t=max(0,-X),max(0,-Y); r,b=min(sp.width,W-X),min(sp.height,S-Y)
    if r>l and b>t: im.alpha_composite(sp.crop((l,t,r,b)),(X+l,Y+t))
def shadow(im,x,y,w,h,tall,clip=None):
    """A box's sun shadow: its footprint, swept along the light."""
    Q=3; m=Image.new("L",(W*Q,S*Q)); d=ImageDraw.Draw(m); a,b=x-w/2,y-h/2; c,e=x+w/2,y+h/2; dx,dy=SUN[0]*tall,SUN[1]*tall
    d.polygon([(px*C*Q,py*C*Q) for px,py in((a,b),(c,b),(c+dx,b+dy),(c+dx,e+dy),(a+dx,e+dy),(a,e))],fill=int(255*SHADE)); m=m.resize((W,S),Image.BOX)
    if clip: k=Image.new("L",(W,S)); k.paste(m.crop(clip),clip[:2]); m=k
    k=Image.new("RGBA",(W,S),(0,0,0,255)); k.putalpha(m); im.alpha_composite(k)
class Route:
    """A walk from cell to cell at walking speed, turned the way the game turns pawns: sideways on any diagonal."""
    def __init__(s,*cells):
        s.p=[(x+.5,y+.5) for x,y in cells]; s.d=[math.dist(a,b) for a,b in zip(s.p,s.p[1:])]; s.time=sum(s.d)/SPEED
    def at(s,t):
        g=max(0,t)*SPEED
        for a,b,n in zip(s.p,s.p[1:],s.d):
            if g<n: return (a[0]+(b[0]-a[0])*g/n,a[1]+(b[1]-a[1])*g/n),("east" if b[0]>a[0] else "west") if a[0]!=b[0] else ("south" if b[1]>a[1] else "north")
            g-=n
        return s.p[-1],None

class Colony:
    def __init__(s):
        base_game.fetch(names(),("Arial_medium.ttf","Calibri_tiny.TTF")); L=base_game.load; font=lambda n,z:ImageFont.truetype(os.path.join(base_game.CACHE,n),z)
        s.small,s.medium,s.tiny=font("Arial_medium.ttf",14),font("Arial_medium.ttf",20),font("Calibri_tiny.TTF",13)
        mod=lambda p:Image.open(os.path.join(ROOT,"Textures",p)).convert("RGBA")
        s.question=L("UI/Icons/QuestionMark"); s.lamp=mod("Things/Building/RR_TowerLightGlow.png"); s.icon=lambda n:mod("UI/Commands/RR_%s.png"%n); s.people={}; s.gray=L("UI/Overlays/GrayTextBG")
        for n,p in PEOPLE.items():
            for f in FACES: s.people[n,f]=s.person(f,*p)
            s.people[n,"west"]=s.people[n,"east"].transpose(Image.FLIP_LEFT_RIGHT)
        s.mover=size(tint(L("Things/Building/Door/DoorSimple_Mover"),WOOD),1); s.puff=L("Things/Mote/DustPuff")
        s.pod=size(L("Things/Special/DropPod"),1.9); s.podshade=L("Things/Skyfaller/SkyfallerShadowDropPod"); s.silver=size(L("Things/Item/Resource/Silver/Silver_c"),1)
        s.bracket=size(L("UI/Overlays/SelectionBracket"),1); s.unopened=L("UI/Letters/LetterUnopened").resize((38,30),Image.LANCZOS); s.button=L("UI/Widgets/DesButBG").resize((75,75),Image.LANCZOS); s.checks=[L("UI/Developer/Check"+x).resize((24,24),Image.LANCZOS) for x in("Off","On")]; s.cursor=L("UI/Cursors/CursorCustom").resize((32,32),Image.LANCZOS)
        s.ground(L,mod)
    def person(s,face,body,skin,hair,haircol,shirt,shirtcol,coat,coatcol):
        """One pawn seen from one side, on a 2.5-cell canvas centred on it."""
        L=base_game.load; im=Image.new("RGBA",(round(2.5*C),)*2); dx=HEAD[body] if face=="east" else 0; sex="Female" if body=="Female" else "Male"
        wear=lambda a,c:(tint(L(HUM+"Apparel/%s/%s_%s_%s"%(a,a,body,face)),c),0,0)
        top=[(tint(L(HUM+"Heads/%s/%s_Average_Normal_%s"%(sex,sex,face)),skin),dx,-.34),(tint(L(HUM+"Hairs/%s_%s"%(hair,face)),haircol),dx,-.34)]
        lay=[(tint(L(HUM+"Bodies/Naked_%s_%s"%(body,face)),skin),0,0),wear(shirt,shirtcol)]; outer=[wear(coat,coatcol)] if coat else []
        for t,x,y in lay+(top+outer if face=="north" else outer+top): # seen from behind, a coat's collar covers the head
            t=size(t,1.5); im.alpha_composite(t,(round(im.width/2+x*C-t.width/2),round(im.height/2+y*C-t.height/2)))
        return im
    def ground(s,L,mod):
        """Everything that never moves."""
        im=Image.new("RGBA",(W,S)); R=random.Random(8)
        def terrain(n,x0,y0,x1,y1,col): t=tint(L(TERRAIN+n).resize((16*C,)*2,Image.LANCZOS),col); im.paste(t.crop((x0*C,y0*C,x1*C,y1*C)),(x0*C,y0*C)) # a terrain texture spans 16 cells
        terrain("Soil",0,0,16,9,(255,255,255)); terrain("Concrete",0,0,11,9,(140,140,140)); terrain("WoodFloor",1,5,10,8,(108,78,55))
        G=[L("Things/Plant/Grass/Grass"+x) for x in "AB"]
        for y in range(ROWS):
            for x in range(11,COLS):
                if R.random()<.45 or(12<=x<=14 and y<=3): continue
                z=R.uniform(.4,.6); g=R.choice(G)
                for i in R.sample(range(9),R.randint(4,9)): q=size(g,z); put(im,q.transpose(Image.FLIP_LEFT_RIGHT) if R.random()<.5 else q,x+(i%3+.5)/3+R.uniform(-.1,.1),y+(i//3+.5)/3+R.uniform(-.1,.1))
        # darker floor along walls
        e=Image.new("L",(W,S)); P=e.load()
        for Y in range(S):
            for X in range(W):
                x,y=X//C,Y//C; fx,fy=(X+.5)/C,(Y+.5)/C; d=.45
                if (x,y) in WALLS: continue
                for i in(-1,0,1):
                    for j in(-1,0,1):
                        a,b=x+i,y+j
                        if (a,b) in WALLS: d=min(d,math.hypot(max(a-fx,0,fx-a-1),max(b-fy,0,fy-b-1)))
                P[X,Y]=int(60*(1-d/.45))
        k=Image.new("RGBA",(W,S),(0,0,0,255)); k.putalpha(e); im.alpha_composite(k)
        for y in range(ROWS):
            if (10,y) in WALLS: shadow(im,10.5,y+.5,1,1,.55,(11*C,0,W,S))
        shadow(im,*TOWER,2.7,2.6,.8); s.floor=im.copy() # what shows behind an open door
        A=tint(L("Things/Building/Linked/Wall/Wall_Atlas_Bricks"),(105,95,97)); at=A.width; cut=lambda u,v,w:A.crop((round(u*at),round((1-v-w)*at),round((u+w)*at),round((1-v)*at)))
        for x,y in sorted(WALLS,key=lambda q:q[1]):
            N,E,Z,V=[(x+i,y+j) in WALLS for i,j in((0,-1),(1,0),(0,1),(-1,0))]; i=N+2*E+4*Z+8*V
            put(im,size(cut(i%4*.25+1/32,i//4*.25+1/32,.1875),1),x+.5,y+.5)
        for x,y in WALLS: # the solid middle where four walls meet
            for i in(-1,1):
                for j in(-1,1):
                    if {(x+i,y),(x,y+j),(x+i,y+j)}<=WALLS: put(im,Image.new("RGBA",(C//2,C//2),A.getpixel((round(.5*at),round(.4*at)))),x+.5+i*.25,y+.5+j*.25-.09)
        B=lambda n,w,h,x,y:put(im,size(n,w,h),x,y)
        for n,at in(("ListeningStation",LISTENING),("RadioStation",RADIO)): B(mod("Things/Building/RR_%s/RR_%s_north.png"%(n,n)),3,1,*at)
        B(mod("Things/Building/RR_RadioTower.png"),3,3,*TOWER)
        F=lambda n,w,x,y,flip=False:put(im,size((lambda t:t.transpose(Image.FLIP_LEFT_RIGHT) if flip else t)(tint(L("Things/Building/Furniture/"+n),WOOD)),w),x,y)
        for y in(5.5,6.5): F("DiningChair_east",1,2.5,y); F("DiningChair_east",1,5.5,y,True)
        F("Table2x2_north",4,4,6); put(im,size(L("Things/Building/Furniture/LampStanding"),1),1.5,7.5); s.bg=im

    # ---- things that change ----------------------------------------------------------------------------------------------
    def door(s,im,cell,o):
        """o: how far open, 0..1. The halves slide into the walls on either side."""
        q=Image.new("RGBA",(C,C))
        for m,d in((s.mover,-1),(s.mover.transpose(Image.FLIP_LEFT_RIGHT),1)): t=Image.new("RGBA",(C,C)); t.paste(m,(round(d*.45*o*C),0)); q.alpha_composite(t)
        im.alpha_composite(q.rotate(-90) if DOORS[cell] else q,(cell[0]*C,cell[1]*C))
    def doors(s,im,where=()):
        """Doors open for whoever is near."""
        for c in DOORS:
            d=min([math.dist((c[0]+.5,c[1]+.5),p) for p in where] or [9]); s.door(im,c,max(0,min(1,(1.35-d)/.6)))
    def pawn(s,im,who,x,y,face,name=None,outside=False):
        if outside: shadow(im,x,y+.3,.3,.4,.8)
        put(im,s.people[who,face],x,y)
        if name: s.name(im,name,x,y+.6)
    def name(s,im,t,x,y):
        w=max(20,round(s.tiny.getlength(t))); X,Y=round(x*C-w/2),round(y*C); im.alpha_composite(s.gray.resize((w+8,12)),(X-4,Y)); ImageDraw.Draw(im).text((X+w/2,Y+6),t,(230,230,230),s.tiny,"mm")
    def select(s,im,at,w,h,t):
        """Selection brackets, which snap in as the thing is clicked."""
        j=.2*max(0,1-t/.07); x,y=(w-1)/2+j,(h-1)/2+j
        for i,(a,b) in enumerate(((-x,y),(x,y),(x,-y),(-x,-y))): put(im,s.bracket.rotate(90*i),at[0]+a,at[1]+b)
    def light(s,im,p):
        """The tower's lamp glows softly, the way CompRadioTower draws it. p: how far through a blink, 0..1."""
        n=round(1.2*C); a=.8*(1-math.cos(p*2*math.pi))/2; x,y=round(TOWER[0]*C-n/2),round((TOWER[1]-.183)*C-n/2)
        g=s.lamp.resize((n,n),Image.LANCZOS).getchannel("A"); b=im.crop((x,y,x+n,y+n)).convert("RGB")
        im.paste(ImageChops.add(b,Image.merge("RGB",[g.point(lambda v,c=c:round(v*a*c)) for c in(1,.15,.1)])),(x,y))
    def pane(s,im,title,lines):
        """The inspect pane."""
        w,h=432,165; y=S-h; d=ImageDraw.Draw(im); d.rectangle((0,y,w-1,S-1),fill=(21,25,29),outline=(97,108,122)); d.text((16,y+12),title,(255,255,255),s.medium); Y=y+42
        for l in lines:
            row=""
            for word in l.split()+[None]:
                if word is None or s.small.getlength(row+" "+word)>w-32: d.text((16,Y),row,(255,255,255),s.small); Y+=20; row=word or ""
                else: row=(row+" "+word).strip()
    def command(s,im,icon,label,on=None,slot=0):
        """A button beside the inspect pane. on: its check mark, for a toggle. slot: how many buttons are to its left."""
        x,y=446+80*slot,S-89; im.alpha_composite(s.button,(x,y)); im.alpha_composite(icon.resize((64,64),Image.LANCZOS),(x+5,y+5))
        if on is not None: im.alpha_composite(s.checks[on],(x+51,y))
        rows=[""]
        for word in label.split():
            if rows[-1] and s.tiny.getlength(rows[-1]+" "+word)>75: rows.append("")
            rows[-1]=(rows[-1]+" "+word).strip()
        Y=y+87-14*len(rows); im.alpha_composite(s.gray.resize((75,14*len(rows))),(x,Y)); d=ImageDraw.Draw(im)
        for i,r in enumerate(rows): d.text((x+37,Y+7+i*14),r,(255,255,255),s.tiny,"mm")
    def menu(s,im,options,hover):
        """A float menu, pushed back inside the screen like the game does. options: icon, label, and False if it is greyed out."""
        w=max(round(s.small.getlength(o[1])) for o in options)+53; h=30; x,y=W-w-1,S-h*len(options)-1; d=ImageDraw.Draw(im)
        for i,(icon,l,*on) in enumerate(options):
            on=all(on); icon=icon if on else tint(icon,(128,128,128)); Y=y+i*h; d.rectangle((x,Y,x+w-1,Y+h),fill=(29,45,50) if i==hover else (21,25,29),outline=(97,108,122)); im.alpha_composite(icon.resize((27,27),Image.LANCZOS),(x+5,Y+2)); d.text((x+40,Y+h/2),l,(255,255,255) if on else (128,128,128),s.small,"lm")
    def point(s,im,x,y): im.alpha_composite(s.cursor.crop((0,0,min(32,W-round(x)),min(32,S-round(y)))),(round(x),round(y)))
    def letter(s,im,t,label,row,col=(120,176,216)):
        """A letter dropping into the stack on the right. row counts up from the bottom."""
        if t<0: return
        y=S-52-row*42; X=W-50; Y=round(y-max(0,1-t)*200); a=min(1,t); L=Image.new("RGBA",im.size); L.alpha_composite(fade(tint(s.unopened,col),a),(X,max(0,Y)))
        w=round(s.small.getlength(label)); cx=min(X+19,W-2-w/2); L.alpha_composite(s.gray.resize((w+12,16)),(round(cx-w/2-7),Y+15)); o=Image.new("RGBA",im.size); ImageDraw.Draw(o).text((cx,Y+22),label,(255,255,255,191),s.small,"mm"); L.alpha_composite(o); im.alpha_composite(L)
    def drop(s,im,t,x,y,land=1.0,opens=1.1):
        """A drop pod: falls in, sits for a moment, opens on its silver."""
        if t<0: return
        if t<land:
            k=(land-t)*60; d=k*k*.00721; put(im,fade(size(s.podshade,2),1-d/20),x,y); put(im,s.pod.rotate(0),x-.555*d,y-.832*d); return
        if t<land+opens: shadow(im,x,y,1.1,.8,.5); put(im,s.pod,x,y)
        else: put(im,s.silver,x,y)
        for i in range(6):
            g=t-land; R=random.Random(i+3)
            if g<1.2: a=R.uniform(0,6.28); put(im,fade(size(s.puff,1.2*(1+g*.4)),.8*(1-g/1.2)),x+math.cos(a)*(R.random()+g*.35),y+math.sin(a)*(R.random()+g*.35))
