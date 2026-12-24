"""Everything on the Steam Workshop page, and the mod's preview image, drawn from the installed art's own scripts.

python3 Source/Art/workshop.py <output folder>
"""
import sys,os
from designs import *
from PIL import Image,ImageChops
import ingame
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
W=640
INK,PANEL,TILE,EDGE,WHITE_,SOFT,MUTE=map(rgb,("16202b","1f2b38","2a3847","3a4b5d","f3efe2","c3ccd4","8c9aa8"))
GOLDEN,SKY=AMB,CY
FLOOR=rgb("5b5d60")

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
def silver(k,x,y,s=1):
    for dx,dy in((0,6),(9,6),(5,1)): k.r(x+dx*s,y+dy*s,10*s,5*s,rgb("dfe5ea"),OUT,1.2*s,2*s)
def save(k,name): k.save(os.path.join(OUTD,name)); Image.open(os.path.join(OUTD,name)).convert("RGB").quantize(256,dither=Image.Dither.NONE).save(os.path.join(OUTD,name),optimize=True)

# ---- art ---------------------------------------------------------------------------------------------------------------
def art():
    return dict(tower=tower(3,3).sf,listening=listening_station("north",3).sf,radio=radio_station("north",3).sf,
        gtower=tower(2,4,True).sf,glistening=grav_listening_station("north",3).sf,gradio=grav_radio_station("north",3).sf,
        **{n:broadcast_icon(n,2).sf for n in BROADCASTS},**{n:target_icon(n,2).sf for n in TARGETS})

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
def option(name,title,sf,col,line,*rows):
    """Something a station can be set to: its icon, and labelled facts."""
    H=132; k=K(W,H); k.c.set_source_rgb(*INK); k.c.paint(); k.r(1,1,W-2,H-2,PANEL,EDGE,1.5,6); k.r(1,1,5,H-2,col,None,0,2)
    k.c.save(); k.path(18,14,122,H-28,6); k.c.clip(); k.c.set_source_rgb(*TILE); k.c.paint(); waves(k,79,H/2,.3,col,95,4,3,a=.55); k.glow(79,H/2,62,col,.35); k.c.restore(); put(k,sf,34,H/2-45,90)
    X=158; text(k,X,38,title,21,WHITE_,True); wrap(k,X,60,W-X-16,line,14,SOFT)
    y=90
    for lab,t,c in rows: k.r(X,y-13,66,18,sh(c,.42),None,0,4); text(k,X+33,y,lab,12,mix(c,(1,1,1),.55),True,.5); w=text(k,X+76,y,t,13.5); assert X+76+w<W-8,(name,lab,w); y+=23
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
    text(k,268+2,112+3,"RimRadio",61,OUT,True); text(k,268,112,"RimRadio",61,WHITE_,True); text(k,270,144,"Listen in. Speak up. See who answers.",17,rgb("f0c070"),True)
    for i,s in enumerate((*BROADCASTS,*TARGETS)): put(k,A[s],268+i*51,162,46)
    put(k,A["listening"],268,240,170); put(k,A["radio"],452,240,170)
    k.save(p); Image.open(p).convert("RGB").resize((W,H),Image.LANCZOS).save(p,optimize=True)

# ---- the animation: one colony, drawn as the game draws it (see ingame.py), one step at a time ----------------------------------
FPS=20; BLINKS=10 # of the tower's light, over the whole loop
STEPS=[(5.6,"Listen in","A colonist at the listening station finds quests and ancient sites."),
       (3.6,"Transmit","Switch the tower on air. Now the radio station can be used."),
       (4.2,"Pick a broadcast","Make friends, pick a fight, or ask for gifts, recruits or fighters."),
       (5.4,"Go live","A few days of talking, and someone hears it. Social helps."),
       (6.6,"The rim answers","Good news, mostly. Now and then, a broadcast backfires.")]
