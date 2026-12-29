"""Everything on the Steam Workshop page, and the mod's preview image, drawn from the installed art's own scripts.

python3 Source/Art/workshop.py <output folder>
"""
import sys,os
from concurrent.futures import ThreadPoolExecutor
from designs import *
from PIL import Image,ImageChops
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
def advanced(k,x,y,s=1):
    k.r(x+2*s,y+1*s,14*s,10*s,rgb("5f7fa8"),OUT,1.3*s,2*s); k.r(x+5.5*s,y+3.5*s,7*s,5*s,AMB,OUT,1.1*s,1)
def bolt(k,x,y,s=1):
    c=k.c; c.new_path(); [c.line_to(x+a*s,y+b*s) for a,b in((7,0),(1,8),(5.4,8),(4,14),(11,5.4),(6.6,5.4),(9.4,0))]; c.close_path(); k.fs(rgb("f2c14a"),OUT,1.2*s)
def subcore_icon(k,x,y,s=1):
    k.r(x+1*s,y+7*s,14*s,5*s,DARK,OUT,1.2*s,1.5*s); k.e(x+8*s,y+5.5*s,5.5*s,CY,OUT,1.3*s); k.e(x+8*s,y+5.5*s,2*s,(1,1,1),None)
def save(k,name): k.save(os.path.join(OUTD,name)); Image.open(os.path.join(OUTD,name)).convert("RGB").quantize(256,dither=Image.Dither.NONE).save(os.path.join(OUTD,name),optimize=True)

