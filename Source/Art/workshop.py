"""Everything on the Steam Workshop page, and the mod's preview image, drawn from the installed art's own scripts.

python3 Source/Art/workshop.py <output folder>
"""
import sys,os
from designs import *
from stations import make,D as talkshow
from PIL import Image
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
W=640
INK,PANEL,TILE,EDGE,WHITE_,SOFT,MUTE=map(rgb,("16202b","1f2b38","2a3847","3a4b5d","f3efe2","c3ccd4","8c9aa8"))
GOLDEN,SKY=AMB,CY
FLOOR,GROUND,WALL=map(rgb,("5b5d60","5d5648","2e3136"))
SHOWS={"Goodwill":"49a35c","Animosity":"c23a36","Charity":"d9a53a","Recruitment":"4a7bc8","Distress":"d9702c","Trade":"2b97a3"}

# ---- drawing helpers -------------------------------------------------------------------------------------------------
def text(k,x,y,t,z=14,col=SOFT,bold=False,al=0,a=1):
    c=k.c; c.select_font_face("Ubuntu",0,1 if bold else 0); c.set_font_size(z); w=c.text_extents(t).x_advance
    c.set_source_rgba(*col,a); c.move_to(x-w*al,y); c.show_text(t); return w
def wrap(k,x,y,w,t,z=14,col=SOFT,lead=1.38):
    """Text with *highlighted* words, broken to fit w. Returns the y after the last line."""
    c=k.c; c.set_font_size(z); hot=False; X=x
    for word in t.split():
        if word.startswith("*"): hot=True; word=word[1:]
        end=word.rstrip(".,:;)").endswith("*"); word=word.replace("*","")
        c.select_font_face("Ubuntu",0,1 if hot else 0); n=c.text_extents(word).x_advance
        if X+n>x+w: X=x; y+=z*lead
        c.set_source_rgb(*(WHITE_ if hot else col)); c.move_to(X,y); c.show_text(word); X+=n+z*.27
        if end: hot=False
    return y+z*lead
def put(k,sf,x,y,w,h=None,a=1,rot=0):
    """Draws a surface with its top left at x,y and w wide."""
    c=k.c; s=w/sf.get_width(); h=sf.get_height()*s; c.save(); c.translate(x+w/2,y+h/2); c.rotate(rot); c.scale(s,s); c.translate(-sf.get_width()/2,-sf.get_height()/2)
    c.set_source_surface(sf,0,0); c.get_source().set_filter(cairo.FILTER_BEST); c.paint_with_alpha(a); c.restore()
def tex(p): return cairo.ImageSurface.create_from_png(os.path.join(ROOT,"Textures",p))
def floor(k,x,y,w,h,col,cell,seed=1,lines=.10):
    """Ground with a faint cell grid and some speckle."""
    c=k.c; c.save(); c.rectangle(x,y,w,h); c.clip(); c.set_source_rgb(*col); c.paint(); R=random.Random(seed)
    for i in range(int(w*h/260)):
        c.set_source_rgba(*((0,0,0) if i%2 else (1,1,1)),R.uniform(.03,.09)); c.arc(x+R.uniform(0,w),y+R.uniform(0,h),R.uniform(.6,2.2),0,7); c.fill()
    c.set_source_rgba(0,0,0,lines); c.set_line_width(1); i=x+cell
    while i<x+w: c.move_to(i,y); c.line_to(i,y+h); i+=cell
    i=y+cell
    while i<y+h: c.move_to(x,i); c.line_to(x+w,i); i+=cell
    c.stroke(); c.restore()
def hull(k,x,y,w,h,cell):
    """Gravship substructure plating."""
    c=k.c; c.save(); c.rectangle(x,y,w,h); c.clip(); c.set_source_rgb(*rgb("3a4452")); c.paint(); j=0
    while j*cell<h:
        i=0
        while i*cell<w: k.r(x+i*cell+1.5,y+j*cell+1.5,cell-3,cell-3,rgb("465263") if (i+j)%2 else rgb("424d5d"),rgb("2c3541"),1.4,3); k.bolts(x+i*cell+1.5,y+j*cell+1.5,cell-3,cell-3,5,1.1,rgb("66758a")); i+=1
        j+=1
    c.restore()