class Scene:
    H=422; S=ingame.S # whole picture, and the part above the caption
    HOST=ingame.Route((7,6),(8,5),(9,5),(9,4),(9,3),(8,3),(7,3)); RECRUIT=ingame.Route((17,7),(11,7))
    def __init__(s): s.g=ingame.Colony(); s.captions=[s.caption(i) for i in range(len(STEPS))]; s.menu=[(s.g.icon("Broadcast_"+n),n+" Broadcast") for n in BROADCASTS]
    def station(s,im,t,title,at,speed,progress):
        """A selected station. Its text is the vanilla scanner's."""
        s.g.select(im,at,3,2,t); s.g.pane(im,title,["User scanning speed: %d%%"%speed,"Random find interval: %.1f days"%(300/speed),"Progress to guaranteed find: %d%%"%progress])
    def frame(s,i,f,n):
        """Step i, frame f of n."""
        t=f/FPS; g=s.g; im=g.bg.copy(); g.light(im,(sum(d for d,_,_ in STEPS[:i])+t)*BLINKS/sum(d for d,_,_ in STEPS)); q,face=s.HOST.at(t if i==3 else 99 if i>3 else 0)
        g.doors(im,[q]); g.pawn(im,"listener",2.5,3.5,"north","Lin"); g.pawn(im,"colonist",*q,"south" if i<3 else face or "north","Rosa")
        glide=lambda a,b,t0,d=.5:(lambda p:[u+(v-u)*p*p*(3-2*p) for u,v in zip(a,b)])(max(0,min(1,(t-t0)/d)))
        if i==0:
            if .5<t<3.9: s.station(im,t-.5,"Listening station",ingame.LISTENING,125,8+(t-.5)*13); g.command(im,g.icon("Listen_Factions"),"Faction activity")
            g.letter(im,t-3.9,"Quest active: Stash of Supplies",0)
        if i==1:
            on=t>1.8; g.select(im,ingame.TOWER,3,3,t); g.pane(im,"Radio tower",["Transmitting: 40% more quest offers" if on else "Receiving: 15% more quest offers"]); g.command(im,g.icon("Transmit"),"Transmit",on)
            g.point(im,*glide((545,105),(486,308),.7))
        if i==2:
            done=t>3; s.station(im,t,"Radio station",ingame.RADIO,110,0); g.command(im,s.menu[2 if done else 0][0],s.menu[2 if done else 0][1])
            if 1.2<t<=3: g.menu(im,s.menu,2 if t>2 else 1 if t>1.8 else None)
            g.point(im,*(glide((330,110),(486,308),.4) if t<1.5 else glide((486,308),(530,281),1.6)))
        if i==3:
            u=t-s.HOST.time
            if u>.3: s.station(im,u-.3,"Radio station",ingame.RADIO,110,(u-.3)*13); g.command(im,*s.menu[2])
        if i==4:
            if t>1.3: q,face=s.RECRUIT.at(t-1.3); g.pawn(im,"recruit",*q,face or "south","Finn",outside=True)
            g.drop(im,t,11.7,5.6)
            g.letter(im,t-1.0,"Gift: Tulan",0); g.letter(im,t-2.4,"Wanderer joins: Finn",1,(95,151,191)); g.letter(im,t-3.8,"Backfired: Goodwill Broadcast",2,(204,196,135))
        out=s.captions[i].copy(); out.paste(im.convert("RGB"),(0,0)); return out
    def caption(s,i):
        k=K(W,s.H); k.r(0,s.S,W,s.H-s.S,INK,None,0,0); k.r(0,s.S,W,2,EDGE,None,0,0)
        k.e(32,s.S+28,15,GOLDEN,None); text(k,32,s.S+34,str(i+1),18,INK,True,.5); text(k,58,s.S+25,STEPS[i][1],18,WHITE_,True); text(k,58,s.S+45,STEPS[i][2],14.5)
        for j in range(len(STEPS)): x=536+j*16; k.e(x,s.S+20,4,GOLDEN if j==i else EDGE,None)
        return Image.frombuffer("RGBA",(W,s.H),bytes(k.sf.get_data()),"raw","BGRA",k.sf.get_stride(),1).convert("RGB")
