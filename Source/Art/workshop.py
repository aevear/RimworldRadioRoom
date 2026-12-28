"""Everything on the Steam Workshop page, and the mod's preview image, drawn from the installed art's own scripts.

python3 Source/Art/workshop.py <output folder> [folder with the frames that capture/capture.sh filmed]

Without the frames, the animation is left as it is.
"""
import sys,os
from concurrent.futures import ThreadPoolExecutor
from designs import *
from PIL import Image,ImageChops
import base_game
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
def subcore_icon(k,x,y,s=1):
    k.r(x+1*s,y+7*s,14*s,5*s,DARK,OUT,1.2*s,1.5*s); k.e(x+8*s,y+5.5*s,5.5*s,CY,OUT,1.3*s); k.e(x+8*s,y+5.5*s,2*s,(1,1,1),None)
def silver(k,x,y,s=1):
    for dx,dy in((0,6),(9,6),(5,1)): k.r(x+dx*s,y+dy*s,10*s,5*s,rgb("dfe5ea"),OUT,1.2*s,2*s)
def save(k,name): k.save(os.path.join(OUTD,name)); Image.open(os.path.join(OUTD,name)).convert("RGB").quantize(256,dither=Image.Dither.NONE).save(os.path.join(OUTD,name),optimize=True)

# ---- art ---------------------------------------------------------------------------------------------------------------
def art():
    return dict(speaker=speaker_menu(3).sf,tower=tower(3,3).sf,gtower=tower(2,4,True).sf,**{n:f("north",3).sf for n,f in STATIONS.items()},
        **{"B_"+n:broadcast_icon(n,2).sf for n in BROADCASTS},**{"L_"+n:target_icon(n,2).sf for n in TARGETS},**{"I_"+n:intercom_icon(n,2).sf for n in ANNOUNCEMENTS})

# ---- the title: a mast at night, with a slow pulse ---------------------------------------------------------------------
def title(t=.3,H=360):
    """The mast from the side. t runs 0..1 over one pulse."""
    k=K(W,H,2); c=k.c; c.set_source(k.grad(0,H,rgb("141b3a"),rgb("8a4f45"))); c.paint(); stars(k,W,190,90)
    c.new_path(); c.move_to(0,250); [c.line_to(i*40,250-18*math.sin(i*.9)-12*math.sin(i*2.1)) for i in range(17)]; c.line_to(W,H); c.line_to(0,H); c.close_path(); k.fs(rgb("3a2a35"),None)
    k.r(0,298,W,H-298,rgb("2a2226"),None,0,0)
    X,Y,B=130,92,330; glow=.5-.5*math.cos(2*math.pi*t); waves(k,X,Y-26,t,GOLDEN,190,3,6,a=.55); k.r(X-74,B-6,148,24,rgb("8b8a84"),OUT,3.5,4)
    n=7; wid=lambda i:14+44*(1-i/n)**1.15; hy=lambda i:B-6-(B-Y-6)*i/n
    for i in range(n): a,b=wid(i),wid(i+1); k.l([(X-a,hy(i)),(X+b,hy(i+1))],LITE,3); k.l([(X+a,hy(i)),(X-b,hy(i+1))],LITE,3); k.l([(X-b,hy(i+1)),(X+b,hy(i+1))],STEEL,4)
    for s in(-1,1): [k.l([(X+s*wid(i),hy(i)),(X+s*wid(i+1),hy(i+1))],CRM if i%2 else RED,7) for i in range(n)]
    k.l([(X,Y),(X,Y-24)],LITE,4); k.glow(X,Y-26,34+26*glow,RED,.35+.6*glow); k.e(X,Y-26,9,sh(RED,.75+.6*glow))
    text(k,238+3,214+4,"RimRadio",84,OUT,True); text(k,238,214,"RimRadio",84,WHITE_,True)
    k.sf.flush(); return Image.frombuffer("RGBA",(k.sf.get_width(),k.sf.get_height()),bytes(k.sf.get_data()),"raw","BGRA",k.sf.get_stride(),1).convert("RGB").resize((W,H),Image.LANCZOS)