def stars(k,w,h,n,seed=4):
    R=random.Random(seed)
    for i in range(n): k.c.set_source_rgba(1,1,1,R.uniform(.25,.9)); k.c.arc(R.uniform(0,w),R.uniform(0,h),R.choice((.6,.6,.9,1.4)),0,7); k.c.fill()
def waves(k,x,y,t,col,rmax=70,n=3,w=3,a0=0,a1=2*math.pi,a=.9):
    """Rings spreading from x,y. t runs 0..1 and loops."""
    for i in range(n):
        p=(t+i/n)%1; k.c.new_path(); k.c.arc(x,y,4+p*rmax,a0,a1); k.c.set_source_rgba(*col,a*(1-p)); k.c.set_line_width(w); k.c.stroke()
def steel(k,x,y,s=1):
    for dx,dy in((0,5),(9,5),(4.5,0)): k.path(x+dx*s,y+dy*s,9*s,5*s,1.2*s); k.fs(k.grad(y+dy*s,y+dy*s+5*s,LITE,STEEL),OUT,1.1*s)
def component(k,x,y,s=1):
    k.r(x+2*s,y+1*s,14*s,10*s,rgb("a9793a"),OUT,1.3*s,2*s); k.e(x+7*s,y+6*s,3*s,LITE,OUT,1.1*s); k.r(x+11*s,y+3*s,3*s,6*s,DARK,None,0,.5)
def bolt(k,x,y,s=1):
    c=k.c; c.new_path(); [c.line_to(x+a*s,y+b*s) for a,b in((7,0),(1,8),(5.4,8),(4,14),(11,5.4),(6.6,5.4),(9.4,0))]; c.close_path(); k.fs(rgb("f2c14a"),OUT,1.2*s)
def flask(k,x,y,s=1):
    c=k.c; c.new_path(); [c.line_to(x+a*s,y+b*s) for a,b in((4,0),(8,0),(8,5),(12,12),(0,12),(4,5))]; c.close_path(); k.fs(LITE,OUT,1.2*s); c.new_path(); [c.line_to(x+a*s,y+b*s) for a,b in((3,8),(9,8),(11,11.3),(1,11.3))]; c.close_path(); k.fs(SKY,None)
def silver(k,x,y,s=1):
    for dx,dy in((0,6),(9,6),(5,1)): k.r(x+dx*s,y+dy*s,10*s,5*s,rgb("dfe5ea"),OUT,1.2*s,2*s)
def pawn(k,x,y,shirt,hair,skin=rgb("e8bf9c"),face="south",s=1,style=0,phones=False,arm=None):
    """A colonist of our own: rounded body, big head. x,y is the middle of the shoulders."""
    c=k.c; c.save(); c.translate(x,y); c.scale(s,s); k.shadow(0,15,14,5,.35)
    c.new_path(); c.move_to(-9,-1); c.curve_to(-14,8,-12,16,-7,17); c.line_to(7,17); c.curve_to(12,16,14,8,9,-1); c.close_path(); k.fs(k.grad(-2,17,sh(shirt,1.12),sh(shirt,.8)),OUT,1.8)
    if arm: k.r(arm*10-3,3,6,8,skin,OUT,1.3,3)
    k.e(0,-10,9.5,skin,OUT,1.8,10.5)
    if face=="north": k.e(0,-11.5,10,hair,OUT,1.8,10.5)
    else:
        c.new_path(); c.arc(0,-11.5,10.2,math.pi*1.02,-.02*math.pi); c.curve_to(6,-15 if style else -12,-3,-16,-10,-11); c.close_path(); k.fs(hair,OUT,1.6)
        dx={"south":0,"east":3,"west":-3}[face]
        for e in(-3.4,3.4): k.e(dx+e,-8.6,1.15,OUT,None)
    if phones: c.new_path(); c.arc(0,-11,11.2,math.pi*1.02,-.02*math.pi); c.set_source_rgb(*OUT); c.set_line_width(4.4); c.stroke_preserve(); c.set_source_rgb(*sh(DARK,1.5)); c.set_line_width(2); c.stroke(); [k.r(d*10.6-2.6,-12.5,5.2,8,RED,OUT,1.4,2) for d in(-1,1)]
    c.restore()