# ---- art ---------------------------------------------------------------------------------------------------------------
def art():
    return dict(speaker=speaker_menu(3).sf,tower=tower(3,3).sf,gtower=grav_tower(4).sf,**{n:f("north",3).sf for n,f in STATIONS.items()},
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
    y=78; x=X; steel(k,x,y+1,1); x+=24; x+=text(k,x,y+12,str(cost[0]),14,WHITE_,True)+14
    if len(cost)>1: component(k,x,y,1.05); x+=23; x+=text(k,x,y+12,str(cost[1]),14,WHITE_,True)+16
    if len(cost)>2: advanced(k,x,y,1.05); x+=23; x+=text(k,x,y+12,"%d adv."%cost[2],14,WHITE_,True)+14
    if len(cost)>3: subcore_icon(k,x,y,1.05); x+=22; x+=text(k,x,y+12,"%d high"%cost[3],14,WHITE_,True)+14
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
NAMES={"CallIn":"Call-In"}

if __name__=="__main__":
    OUTD=sys.argv[1]; os.makedirs(OUTD,exist_ok=True); A=art()
    header(os.path.join(OUTD,"01_rimradio.gif")); title().save(os.path.join(ROOT,"About","Preview.png"),optimize=True)
    number=iter(range(2,99)); name=lambda n:"%02d_%s.png"%(next(number),n)
    banner(name("buildings"),"Radio Tower","one tower, to hear the rim and be heard",GOLDEN)
    card(name("radio_tower"),"Radio Tower","Misc · Broadcasting basics",A["tower"],(3,3),"50W / 200W",["The listening and radio stations need it, *anywhere on the map*.","Switch it to *transmit* to use the radio station.","Needs open sky. One per map. Its *Log* lists what came of it all."],GOLDEN,cost=(150,8))
    card(name("listening_station"),"Listening Station","Misc · Broadcasting basics",A["ListeningStation"],(3,1),"50W in use",["Finds *quests*, or *notices raids* hours early.","Uses *Intellectual*. Slaves can do it too, but not as well.","Several can run at once, each listening for *something else*."],GOLDEN,cell=72,cost=(75,3))
    card("04b_automated_listening_post.png","Automated Listening Post","Biotech only · Misc · Broadcasting basics",A["AutomatedListeningPost"],(2,1),"300W",["Uses a *high subcore* to listen to a frequency of your choice *automatically*.","*Half as effective* as a colonist, but it *works constantly*."],GOLDEN,cell=90,cost=(200,1,1,1))
    banner("06c_additional_buildings.png","Additional Buildings","a speaker, and a machine that listens",GOLDEN)
    card(name("radio_station"),"Radio Station","Misc · Radio communications",A["RadioStation"],(3,1),"100W in use",["Sends one of *five broadcasts*, one station at a time.","Uses *Social*, for speed and quality. The tower has to *transmit*.","Just having one brings *10% more* random quests."],GOLDEN,cell=72,cost=(100,3))
    card(name("intercom_station"),"Intercom Station","Misc · Broadcasting basics",A["IntercomStation"],(3,1),"50W in use",["Speaks to *your own colony*, in one of five ways.","Uses *Social*, for speed and for the chance that it works.","Heard *9 cells* around, through walls. Needs no tower."],GOLDEN,cell=72,cost=(75,1))
    card("06b_intercom_speaker.png","Intercom Speaker","Misc · Broadcasting basics",A["speaker"],(1,1),"10W while the intercom is in use",["Passes on what the *intercom station* announces, and calls for help.","Heard *9 cells* around, through walls.","Hangs on a wall. Can be switched on and off."],GOLDEN,cell=120,cost=(20,))
    banner(name("broadcasts"),"Radio Broadcast","five things a radio station can say",SKY)
    for n,l,a,b in(
        ("Goodwill","Kind words for a faction that could use some.","A faction of your choice likes you more: +2 to +10.","It comes out wrong, and you lose goodwill."),
        ("CallIn","The lines are open. Heard any good rumors?","A caller brings a new quest. Sometimes two.","A caller hangs up angry, and you lose goodwill."),
        ("Charity","Times are hard. Surely someone can spare a little?","A little silver, components, medicine or meals.","A friendly faction is annoyed by the begging."),
        ("Recruitment","There's a bed here with your name on it.","Someone asks to join. You can say no.","A faction resents the poaching.")): option(name({"CallIn":"call_in"}.get(n,n.lower())),NAMES.get(n,n)+" Broadcast",A["B_"+n],rgb(BROADCASTS[n]),l,("Answer",a,GOLDEN),("Backfire",b,RED))
    option(name("distress"),"Distress Broadcast",A["B_Distress"],rgb(BROADCASTS["Distress"]),"We're under attack. Is anyone out there?",("Effect","Help is 3 times as likely. Speakers rally colonists.",GOLDEN),("Needs","Hostiles on the map. Only allies send help.",SKY))
    banner(name("listening"),"Listening Sources","five things a listening station can hear",SKY)
    for n,t,l,a,b in(
        ("Chatter","Hostile Comms","They really should have changed that channel by now.","Most raids are noticed, and arrive 6 to 12 hours later.","None needed."),
        ("Distress","Distress Signals","Somebody out there needs help. You could be their hero.","Rescues, travellers in need, requests for aid.","None needed. Royalty, Ideology and Anomaly add more."),
        ("Ancient","Ghost Signals","Some machines never got the message that it's over.","Armories, warehouses, refineries, launch sites.","Needs Odyssey, or Ideology for ancient complexes."),
        ("Rumors","Weak Signals","A friend of a friend heard something. Honest.","Any quest the storyteller could offer.","None needed. DLCs add quests of their own."),
        ("Factions","Unencrypted Chatter","Everybody talks. Some of them forget who else has a radio.","Bandit camps, hidden stashes, prisoners.","None needed. Ideology and Odyssey add more.")): option(name("listen_"+n.lower()),t,A["L_"+n],rgb(TARGETS[n]),l,("Finds",a,GOLDEN),("DLC",b,SKY))
    banner(name("intercom"),"Intercom Shows","five things to tell your own colony, one at a time",SKY)
    grows="Five steps at most. Loses one every 8 hours."
    for i,(n,t,l,a,b) in enumerate((
        ("Mood","Morning Show","Good news, bad jokes and requests.","+1 mood for everyone, up to +5.",grows),
        ("Work","Motivational Speech","Goals, praise and a little friendly competition.","+2% work speed for everyone, up to +10%.",grows),
        ("Calm","Soothing Sounds","A soft voice and a few deep breaths.","Mental breaks start 2 points of mood later, up to 10.",grows),
        ("Ideology","Daily Sermon","Sermons and readings, in every room at once.","A little certainty every day, and harder to convert.","Needs the Ideology DLC."),
        ("Slaves","Suppress Slaves","A reminder of who is in charge.","Suppresses a little all the time, never completely.","Needs the Ideology DLC, and slaves on the map."))):
        if i==3: next(number) # 23 was an option that is gone. The live Steam page links to the other numbers.
        option(name("intercom_"+n.lower()),t,A["I_"+n],rgb(ANNOUNCEMENTS[n]),l,("Effect",a,GOLDEN),("Note",b,SKY))
    banner(name("gravships"),"Gravships","needs the Odyssey DLC",SKY)
    note="Odyssey · gravship substructure only"
    card(name("gravship_tower"),"Gravship Radio Tower",note,A["gtower"],(2,2),"50W / 200W",["The full radio tower on *four cells instead of nine*.","Keeps its settings through launch and landing.","Goes silent while parked beside a base that already has a tower."],SKY,cell=72,grav=True,cost=(150,8))
    for n,watts,cost,l in(
        ("Listening",50,(150,3,1),["The listening station, *one cell shorter*.","Same finds, same speed.","New landing site, new neighbours to listen to."]),
        ("Radio",100,(150,3,1),["The radio station, *one cell shorter*.","Same five broadcasts, same quality.","Progress is kept through a launch."]),
        ("Intercom",50,(100,3),["The intercom station, *one cell shorter*.","Same five uses, same effects.","Works in orbit. The crew can hardly walk away."])): card(name("gravship_%s_station"%n.lower()),"Gravship %s Station"%n,note,A["Grav%sStation"%n],(2,1),"%dW in use, 0W idle"%watts,l,SKY,cell=90,grav=True,cost=cost)
    banner(name("faq"),"FAQ","before you ask",GOLDEN)