def gif(p,frames,pal,ms):
    """One palette for all frames, and only the pixels that changed since the last one. The rest is transparent, which packs far smaller."""
    q=list(ThreadPoolExecutor().map(lambda x:x.quantize(palette=pal,dither=Image.Dither.NONE),frames)); out=[q[0]]
    for a,b in zip(q,q[1:]):
        same=ImageChops.difference(Image.frombytes("L",a.size,a.tobytes()),Image.frombytes("L",b.size,b.tobytes())).point(lambda v:0 if v else 255); x=b.copy(); x.paste(255,(0,0),same); out.append(x)
    out[0].save(p,save_all=True,append_images=out[1:],duration=ms,loop=0,optimize=False,disposal=1,transparency=255)
def palette(frames,size=255):
    """The best colours for all of these together. Rare ones count for more than their area, or faces and lamps would turn grey. The last one stays free for transparency."""
    n={}
    for x in frames:
        for c,rgb_ in x.point(lambda v:v&~3).getcolors(1<<24): n[rgb_]=n.get(rgb_,0)+c
    px=[c for c,v in n.items() for _ in range(max(1,round(v**.45)))]; w=1024; m=Image.new("RGB",(w,-(-len(px)//w))); m.putdata(px+px[-1:]*(-len(px)%w))
    v=m.quantize(size,method=Image.Quantize.MEDIANCUT,kmeans=3,dither=Image.Dither.NONE).getpalette()[:size*3]; pal=Image.new("P",(1,1)); pal.putpalette(v+v[-3:]*(256-len(v)//3)); return pal
def header(p,n=54,ms=70):
    f=[title(i/n) for i in range(n)]; gif(p,f,palette(f[::9]),ms)

# ---- one page for the tower and for each station -------------------------------------------------------------------------
def lines(k,w,t,z,bold=False):
    """The text, broken into lines no wider than w."""
    k.c.select_font_face("Ubuntu",0,1 if bold else 0); k.c.set_font_size(z); out=[""]
    for word in t.split():
        if out[-1] and k.c.text_extents(out[-1]+" "+word).x_advance>w: out.append(word)
        else: out[-1]=(out[-1]+" "+word).strip()
    return out
def page(name,title,tag,sf,cells,cell,cost,stats,about,heading,tiles,also):
    """The building at the top left, what it does below it, its choices in a row, and its other versions at the bottom."""
    def draw(H):
        k=K(W,H); M=18; k.c.set_source_rgb(*INK); k.c.paint(); k.r(1,1,W-2,H-2,PANEL,EDGE,1.5,6); k.r(1,1,W-2,5,GOLDEN,None,0,2)
        tw,th=270,132; k.c.save(); k.path(M,20,tw,th,6); k.c.clip(); floor(k,M,20,tw,th,FLOOR,cell); w,h=cells[0]*cell,cells[1]*cell; x,y=M+(tw-w)/2,20+(th-h)/2
        k.shadow(x+w/2+3,y+h-6,w*.56,h*.3+10,.5); put(k,sf,x,y,w); k.c.restore(); k.r(M,20,tw,th,None,EDGE,1.5,6)
        X=M+tw+20; text(k,X,58,title,29,WHITE_,True); text(k,X,80,tag,13,GOLDEN); y=104; x=X; steel(k,x,y+1,1); x+=24; x+=text(k,x,y+12,str(cost[0]),14,WHITE_,True)+14
        component(k,x,y,1.05); x+=23; text(k,x,y+12,str(cost[1]),14,WHITE_,True); bolt(k,X+3,y+25,1.05); text(k,X+24,y+38,stats,13.5)
        y=178
        for l in about: k.e(M+4,y-4.5,3,GOLDEN,None); y=wrap(k,M+15,y,W-2*M-15,l,14.5)+4
        y+=6; text(k,M,y+8,heading,17,WHITE_,True); k.r(M,y+17,W-2*M,1.2,EDGE,None,0,0); y+=28
        n=len(tiles); g=7; tw=(W-2*M-g*(n-1))/n; rows=[(lines(k,tw-10,a,13.5,True),lines(k,tw-14,b,12.5),lines(k,tw-14,c,12.5) if c else []) for _,_,a,b,c in tiles]
        names=max(len(r[0]) for r in rows); size=max(len(r[1])+len(r[2])+(.5 if r[2] else 0) for r in rows); th=96+names*16+size*16.5
        for i,((icon,col,*_),(a,b,c)) in enumerate(zip(tiles,rows)):
            x=M+i*(tw+g); k.r(x,y,tw,th,TILE,EDGE,1.2,5); k.r(x,y,tw,4,col,None,0,2); k.glow(x+tw/2,y+44,46,col,.3); put(k,icon,x+tw/2-32,y+44-32*icon.get_height()/icon.get_width(),64); Y=y+94+(names-len(a))*8
            for l in a: text(k,x+tw/2,Y,l,13.5,WHITE_,True,.5); Y+=16
            Y=y+100+names*16
            for l in b: text(k,x+tw/2,Y,l,12.5,SOFT,al=.5); Y+=16.5
            Y+=8
            for l in c: text(k,x+tw/2,Y,l,12.5,mix(RED,(1,1,1),.35),al=.5); Y+=16.5
        y+=th+12
        for art,w,l in also:
            k.r(M,y,W-2*M,56,INK,EDGE,1.2,5); h=art.get_height()*w/art.get_width(); put(k,art,M+52-w/2,y+28-h/2,w); t=wrap(k,M+108,y+23,W-2*M-122,l,13.5); assert t<y+75,(name,l); y+=62
        return k,y+6
    H=int(draw(1200)[1]); save(draw(H)[0],name)

# ---- the animation: filmed in the game (see capture), with a caption under each step --------------------------------------------
STEPS=[("Listen in","Pick what to listen for. Quests turn up, or raids are heard early."),
       ("Transmit","Switch the tower on air. Now the radio station can be used."),
       ("Pick a broadcast","Make friends, take calls, or ask for gifts, recruits or fighters."),
       ("Go live","A few days of talking, and someone hears it. Social helps."),
       ("The rim answers","Good news, mostly. Now and then, a broadcast backfires."),
       ("Talk to your own","The intercom keeps everyone in range going, tower or not.")]
def animate(p,folder):
    """Every frame is a screenshot, with the mouse pointer added, because the game's screenshots leave it out."""
    base_game.fetch(["UI/Cursors/CursorCustom"]); pointer=base_game.load("UI/Cursors/CursorCustom").resize((24,24),Image.LANCZOS)
    with open(os.path.join(folder,"frames.txt")) as f: log=[l.split() for l in f]
    def caption(i):
        k=K(W,62); k.r(0,0,W,62,INK,None,0,0); k.r(0,0,W,2,EDGE,None,0,0); k.e(32,28,15,GOLDEN,None); text(k,32,34,str(i+1),18,INK,True,.5); text(k,58,25,STEPS[i][0],18,WHITE_,True); text(k,58,45,STEPS[i][1],14.5)
        for j in range(len(STEPS)): k.e(530+j*16,20,4,GOLDEN if j==i else EDGE,None)
        return Image.frombuffer("RGBA",(W,62),bytes(k.sf.get_data()),"raw","BGRA",k.sf.get_stride(),1).convert("RGB")
    captions=[caption(i) for i in range(len(STEPS))]
    def frame(l):
        im=Image.open(os.path.join(folder,"%04d.png"%int(l[0]))).convert("RGB"); u=im.width/W; im=im.resize((W,round(im.height/u)),Image.LANCZOS); x,y=(round(float(v)*UI/u) for v in l[2:]); im.paste(pointer,(x,y),pointer)
        o=Image.new("RGB",(W,im.height+62)); o.paste(im); o.paste(captions[int(l[1])],(0,im.height)); return o
    f=list(ThreadPoolExecutor().map(frame,log)); f=steady(f); gif(p,f,palette(f[::max(1,len(f)//24)]),1000//20)
UI=1.5 # the interface scale in capture.sh
def steady(f,limit=9):
    """Keeps each pixel until it has changed enough to see. The sun moves a little in every frame, which would redraw everything."""
    out=[f[0]]
    for x in f[1:]:
        d=ImageChops.difference(x,out[-1]); r,g,b=d.split(); m=ImageChops.lighter(ImageChops.lighter(r,g),b).point(lambda v:255 if v>limit else 0); y=out[-1].copy(); y.paste(x,(0,0),m); out.append(y)
    return out

if __name__=="__main__":
    OUTD=sys.argv[1]; os.makedirs(OUTD,exist_ok=True); A=art()
    header(os.path.join(OUTD,"01_rimradio.gif")); title().save(os.path.join(ROOT,"About","Preview.png"),optimize=True)
    if len(sys.argv)>2: animate(os.path.join(OUTD,"02_how_it_works.gif"),sys.argv[2])
    transmit=cairo.ImageSurface.create_from_png(os.path.join(ROOT,"Textures","UI","Commands","RR_Transmit.png"))
    page("03_radio_tower.png","Radio Tower","Misc · Broadcasting basics",A["tower"],(3,3),42,(150,8),"50W, or 200W while transmitting",
        ["The listening and radio stations work through it, from *anywhere on the map*.","Needs *open sky*. One per map.","Its *Log* lists what came of your broadcasts and what your listeners found."],
        "What it can do",[(A["ListeningStation"],SKY,"Receive","Always on while it has power. Enough for every listening station.",None),(transmit,GOLDEN,"Transmit","Switch it on to use the radio station. Colonists can listen to the radio for fun.",None)],
        [(A["gtower"],50,"*Gravship version* (Odyssey): four cells instead of nine. Keeps its settings through launch and landing.")])
    page("04_listening_station.png","Listening Station","Misc · Broadcasting basics",A["ListeningStation"],(3,1),78,(95,5),"75W while someone works there",
        ["Someone with good *Intellectual* listens in on the rim, and finds *quests* or *notices raids* early.","Works whether or not the tower is transmitting. Slaves can do it too, but not as well.","Several can run at once, each listening for *something else*."],
        "What it can listen for",[(A["L_"+n],rgb(TARGETS[n]),t,a,None) for n,t,a in(
            ("Chatter","Hostile Comms","Most raids are noticed, and arrive 6 to 12 hours later."),("Distress","Distress Signals","Rescues, travellers in need and requests for aid."),
            ("Ancient","Ghost Signals","Armories, warehouses and launch sites. Needs Odyssey or Ideology."),("Rumors","Weak Signals","Any quest the storyteller could offer."),
            ("Factions","Unencrypted Chatter","Bandit camps, hidden stashes and prisoners."))],
        [(A["AutomatedListeningPost"],76,"*Automated listening post* (Biotech): needs nobody and never stops, but is only about a third as good as a colonist."),(A["GravListeningStation"],76,"*Gravship version* (Odyssey): one cell shorter. Every landing site has new neighbours to listen to.")])
    page("05_radio_station.png","Radio Station","Misc · Radio communications",A["RadioStation"],(3,1),78,(95,5),"75W while someone works there",
        ["Someone with good *Social* talks to the rim until somebody answers. The tower has to *transmit*.","A better host makes better broadcasts, which do more and *backfire less*.","One can be used at a time. Just having one brings a few more random quests."],
        "What it can broadcast",[(A["B_"+n],rgb(BROADCASTS[n]),t,a,b) for n,t,a,b in(
            ("Goodwill","Goodwill","A faction of your choice warms to you.","Or it comes out wrong, and they like you less."),("CallIn","Call-In","A caller brings a new quest. Sometimes two.","Or hangs up angry, and you lose goodwill."),
            ("Charity","Charity","A little silver, components, medicine or meals.","Or a friendly faction is annoyed by the begging."),("Recruitment","Recruitment","Someone asks to join. You can say no.","Or a faction resents the poaching."),
            ("Distress","Distress","During an attack, allies are likelier to send help.","Needs hostiles on the map."))],
        [(A["GravRadioStation"],76,"*Gravship version* (Odyssey): one cell shorter. Progress is kept through a launch.")])
    page("06_intercom_station.png","Intercom Station","Misc · Broadcasting basics",A["IntercomStation"],(3,1),78,(95,5),"75W while someone works there",
        ["Someone with good *Social* talks to *your own colony*. It needs *no tower*.","Heard 9 cells around, through walls. Each success makes the effect stronger, up to five steps, and it fades by a step every 8 hours.","One can be used at a time, and a new announcement replaces the old one."],
        "What it can announce",[(A["I_"+n],rgb(ANNOUNCEMENTS[n]),t,a,None) for n,t,a in(
            ("Mood","Morning Show","A better mood for everyone who hears it."),("Work","Motivational Speech","Everyone works a little faster."),("Calm","Soothing Sounds","Mental breaks start at a lower mood."),
            ("Ideology","Daily Sermon","More certainty, and harder to convert. Needs Ideology."),("Slaves","Suppress Slaves","Keeps slaves a little suppressed. Never completely."))],
        [(A["speaker"],40,"*Intercom speaker*: hang it on a wall wherever the station can't be heard. It costs 20 steel and uses 10W."),(A["GravIntercomStation"],76,"*Gravship version* (Odyssey): one cell shorter. Works in orbit, where the crew can hardly walk away.")])