def save(k,name): k.save(os.path.join(OUTD,name)); Image.open(os.path.join(OUTD,name)).convert("RGB").quantize(256,dither=Image.Dither.NONE).save(os.path.join(OUTD,name),optimize=True)

# ---- art ---------------------------------------------------------------------------------------------------------------
def art():
    return dict(booth=booth("A",3,"north",4).sf,tower=tower("A",3,3).sf,db=database("C",4).sf,station=make(talkshow,"north",3).sf,
        gbooth=booth("C",2,"north",4,True).sf,gtower=tower("A",2,4,True).sf,gstation=station("C",1,"north",3,True).sf,
        console=cairo.ImageSurface.create_from_png(os.path.join(ROOT,"Source/Art/base_game/CommsConsole_south.png")),**{n:tex("Things/Item/RR_Show_%s.png"%n) for n in SHOWS})

# ---- banners and cards -------------------------------------------------------------------------------------------------
def banner(name,title,sub,col):
    k=K(W,46); k.c.set_source_rgb(*INK); k.c.paint(); k.r(0,0,W,46,k.grad(0,46,PANEL,INK),None,0,0); k.r(0,0,6,46,col,None,0,0); k.r(0,43,W,3,sh(col,.7),None,0,0)
    w=text(k,20,31,title,25,WHITE_,True); text(k,20+w+14,31,sub,14,MUTE)
    k.c.save(); k.c.rectangle(0,0,W,43); k.c.clip(); waves(k,W-30,23,.2,col,60,4,2.5,a=.8); k.e(W-30,23,4.5,col,None); k.c.restore(); save(k,name)
def card(name,title,tag,sf,cells,stats,lines,col,cell=60,grav=False,cost=None):
    """A building: art on the left on in-game ground, facts on the right."""
    H=232; k=K(W,H); k.c.set_source_rgb(*INK); k.c.paint(); k.r(1,1,W-2,H-2,PANEL,EDGE,1.5,6); k.r(1,1,5,H-2,col,None,0,2)
    tx,ty,tw,th=18,16,240,H-32; k.c.save(); k.path(tx,ty,tw,th,6); k.c.clip(); (hull if grav else lambda *a:floor(*a[:5],FLOOR,a[5]))(k,tx,ty,tw,th,cell)
    w=cells[0]*cell; h=cells[1]*cell; x,y=tx+(tw-w)/2,ty+(th-h)/2
    k.shadow(x+w/2+4,y+h-8,w*.58,h*.3+14,.5); put(k,sf,x,y,w); k.c.restore(); k.r(tx,ty,tw,th,None,EDGE,1.5,6)
    k.r(tx+8,ty+8,44,20,INK,None,0,4); text(k,tx+30,ty+22,"%d×%d"%cells,13,WHITE_,True,.5)
    X=276; text(k,X,40,title,24,WHITE_,True); text(k,X,59,tag,13,col); k.r(X,69,W-X-18,1.2,EDGE,None,0,0)
    y=78; x=X; steel(k,x,y+1,1); x+=24; x+=text(k,x,y+12,str(cost[0]),14,WHITE_,True)+14; component(k,x,y,1.05); x+=23; x+=text(k,x,y+12,str(cost[1]),14,WHITE_,True)+16
    bolt(k,x,y-1,1.05); x+=17; text(k,x,y+12,stats,13.5)
    y=118
    for l in lines:
        k.e(X+4,y-4.5,3,col,None); y=wrap(k,X+15,y,W-X-34,l,14)+6
    assert y<H+8,(name,y); save(k,name)