def animate(p):
    s=Scene(); fr=[s.frame(i,f,round(d*FPS)) for i,(d,_,_) in enumerate(STEPS) for f in range(round(d*FPS))]
    # one shared palette, so that still areas stay identical between frames and compress away
    pick=fr[::14]; m=Image.new("RGB",(W,s.H*len(pick))); [m.paste(x,(0,j*s.H)) for j,x in enumerate(pick)]
    # large areas, rare colours, and a share each for the stations, the menu's icons, the grass, the recruit and the letters, which would otherwise turn grey
    cut=lambda n,how,x=m:x.quantize(n,method=how,dither=Image.Dither.NONE).getpalette()[:n*3]; part=lambda n,*b,x=fr[-1]:cut(n,Image.Quantize.MEDIANCUT,x.crop(b)); menu=fr[round((STEPS[0][0]+STEPS[1][0]+2.5)*FPS)]
    pal=Image.new("P",(1,1)); v=cut(74,Image.Quantize.MEDIANCUT)+cut(66,Image.Quantize.MAXCOVERAGE)+part(32,40,40,370,120)+part(24,445,209,480,358,x=menu)+part(28,440,130,640,200)+part(16,440,270,480,325)+part(15,590,220,630,350); pal.putpalette(v+v[-3:]*(256-len(v)//3)); q=[x.quantize(palette=pal,dither=Image.Dither.NONE) for x in fr]
    # pixels that didn't change become transparent (index 255), which packs far smaller
    out=[q[0]]
    for a,b in zip(q,q[1:]):
        same=ImageChops.difference(Image.frombytes("L",a.size,a.tobytes()),Image.frombytes("L",b.size,b.tobytes())).point(lambda v:0 if v else 255); x=b.copy(); x.paste(255,(0,0),same); out.append(x)
    out[0].save(p,save_all=True,append_images=out[1:],duration=1000//FPS,loop=0,optimize=False,disposal=1,transparency=255)

if __name__=="__main__":
    OUTD=sys.argv[1]; os.makedirs(OUTD,exist_ok=True); A=art()
    p=os.path.join(OUTD,"01_how_it_works.gif"); animate(p)
    banner("02_buildings.png","Buildings","one tower, two stations",GOLDEN)
    card("03_radio_tower.png","Radio Tower","Misc · Broadcasting basics",A["tower"],(3,3),"50W / 200W",["Both stations need it, *anywhere on the map*.","Brings in extra quest offers by itself.","Switch it to *transmit* for even more, and to use the radio station."],GOLDEN,cost=(150,8))
    card("04_listening_station.png","Listening Station","Misc · Broadcasting basics",A["listening"],(3,2),"75W in use",["Finds *new quests* on the world map.","Uses *Intellectual*. Good researchers are faster.","Works whenever it and the tower have power, transmitting or not."],GOLDEN,cost=(95,5))
    card("05_radio_station.png","Radio Station","Misc · Radio communications",A["radio"],(3,2),"75W in use",["Sends one of *five broadcasts* to the rim.","Uses *Social*, for speed and for quality.","Needs the tower to be *transmitting*. Otherwise nobody can use it."],GOLDEN,cost=(95,5))
    banner("06_broadcasts.png","Broadcasts","five things a radio station can say",SKY)
    for i,(n,l,a,b) in enumerate((
        ("Goodwill","Kind words for a faction that could use some.","A random faction warms to you: +2 to +10 goodwill.","It comes out wrong, and you lose goodwill."),
        ("Animosity","Tell them exactly what you think of them.","A random faction is insulted. It may provoke a raid.","A friend feels insulted as well."),
        ("Charity","Times are hard. Surely someone can spare a little?","Silver, components, medicine or meals by pod.","A friendly faction is annoyed by the begging."),
        ("Recruitment","There's a bed here with your name on it.","Someone asks to join. You can say no.","A friendly faction resents the poaching."),
        ("Distress","We're under attack. Is anyone out there?","An ally sends 3 to 8 fighters once enemies come.","The wrong people hear it: a small raid."))): option("%02d_%s.png"%(7+i,n.lower()),n+" Broadcast",A[n],rgb(BROADCASTS[n]),l,("Answer",a,GOLDEN),("Backfire",b,RED))
    banner("12_listening.png","Listening","two things a listening station can hear",SKY)
    option("13_faction_activity.png","Faction Activity",A["Factions"],rgb(TARGETS["Factions"]),"Everybody talks. Some of them forget who else has a radio.",("Finds","Bandit camps, stashes, prisoners, lost travellers.",GOLDEN),("DLC","None needed. Odyssey adds ancient mercenaries.",SKY))
    option("14_ancient_sites.png","Ancient Sites",A["Ancient"],rgb(TARGETS["Ancient"]),"Some machines never got the message that it's over.",("Finds","Armories, warehouses, refineries, launch sites.",GOLDEN),("DLC","Needs Odyssey, or Ideology for ancient complexes.",SKY))
    banner("15_gravships.png","Gravships","needs the Odyssey DLC",SKY)
    note="Odyssey · gravship substructure only"
    card("16_gravship_tower.png","Gravship Radio Tower",note,A["gtower"],(2,2),"50W / 200W",["The full radio tower on *four cells instead of nine*.","Keeps its settings through launch and landing.","Goes silent while parked beside a base that already has a tower."],SKY,cell=72,grav=True,cost=(150,8))
    card("17_gravship_listening_station.png","Gravship Listening Station",note,A["glistening"],(3,1),"75W in use",["The listening station in *half the space*.","Same finds, same speed.","New landing site, new neighbours to listen to."],SKY,cell=68,grav=True,cost=(95,5))
    card("18_gravship_radio_station.png","Gravship Radio Station",note,A["gradio"],(3,1),"75W in use",["The radio station in *half the space*.","Same five broadcasts, same quality.","Progress is kept through a launch."],SKY,cell=68,grav=True,cost=(95,5))
    banner("19_faq.png","FAQ","before you ask",GOLDEN)
    preview(A,os.path.join(ROOT,"About","Preview.png"))