def show(name,n,sf,line,console_,tower_,back):
    H=150; col=rgb(SHOWS[n]); k=K(W,H); k.c.set_source_rgb(*INK); k.c.paint(); k.r(1,1,W-2,H-2,PANEL,EDGE,1.5,6); k.r(1,1,5,H-2,col,None,0,2)
    k.c.save(); k.path(18,14,122,H-28,6); k.c.clip(); k.c.set_source_rgb(*TILE); k.c.paint(); waves(k,79,H/2,.3,col,95,4,3,a=.55); k.glow(79,H/2,62,col,.35); k.c.restore(); put(k,sf,31,H/2-48,96)
    X=158; text(k,X,36,n+" Broadcast",21,WHITE_,True); wrap(k,X,57,W-X-16,line,14,SOFT)
    y=86
    for lab,t,c in(("Played",console_,SKY),("Tower",tower_,GOLDEN),("Backfire",back,RED)): k.r(X,y-13,66,18,sh(c,.42),None,0,4); text(k,X+33,y,lab,12,mix(c,(1,1,1),.55),True,.5); w=text(k,X+76,y,t,13.5); assert X+76+w<W-8,(n,lab,w); y+=23
    save(k,name)

def preview(A,p):
    H=360; k=K(W,H,2); c=k.c; c.set_source(k.grad(0,H,rgb("141b3a"),rgb("8a4f45"))); c.paint(); stars(k,W,190,90)
    c.new_path(); c.move_to(0,250); [c.line_to(i*40,250-18*math.sin(i*.9)-12*math.sin(i*2.1)) for i in range(17)]; c.line_to(W,H); c.line_to(0,H); c.close_path(); k.fs(rgb("3a2a35"),None)
    k.r(0,268,W,H-268,rgb("2a2226"),None,0,0)
    # mast from the side
    X,Y,B=140,88,300; waves(k,X,Y-26,.18,GOLDEN,170,4,7,a=.6); k.r(X-74,B-6,148,30,rgb("8b8a84"),OUT,3.5,4)
    n=7; wid=lambda i:14+44*(1-i/n)**1.15; hy=lambda i:B-6-(B-Y-6)*i/n
    for i in range(n): a,b=wid(i),wid(i+1); k.l([(X-a,hy(i)),(X+b,hy(i+1))],LITE,3); k.l([(X+a,hy(i)),(X-b,hy(i+1))],LITE,3); k.l([(X-b,hy(i+1)),(X+b,hy(i+1))],STEEL,4)
    for s in(-1,1): [k.l([(X+s*wid(i),hy(i)),(X+s*wid(i+1),hy(i+1))],CRM if i%2 else RED,7) for i in range(n)]
    k.l([(X,Y),(X,Y-24)],LITE,4); k.glow(X,Y-26,40,RED,.8); k.e(X,Y-26,9,sh(RED,1.2)); 
    text(k,268+2,112+3,"Radio Room",61,OUT,True); text(k,268,112,"Radio Room",61,WHITE_,True); text(k,270,144,"Record it. Archive it. Broadcast it to the rim.",17,rgb("f0c070"),True)
    for i,s in enumerate(SHOWS): put(k,A[s],268+i*58,160,52)
    put(k,A["station"],292,226,186); put(k,A["db"],488,250,62); put(k,A["db"],550,250,62)
    k.save(p); Image.open(p).convert("RGB").resize((W,H),Image.LANCZOS).save(p,optimize=True)

# ---- the animation: one base seen from above, one step at a time -----------------------------------------------------------
FPS=10
STEPS=[(3.4,"Record","A colonist records a broadcast. Better Social, better quality."),
       (3.4,"Play it once","Use a comms console for an answer right now."),
       (3.0,"Archive it","Played or not, every recording can go in the database."),
       (3.6,"Transmit","The tower sends it out nonstop. Each day has a small chance to land."),
       (3.8,"Go live","A host in a quiet radio station makes those odds much better."),
       (4.2,"The rim answers","Gifts, traders, recruits, fighters. And now and then, it backfires.")]
def ease(t): t=max(0,min(1,t)); return t*t*(3-2*t)
def along(pts,t):
    """Point at share t of the way along a path."""
    d=[math.dist(a,b) for a,b in zip(pts,pts[1:])]; g=ease(t)*sum(d)
    for a,b,n in zip(pts,pts[1:],d):
        if g<=n and n: return lerp(a,b,g/n),("east" if b[0]>a[0] else "west") if abs(b[0]-a[0])>abs(b[1]-a[1]) else ("south" if b[1]>a[1] else "north")
        g-=n
    return pts[-1],"north"
class Scene:
    H=392; S=330 # whole picture, and the part above the caption
    ROOMS=dict(booth=(8,8,192,150),console=(8,172,192,150),db=(214,8,180,150),station=(214,172,180,150),out=(408,0,232,330))
    LIT=[("booth",),("booth","console"),("console","db"),("db","out"),("station","out"),("out",)]
    def __init__(s,A):
        s.A=A; k=K(W,s.H); floor(k,0,0,W,s.S,GROUND,48,3,.05)
        k.r(0,0,402,s.S,WALL,None,0,0)
        for n,r in s.ROOMS.items():
            if n!="out": floor(k,*r,FLOOR if n!="station" else rgb("6a5444"),48,len(n))
        for x,y,w,h in((156,158,40,14),(200,216,14,40),(200,64,14,40),(284,158,40,14)): k.r(x,y,w,h,rgb("7a6248"),OUT,1.5,0)
        k.c.set_source_rgba(0,0,0,.6); k.c.set_line_width(2); k.c.rectangle(0,-2,402,s.S+2); k.c.stroke()
        for n,x,y,w in(("booth",32,20,144),("station",232,178,144),("db",232,34,48),("db",280,34,48),("db",328,34,48),("tower",452,76,144)):
            h=A[n].get_height()*w/A[n].get_width(); k.shadow(x+w/2+5,y+h-3,w*.6,h*.4+8,.45); put(k,A[n],x,y,w)
        k.shadow(85,270,86,34,.45); put(k,A["console"],-40,140,240); s.bg=k.sf # the base game draws it 5x4 cells large on a 3x2 building
        k.r(0,s.S,W,s.H-s.S,INK,None,0,0)
    def label(s,k,x,y,t,col,a=1): 
        k.c.select_font_face("Ubuntu",0,1); k.c.set_font_size(14); w=k.c.text_extents(t).x_advance+18; k.r(x-w/2,y-14,w,21,(*INK,.93*a),(*col,a),1.6,5); text(k,x,y+1,t,14,mix(col,(1,1,1),.45),True,.5,a)
    def bar(s,k,x,y,w,p,col=GOLDEN): k.r(x,y,w,8,INK,OUT,1.5,2); k.r(x+1.5,y+1.5,max(.1,(w-3)*min(1,p)),5,col,None,0,1)
    def frame(s,i,f,n):
        """Step i, frame f of n."""
        t=f/FPS; p=f/n; A=s.A; k=K(W,s.H); c=k.c; c.set_source_surface(s.bg,0,0); c.paint(); pulse=.5+.5*math.sin(t*2*math.pi/1.0)
        c.set_source_rgba(.05,.08,.11,.62)
        for r,b in s.ROOMS.items():
            if r not in s.LIT[i]: c.rectangle(*b); c.fill()
        if "console" not in s.LIT[i]: # the dishes stick out above the room
            c.save(); c.rectangle(0,130,200,42); c.rectangle(0,172,8,150); c.clip(); c.translate(-40,140); c.scale(.75,.75); c.mask_surface(A["console"],0,0); c.restore()
        host=lambda y=296,ph=True:pawn(k,304,y,rgb("5b7f9c"),rgb("3a2a22"),face="north",phones=ph)
        ann=lambda q,face:pawn(k,*q,rgb("b0563f"),rgb("c79a45"),face=face)
        disc=lambda x,y,w=24,a=1,sh_="Charity":put(k,A[sh_],x-w/2,y-w/2,w,a=a)
        if i==0:
            b=(104,96); rec=min(1,t/2.3); k.glow(104,38,34,RED,.25+.35*pulse*(rec<1))
            if rec<1: waves(k,118,46,t/1.0,WHITE_,34,2,2,-2.6,-.5,.8)
            ann(b,"north"); s.bar(k,72,122,64,rec)
            if rec>=1: q=ease((t-2.3)/.5); disc(104,70-14*math.sin(q*math.pi)+6*q,18+22*q); s.label(k,104,146,"Charity Broadcast",rgb(SHOWS["Charity"]))
        if i==1:
            walk=min(1,t/1.1); q,face=along([(104,96),(176,112),(176,300),(80,300)],walk); 
            ann(q,face if walk<1 else "north")
            if walk<1: disc(q[0]+13,q[1]+7)
            else:
                disc(80,265,22); g=t-1.1; waves(k,80,190,g/1.0,SKY,90,3,3,a=.8)
                if g>.9: a=ease((g-.9)/.3); y=300-ease((g-.9)/1.2)*8; s.label(k,104,138,"Gift on its way",rgb(SHOWS["Charity"]),a)
        if i==2:
            walk=min(1,t/1.7); q,face=along([(80,300),(176,300),(176,84),(207,84),(256,112)],walk)
            ann(q,face if walk<1 else "north")
            if walk<1: disc(q[0]+12,q[1]+7)
            else:
                g=t-1.7; z=ease(g/.45)
                if z<1: disc(lerp((266,112),(256,62),z)[0],lerp((266,112),(256,62),z)[1],24*(1-z*.75))
                else: k.glow(256,60,38,SKY,.55*(1-min(1,(g-.45)/.8))); s.label(k,304,144,"Holds 200",SKY)
        if i in(3,4,5):
            live=i==4 and t>.9; tx,ty=524,146
            for x in(256,304,352):
                if i==3: k.l([(x,30),(x,20)],(*SKY,.8),2,False)
            if i==3:
                k.l([(256,20),(436,20),(436,146),(452,146)],(*SKY,.55),2,False)
                for j in range(3): k.e(*s.line([(256,20),(436,20),(436,146),(452,146)],(t*.6+j/3)%1),4,SKY,OUT,1.2)
            if i==4:
                host()
                if live:
                    waves(k,268,204,t,WHITE_,30,2,2,-2.6,-.5,.8); L=[(376,226),(436,226),(436,146),(452,146)]; k.l(L,(*RED,.6),2,False)
                    for j in range(2): k.e(*s.line(L,(t*.8+j/2)%1),4,RED,OUT,1.2)
            c.save(); c.rectangle(402,0,238,s.S); c.clip(); waves(k,tx,ty-3,t/(1.2 if i==3 else 1),GOLDEN,118 if i==3 else 150,3 if i==3 else 4,3.2,a=.85 if i<5 else .5); c.restore(); k.glow(tx,ty-8,26+8*pulse,RED,.5)
            if i in(3,4):
                v=3 if i==3 else 3+10*ease((t-1.0)/1.6); x,y=452,262; k.r(x-10,y-22,164,58,(*INK,.95),EDGE,1.5,6); text(k,x,y-4,"Daily chance",13); text(k,x+144,y-3,"%d%%"%round(v),18,GOLDEN if i==3 else WHITE_,True,1); s.bar(k,x,y+10,144,v/20,GOLDEN if i==3 else RED)
        if i==5:
            g=t
            # gift by pod
            z=ease(g/.7); y=-30+z*z*300
            if z<1: k.l([(446,y-44),(446,y-14)],(*AMB,.6),8,False); k.box(434,y-14,24,28,8,LITE,6)
            else: k.shadow(446,284,26,9,.4); k.box(434,258,24,24,8,LITE,6); silver(k,462,268,1.05); s.label(k,456,309,"Gift",rgb(SHOWS["Charity"]),ease((g-.7)/.3))
            # trade ship
            if g>.9: x=670-ease((g-.9)/.8)*118; s.ship(k,x,34); 
            if g>1.7: s.label(k,552,70,"Trade ship",rgb(SHOWS["Trade"]),ease((g-1.7)/.3))
            # recruit walks in
            if g>1.8: x=670-ease((g-1.8)/.9)*138; pawn(k,x,270,rgb("6d7f4a"),rgb("6b3a22"),rgb("b98058"),"west" if g<2.7 else "south",style=1)
            if g>2.7: s.label(k,540,309,"Recruit",mix(rgb(SHOWS["Recruitment"]),WHITE_,.2),ease((g-2.7)/.3))
        # caption
        k.r(0,s.S,W,s.H-s.S,INK,None,0,0); k.r(0,s.S,W,2,EDGE,None,0,0)
        k.e(32,s.S+28,15,GOLDEN,None); text(k,32,s.S+34,str(i+1),18,INK,True,.5); text(k,58,s.S+25,STEPS[i][1],18,WHITE_,True); text(k,58,s.S+45,STEPS[i][2],14.5)
        for j in range(len(STEPS)): x=536+j*16; k.e(x,s.S+20,4,GOLDEN if j==i else EDGE,None)
        return Image.frombuffer("RGBA",(W,s.H),bytes(k.sf.get_data()),"raw","BGRA",k.sf.get_stride(),1).convert("RGB")
    def line(s,pts,t):
        d=[math.dist(a,b) for a,b in zip(pts,pts[1:])]; g=t*sum(d)
        for a,b,n in zip(pts,pts[1:],d):
            if g<=n: return lerp(a,b,g/n)
            g-=n
        return pts[-1]
    def ship(s,k,x,y):
        c=k.c; k.glow(x+46,y,18,SKY,.7); k.r(x+34,y-9,12,18,STEEL,OUT,2,2); c.new_path(); [c.line_to(x+a,y+b) for a,b in((-46,0),(-26,-13),(28,-13),(38,-8),(38,8),(28,13),(-26,13))]; c.close_path(); k.fs(k.grad(y-13,y+13,sh(CRM,1.05),sh(CRM,.7)),OUT,2.4); k.r(-34+x,y-5,12,10,SKY,OUT,1.6,3); [k.r(x-12+i*15,y-7,11,14,rgb(SHOWS["Trade"]),OUT,1.6,2) for i in range(3)]
def animate(A,p):
    s=Scene(A); fr=[s.frame(i,f,int(d*FPS)) for i,(d,_,_) in enumerate(STEPS) for f in range(int(d*FPS))]
    # one shared palette, so that still areas stay identical between frames and compress away
    pick=fr[::7]; m=Image.new("RGB",(W,s.H*len(pick))); [m.paste(x,(0,j*s.H)) for j,x in enumerate(pick)]
    # half the colours go to large areas and half to rare ones, and the comms console gets its own greys
    cut=lambda x,n,how=Image.Quantize.MEDIANCUT:x.quantize(n,method=how,dither=Image.Dither.NONE).getpalette()[:n*3]
    con=fr[int(STEPS[0][0]*FPS)+2].crop((4,146,156,290)); pal=Image.new("P",(1,1)); v=cut(con,15)+cut(m,120)+cut(m,120,Image.Quantize.MAXCOVERAGE); pal.putpalette(v+v[-3:]*(256-len(v)//3)); q=[x.quantize(palette=pal,dither=Image.Dither.NONE) for x in fr]
    # pixels that didn't change become transparent (index 255), which packs far smaller
    out=[q[0]]
    for a,b in zip(q,q[1:]):
        x=b.copy(); x.putdata([255 if u==v else v for u,v in zip(a.getdata(),b.getdata())]); out.append(x)
    out[0].save(p,save_all=True,append_images=out[1:],duration=1000//FPS,loop=0,optimize=False,disposal=1,transparency=255)

if __name__=="__main__":
    OUTD=sys.argv[1]; os.makedirs(OUTD,exist_ok=True); A=art()
    p=os.path.join(OUTD,"01_how_it_works.gif"); animate(A,p)
    banner("02_buildings.png","Buildings","one studio, four parts",GOLDEN)
    card("03_recording_booth.png","Recording Booth","Production · Broadcasting basics",A["booth"],(3,1),"150W in use",["Records all six broadcasts, using ordinary *bills*.","Quality comes from the speaker's *Social* skill.","Each one takes 5 hours, 20 steel and 1 component."],GOLDEN,cost=(85,4))
    card("04_radio_tower.png","Radio Tower","Misc · Radio communications",A["tower"],(3,3),"50W / 200W",["*Receive:* picks up extra quest offers.","*Transmit:* even more quests, and one broadcast goes out nonstop. Mechanoids may listen in.","Needs open sky. One working tower per map."],GOLDEN,cost=(150,8))
    card("05_show_database.png","Radio Show Database","Misc · Radio communications",A["db"],(1,1),"No power",["Stores *200 broadcasts*. The tower reads them from here and never uses them up.","A bigger, better archive raises the tower's odds.","Place it within 20 cells of the tower."],GOLDEN,cell=96,cost=(60,3))
    card("06_radio_station.png","Radio Station","Misc · Radio communications",A["station"],(3,2),"75W in use",["A live host can lift the tower's daily chance from *3% to 13%*. The boost fades day by day.","Hosting trains Social, too.","Give it a *quiet room*. Sharing one with beds or workbenches halves the boost."],GOLDEN,cost=(95,5))
    banner("07_broadcasts.png","Broadcasts","six recordings, six kinds of trouble",SKY)
    for i,(n,l,a,b,c) in enumerate((
        ("Goodwill","Kind words for a faction that could use some.","You pick who hears it. Up to +10 goodwill.","A random faction warms to you.","It comes out wrong, and you lose goodwill."),
        ("Animosity","Tell them exactly what you think of them.","You pick who to insult. It may provoke a raid.","A random faction takes offence.","A friend feels insulted as well."),
        ("Charity","Times are hard. Surely someone can spare a little?","Silver, components, medicine or meals by pod.","The same, whenever a day's roll succeeds.","A friendly faction is annoyed by the begging."),
        ("Recruitment","There's a bed here with your name on it.","Up to 50% chance of a recruit, more with Ideology.","Now and then, a wanderer hears the call.","A friendly faction resents the poaching."),
        ("Distress","We're under attack. Is anyone out there?","3 to 8 fighters may come. Needs hostiles on the map.","Allies answer without being asked.","The wrong people hear it: a small raid."),
        ("Trade","Open for business. Bring everything.","Up to 50% chance of a trade ship or caravan.","Traders drop by. Good tapes draw rare ones.","A friendly faction takes it badly."))): show("%02d_%s.png"%(8+i,n.lower()),n,A[n],l,a,b,c)
    banner("14_gravships.png","Gravships","needs the Odyssey DLC",SKY)
    note="Odyssey · gravship substructure only"
    card("15_gravship_booth.png","Gravship Recording Booth",note,A["gbooth"],(2,1),"150W in use",["The recording booth, *one cell shorter*.","Same recordings, same speed, same quality.","Tape a show on the way to the next landing."],SKY,cell=72,grav=True,cost=(85,4))
    card("16_gravship_tower.png","Gravship Radio Tower",note,A["gtower"],(2,2),"50W / 200W",["The full radio tower on *four cells instead of nine*.","Keeps its settings and timers through launch and landing.","Goes silent while parked beside a base that already has a tower."],SKY,cell=72,grav=True,cost=(150,8))
    card("17_gravship_station.png","Gravship Radio Station",note,A["gstation"],(3,1),"75W in use",["The radio station in *half the space*.","Same bonus for a live host, and it lasts through a launch.","It still wants a quiet room, even up there."],SKY,cell=68,grav=True,cost=(95,5))
    banner("18_faq.png","FAQ","before you ask",GOLDEN)
    preview(A,os.path.join(ROOT,"About","Preview.png"))
