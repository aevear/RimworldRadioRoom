"""Draws every building and icon of the mod into Textures, except the light glow and the transmit icon, which are plain images.

python3 Source/Art/designs.py
"""
import os
from kit import *
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
HULL,NAVY,WHITE,INK=map(rgb,("7d8a9c","3f5570","c3c8cc","2c2f36"))
# ---- parts
def mixer(cols=(LITE,RED,AMB),body=DARK,seed=2,step=11):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); n=max(3,int((w-14)/step)); x0=(w-(n-1)*step)/2; rows=1 if d<44 else 2
        for r in range(rows):
            for i in range(n): k.knob(x0+i*step,8+r*10,3.6,cols[(i+r)%len(cols)],-2+i*.5)
        k.faders(x0,8+rows*10-1,n,step,d-rows*10-14,cols,seed)
    return f
def keys(col=CY):
    def f(k,w,d):
        k.plate(0,0,w,d,sh(DARK,.9),OUT,2.4,3); nx=int((w-8)/8); ny=max(2,int((d-6)/8))
        for i in range(nx):
            for j in range(ny): k.r(5+i*(w-9)/nx,4+j*(d-7)/ny,(w-9)/nx-2,(d-7)/ny-2,col if (i*3+j*5)%11==0 else STEEL,None,0,1)
    return f
def receiver(col=AMB,body=DARK):
    """A radio receiver, with one big tuning dial and a lit frequency scale."""
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); r=d*.3; x=w-r-9; k.e(x,d*.56,r,k.grad(d*.56-r,d*.56+r,sh(LITE,1.12),sh(LITE,.75)),OUT,2.4); k.l([(x,d*.56),(x+r*.5,d*.56-r*.6)],OUT,2.4,False)
        a=x-r-16; k.r(8,8,a,d*.34,sh(col,.45),OUT,2,2); [k.l([(8+a*(i+1)/9,11),(8+a*(i+1)/9,8+d*(.26 if i%2 else .17))],sh(col,1.25),1.6,False) for i in range(8)]; k.l([(8+a*.6,10),(8+a*.6,6+d*.34)],RED,2.2,False)
        n=max(2,int(a//15)); [k.knob(14+i*(a-10)/(n-1),d*.7,5,LITE,-2+i) for i in range(n)]
    return f
def map_(k,x,y,w,h,sea=sh(NAVY,.75),land=mix(GRN,CRM,.35),mark=RED):
    k.r(x,y,w,h,sea,OUT,2.4,3); c=k.c; c.save(); k.path(x+2,y+2,w-4,h-4,2); c.clip()
    for pts in(((.05,.2),(.24,.12),(.3,.3),(.2,.5),(.13,.42)),((.22,.55),(.31,.6),(.27,.92),(.23,.85)),((.42,.2),(.56,.12),(.6,.3),(.46,.38)),((.44,.44),(.58,.44),(.55,.85),(.49,.8)),((.6,.14),(.92,.16),(.88,.45),(.72,.55),(.63,.38)),((.8,.66),(.92,.68),(.9,.86),(.81,.84))):
        c.new_path(); [c.line_to(x+a*w,y+b*h) for a,b in pts]; c.close_path(); k.fs(land,OUT,1.4)
    c.restore(); [k.led(x+a*w,y+b*h,mark,2.6) for a,b in((.18,.3),(.52,.62),(.78,.32))]
def terminal(col):
    """A small tuning terminal: a wave on a screen above a row of knobs."""
    def f(k,w,d): k.plate(0,0,w,d,DARK,OUT,2.6,4); k.screen(4,4,w-8,d-17,"wave",col); [k.knob(11+i*(w-22)/5,d-7.5,3.4,(LITE,col)[i%2],-2+i*.6) for i in range(6)]
    return f
def buttons(cols=(CRM,RED,AMB,GRN),body=DARK,step=12):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); nx=int((w-8)/step); ny=max(1,int((d-6)/step)); a=(w-8)/nx; b=(d-7)/ny
        for i in range(nx):
            for j in range(ny): k.r(4+i*a+1.5,3.5+j*b+1.5,a-3,b-3,cols[(i*5+j*3)%len(cols)],OUT,1.5,2)
    return f
def handset(col=RED,body=DARK):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,5); k.l([(10,d*.32),(w-10,d*.32)],col,8,True,2.5); [k.r(x-8,d*.32-8,16,16,col,OUT,2.4,5) for x in(11,w-11)]
        [k.r(w/2-15+i*11,d*.62+j*7,8,5,CRM,OUT,1.2,1) for i in range(3) for j in range(2)]
    return f
def sheet(k,w,d): k.paper(w/2,d/2,w,d,.1)
# ---- parts standing on the desk
def goose(k,x,y,t=1,ring=RED):
    """Paging microphone: a push button on the base and a bent neck."""
    y=max(y,58*t+6); k.shadow(x,y+3,22*t,9*t,.4); k.r(x-17*t,y-9*t,34*t,17*t,STEEL,OUT,2.6,4*t); k.r(x+3*t,y-5*t,10*t,8*t,ring,OUT,1.6,2)
    k.c.new_path()
    for f,w in((OUT,7.5*t),(LITE,3.5*t)): k.c.new_path(); k.c.move_to(x-8*t,y-4*t); k.c.curve_to(x-14*t,y-34*t,x-8*t,y-46*t,x+3*t,y-46*t); k.c.set_source_rgb(*f); k.c.set_line_width(w); k.c.stroke()
    k.r(x+1*t,y-54*t,19*t,16*t,DARK,OUT,2.6,6*t); k.l([(x+6*t,y-53*t),(x+6*t,y-39*t)],ring,2.6*t,False)
def horn(k,x,y,t=1,col=CRM):
    """Horn loudspeaker. Its mouth faces the viewer."""
    x=max(x,21*t+6); y=max(y,46*t+6); k.shadow(x,y+3,20*t,8*t,.4); k.r(x-9*t,y-6*t,18*t,10*t,DARK,OUT,2.4,3); k.l([(x,y-5*t),(x,y-16*t)],STEEL,5*t)
    k.e(x,y-26*t,19*t,k.grad(y-45*t,y-7*t,sh(col,1.12),sh(col,.78)),OUT,3); k.e(x,y-26*t,13.5*t,sh(col,.55),OUT,1.6); k.e(x,y-26*t,8*t,sh(col,.32),None); k.e(x,y-26*t,4.5*t,LITE,OUT,1.8)
def subcore(k,x,y,t=1,col=CY):
    """A high subcore in its cradle: a glowing ball that does the listening."""
    y=max(y,34*t+6); k.shadow(x,y+3,26*t,10*t,.4); k.r(x-21*t,y-9*t,42*t,18*t,DARK,OUT,2.6,5*t); k.glow(x,y-17*t,34*t,col,.55); k.e(x,y-17*t,16*t,k.grad(y-33*t,y-1*t,sh(col,1.25),sh(col,.55)),OUT,3)
    k.e(x,y-17*t,9*t,None,sh(col,.45),2); k.e(x,y-17*t,4*t,(1,1,1),None); k.e(x-6*t,y-24*t,2.6*t,(1,1,1),None); [k.r(x+d*17*t-4*t,y-22*t,8*t,20*t,STEEL,OUT,2.2,3*t) for d in(-1,1)]
# ---- parts for the back panel
def grille(k,x,y,w,h,col=STEEL): k.r(x,y,w,h,sh(col,.45),OUT,2.4,4); [k.e(x+6+i*(w-12)/max(1,int(w/8)-1),y+6+j*(h-12)/max(1,int(h/8)-1),1.9,sh(col,1.3),None) for i in range(int(w/8)) for j in range(max(1,int(h/8)))]
def radar(k,x,y,r,col=GRN):
    k.e(x,y,r,DARK,OUT,2.6); k.e(x,y,r*.85,sh(col,.38),None); [k.e(x,y,r*q,None,sh(col,.75),1.2) for q in(.3,.58)]; c=k.c; c.new_path(); c.move_to(x,y); c.arc(x,y,r*.83,-1.5,-.6); c.close_path(); c.set_source_rgba(*sh(col,1.2),.5); c.fill(); k.l([(x,y),(x+r*.68,y-r*.47)],sh(col,1.4),2,False); [k.e(x+a*r,y+b*r,2.4,sh(col,1.5),None) for a,b in((-.4,-.3),(.2,.5),(.5,-.1))]
def clock(k,x,y,r,a=-1,b=.6): k.e(x,y,r,CRM,OUT,2.6); k.l([(x,y),(x+math.cos(a)*r*.68,y+math.sin(a)*r*.68)],OUT,2,False); k.l([(x,y),(x+math.cos(b)*r*.48,y+math.sin(b)*r*.48)],OUT,2.6,False)
def rack(k,l,h,n,cols,body=DARK):
    w=(l-8)/n
    for i in range(n): k.c.save(); k.c.translate(4+i*w,3); receiver(cols[i%len(cols)],body)(k,w-3,h-6); k.c.restore()
def deck(k,col,lit,clamp):
    """A ship's desk: deck clamps and a lit strip along the front, so it is easy to tell apart."""
    k.desk(col,14); s=k.M
    for x in(s+7,k.w-s-31): k.r(x,k.h-s-11,24,8,clamp,OUT,1.8,2)
    k.r(k.w/2-22,k.h-s-9.5,44,5,lit,OUT,1.4,2)
def shipback(col,lit): return lambda k,l,h:(k.vents(l*.08,8,l*.2,h-16,3,sh(col,.5)),k.vents(l*.72,8,l*.2,h-16,3,sh(col,.5)),k.r(l*.36,h/2-4,l*.28,7,lit,OUT,1.6,2))
def make(L,col,hutch,flats=(),props=(),ship=None,hc=DARK,hh=38):
    """A desk of L x 1 cells. hutch draws the back panel, flats lie on the desk, props stand on it. ship has the colors of a gravship desk's light strip and clamps."""
    def f(face,scale=1):
        k=Desk(L,1,face,scale); deck(k,col,*ship) if ship else k.desk(col,14)
        k.hutch(10,hh,hc,hutch,shipback(hc,ship[0]) if ship else None)
        for a in flats: k.flat(*a)
        k.props(*[(u,v,(lambda x,y,g=g:g(k,x,y))) for u,v,g in props]); k.finish(); return k
    return f
# ---- the stations: each takes the side it is seen from
radio_station=make(3,NAVY,
    lambda k,l,h:(map_(k,l*.3,3,l*.4,h-6),[clock(k,l*q,h/2,h/2-5,a,a+2) for q,a in((.07,-1),(.17,.4),(.83,-2),(.93,2))]),
    [(.23,.42,26,34,sheet),(.32,.45,26,34,sheet),(.76,.42,90,36,keys(AMB))],
    [(.57,.3,lambda k,x,y:k.mic_cond(x,y,1.05,LITE,RED)),(.08,.4,lambda k,x,y:k.mug(x,y))],hc=sh(NAVY,.7))
listening_station=make(3,sh(STEEL,.85),
    lambda k,l,h:rack(k,l,h,4,(AMB,GRN,CY,AMB)),
    [(.44,.42,96,42,terminal(GRN)),(.83,.42,84,40,mixer((LITE,AMB,GRN)))],
    [(.15,.4,lambda k,x,y:k.phones(x,y,1.15,DARK,RED)),(.65,.4,lambda k,x,y:k.mug(x,y))],hc=INK,hh=42)
intercom_station=make(3,sh(STEEL,.9),
    lambda k,l,h:(grille(k,5,4,l*.3,h-8),k.screen(l*.34,3,l*.32,h-6,"wave",AMB),grille(k,l*.7-5,4,l*.3,h-8)),
    [(.27,.42,60,38,buttons()),(.67,.42,60,38,mixer((LITE,RED)))],
    [(.08,.25,lambda k,x,y:horn(k,x,y,1.2)),(.92,.25,lambda k,x,y:horn(k,x,y,1.2)),(.53,.3,lambda k,x,y:goose(k,x,y,1.1))])
grav_radio_station=make(2,HULL,
    lambda k,l,h:(k.screen(l*.03,3,l*.4,h-6,"bars",CY,5),k.screen(l*.46,3,l*.51,h-6,"wave")),
    [(.2,.42,76,38,mixer((CY,LITE,STEEL),sh(DARK,.9)))],
    [(.68,.2,lambda k,x,y:k.mic_cond(x,y,1.05)),(.89,.4,lambda k,x,y:k.phones(x,y,.85,DARK,CY))],(CY,AMB))
grav_listening_station=make(2,HULL,
    lambda k,l,h:(radar(k,25,h/2,h/2-2),k.screen(l*.21,3,l*.58,h-6,"wave",GRN),radar(k,l-25,h/2,h/2-2)),
    [(.5,.42,92,34,keys(GRN))],
    [(.13,.4,lambda k,x,y:k.phones(x,y,.95,DARK,GRN)),(.87,.4,lambda k,x,y:k.mug(x,y))],(GRN,AMB),hh=42)
grav_intercom_station=make(2,WHITE,
    lambda k,l,h:(grille(k,5,4,l*.44,h-8),k.screen(l*.5,3,l*.47,h-6,"wave")),
    [(.2,.42,66,42,handset(CY,STEEL)),(.82,.42,70,38,buttons((CY,WHITE,LITE),STEEL))],
    [(.6,.35,lambda k,x,y:goose(k,x,y,1,CY))],(CY,STEEL),sh(WHITE,.8))
automated_post=make(2,INK,
    lambda k,l,h:(receiver(CY)(k,l*.36,h),k.screen(l*.38,3,l*.36,h-6,"scope",CY),radar(k,l-28,h/2,h/2-3,CY)),
    [(.2,.42,62,34,mixer((CY,LITE,STEEL),sh(DARK,.9))),(.8,.42,62,34,terminal(CY))],
    [(.5,.3,lambda k,x,y:subcore(k,x,y,1.05))],hc=sh(STEEL,.8),hh=40)
STATIONS={"RadioStation":radio_station,"ListeningStation":listening_station,"IntercomStation":intercom_station,"AutomatedListeningPost":automated_post,"GravRadioStation":grav_radio_station,"GravListeningStation":grav_listening_station,"GravIntercomStation":grav_intercom_station}
# ---- the wall speaker, drawn where the game's wall lamp is on its canvas: the game moves it onto the wall
def speaker(face,scale=1):
    k=K(128,128,scale)
    if face=="north": # on the wall behind, seen from the front
        k.shadow(64,108,36,9,.35); k.box(26,64,76,42,6,STEEL,7); grille(k,33,69,40,26); k.e(87,79,6.5,k.grad(72,86,sh(LITE,1.1),sh(LITE,.75)),OUT,2); k.led(87,92,AMB,2.8)
    elif face=="south": # on the wall in front, so only its top shows
        k.box(28,2,72,15,6,STEEL,4)
    else: # on the wall to the right, so its front faces left
        k.r(2,17,11,44,sh(STEEL,.5),OUT,2.4,3); k.box(10,10,19,64,8,STEEL,4); k.led(19,59,AMB,2.6)
    return k
def speaker_menu(scale=1):
    """The same as on a wall, but in the middle."""
    k=K(128,128,scale); k.c.translate(64,64); k.c.scale(1.4,1.4); k.c.translate(-64,-85); k.box(26,64,76,42,6,STEEL,7); grille(k,33,69,40,26); k.e(87,79,6.5,k.grad(72,86,sh(LITE,1.1),sh(LITE,.75)),OUT,2); k.led(87,92,AMB,2.8); return k
# ---- towers
def lerp(a,b,t): return (a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t)
def beacon(k,x,y,r=13): k.glow(x,y,r*3.2,RED,.6); k.e(x,y,r,k.grad(y-r,y+r,sh(RED,1.35),sh(RED,.8))); k.e(x-r*.3,y-r*.35,r*.25,(1,.85,.8),None)
def tower(n,scale=1):
    """Square lattice mast, seen from above."""
    k=K(128*n,128*n,scale); q=n/3; k.c.scale(q,q); k.LW=3/q**.7; base=rgb("8b8a84")
    k.box(8,8,368,368,20,base,8); k.r(38,34,308,302,sh(base,.72),OUT,3,4); m=(192,180)
    k.bolts(8,8,368,348,15,6,LITE)
    c0=[(44,40),(340,40),(340,330),(44,330)]; t4=[(m[0]+a*50,m[1]+b*50) for a,b in((-1,-1),(1,-1),(1,1),(-1,1))]; lv=(0,.42,.76,1); W=9
    k.shadow(200,200,150,140,.35)
    for i in range(len(lv)-1):
        a=[lerp(p,q_,lv[i]) for p,q_ in zip(c0,t4)]; b=[lerp(p,q_,lv[i+1]) for p,q_ in zip(c0,t4)]
        for j in range(4): h=(j+1)%4; k.l([a[j],b[h]],LITE,4.5); k.l([a[h],b[j]],LITE,4.5)
        for j in range(4): h=(j+1)%4; k.l([a[j],a[h]],STEEL if i else sh(STEEL,.85),6)
        for j in range(4): k.l([a[j],b[j]],RED if i%2==0 else CRM,W)
    for p in c0: k.r(p[0]-14,p[1]-14,28,28,STEEL,OUT,3,3); k.e(*p,5,DARK,OUT,1.5)
    for x,y,w,h in((126,112,20,136),(238,112,20,136),(140,98,104,20),(140,242,104,20)): k.r(x,y,w,h,CRM,OUT,3,4)
    k.box(142,126,100,112,14,DARK,5); beacon(k,192,176,19); return k
def grav_tower(scale=1):
    """The same mast under armour plates, with a light strip on each. The game's glow expects the lamp at (192,168)."""
    k=K(256,256,scale); k.c.scale(2/3,2/3); k.LW=4; m=(192,170)
    k.box(8,8,368,368,20,HULL,14); k.r(34,30,316,310,sh(HULL,.6),OUT,3.5,8); k.bolts(8,8,368,348,14,6,LITE)
    for x in(96,240): k.r(x,361,48,9,AMB,OUT,2.4,2)
    k.r(160,362,64,7,CY,OUT,2,2)
    c0=[(46,42),(338,42),(338,328),(46,328)]; t4=[(m[0]+a*44,m[1]+b*44) for a,b in((-1,-1),(1,-1),(1,1),(-1,1))]; lv=[[lerp(p,q,v) for p,q in zip(c0,t4)] for v in(0,.36,.7,1)]
    for i,(a,b) in enumerate(zip(lv,lv[1:])):
        for j,light in enumerate((1.12,.92,.74,.92)):
            h=(j+1)%4; at=lambda u,v:lerp(lerp(a[j],a[h],u),lerp(b[j],b[h],u),v)
            poly(k,(a[j],a[h],b[h],b[j]),sh(DARK,.8)); [k.l([at(u,.1),at(v,.9)],LITE,4) for u,v in((.04,.3),(.96,.7))]
            poly(k,(at(.2,.1),at(.8,.1),at(.74,.9),at(.26,.9)),sh(STEEL if i%2 else HULL,light)); k.l([at(.36,.5),at(.64,.5)],CY,5,True,1.8)
        for j in range(4): k.l([a[j],a[(j+1)%4]],STEEL,7)
        for j in range(4): k.l([a[j],b[j]],CRM if i%2 else RED,15)
    for p in c0: k.r(p[0]-17,p[1]-17,34,34,STEEL,OUT,3.5,5); k.e(*p,8,CY,OUT,2.4)
    k.glow(*m,101,CY,.6); k.box(148,124,88,98,12,HULL,10); k.r(159,134,66,64,DARK,OUT,3,7); k.r(165,140,54,52,None,CY,3,5); beacon(k,192,168,16); return k
# ---- icons for the stations' choices, on a 128 x 128 canvas
BROADCASTS={"Goodwill":"49a35c","CallIn":"8b6aa8","Charity":"d9a53a","Recruitment":"4a7bc8","Distress":"d9702c"}
TARGETS={"Chatter":"b5423c","Distress":"d9702c","Ancient":"2b97a3","Rumors":"d9a53a","Factions":"8b6aa8"}
ANNOUNCEMENTS={"Mood":"d9a53a","Work":"4a7bc8","Calm":"2b97a3","Ideology":"8b6aa8","Slaves":"8a5a44"}
PALE=rgb("f6f1e4")
def poly(k,pts,f=PALE): k.c.new_path(); [k.c.line_to(*p) for p in pts]; k.c.close_path(); k.fs(f,OUT,3)
def heart(k):
    c=k.c; c.new_path(); c.move_to(64,88); c.curve_to(34,68,40,44,53,44); c.curve_to(60,44,64,50,64,54); c.curve_to(64,50,68,44,75,44); c.curve_to(88,44,94,68,64,88); c.close_path(); k.fs(PALE,OUT,3)
def phone(k):
    """The receiver of a telephone, off the hook."""
    c=k.c; c.save(); c.translate(64,64); c.rotate(-.7)
    for f,w in((OUT,17),(PALE,11)): c.new_path(); c.arc(0,17,27,math.pi*1.12,math.pi*1.88); c.set_source_rgb(*f); c.set_line_width(w); c.stroke()
    for d in(-1,1): k.r(d*25-9,3,18,17,PALE,OUT,3,4); k.l([(d*25-5,15),(d*25+5,15)],RED,3,False)
    c.restore()
def gift(k): k.r(42,58,44,29,PALE,OUT,3,2); k.r(38,48,52,12,PALE,OUT,3,2); k.l([(64,50),(64,85)],RED,6,False); [k.e(64+d*8,42,7,None,OUT,8,5) or k.e(64+d*8,42,7,None,RED,4,5) for d in(-1,1)]
def person(k):
    c=k.c; c.new_path(); c.arc(64,88,23,math.pi,0); c.close_path(); k.fs(PALE,OUT,3); k.e(64,51,12,PALE,OUT,3)
def alarm(k): poly(k,((64,36),(91,84),(37,84))); k.l([(64,53),(64,67)],OUT,6,False); k.e(64,76,3.4,OUT,None)
def flags(k):
    for d in(1,-1): k.l([(64-d*20,90),(64+d*14,42)],LITE,4); poly(k,((64+d*14,40),(64+d*32,50),(64+d*23,64),(64+d*4,54)),PALE if d>0 else RED)
def ruin(k):
    k.r(38,81,52,8,PALE,OUT,3,1)
    for x,y in((44,54),(59,54),(74,64)): k.r(x,y,10,81-y,PALE,OUT,3,0)
    poly(k,((38,54),(38,48),(55,37),(73,48),(73,54)))
def bubble(k):
    k.r(38,42,46,31,PALE,OUT,3,8); poly(k,((48,71),(46,86),(62,72))); k.r(47,70,17,4,PALE,None,0,0); [k.l([(61+d*9-7,51),(61+d*9+2,55)] if d<0 else [(61+d*9+7,51),(61+d*9-2,55)],OUT,3.6,False) for d in(-1,1)]; [k.e(61+d*9,60,3.4,RED,None) for d in(-1,1)]
def rumors(k):
    """Two people talking over each other."""
    for x,y,d,f in((55,50,-1,sh(PALE,.72)),(74,69,1,PALE)):
        poly(k,((x+d*4,y+8),(x+d*19,y+22),(x+d*15,y+5)),f); k.r(x-21,y-13,42,26,f,OUT,3,9); k.r(x+d*8-6,y+4,12,6,f,None,0,1); [k.e(x+i*10,y,3.2,OUT,None) for i in(-1,0,1)]
def face(k):
    k.e(64,64,25,PALE,OUT,3); [k.e(64+d*9,57,3.6,OUT,None) for d in(-1,1)]; k.c.new_path(); k.c.arc(64,65,13,.25,math.pi-.25); k.c.set_source_rgb(*OUT); k.c.set_line_width(4.5); k.c.stroke()
def pick(k):
    k.l([(46,88),(76,50)],LITE,6,True,3); c=k.c
    for f,w in((OUT,14),(PALE,8)): c.new_path(); c.move_to(48,44); c.curve_to(66,36,86,46,92,70); c.set_source_rgb(*f); c.set_line_width(w); c.stroke()
def moon(k):
    c=k.c; c.new_path(); c.arc(62,65,26,-.95,math.pi*1.25); c.curve_to(48,62,66,72,80,44); c.close_path()
    c.new_path(); c.arc(60,64,27,.1,math.pi*1.4); c.arc_negative(71,54,22,math.pi*1.22,.55); c.close_path(); k.fs(PALE,OUT,3); [k.l([(x,y),(x+s,y),(x,y+s),(x+s,y+s)],PALE,3) for x,y,s in((74,44,10),(88,58,7))]
def book(k):
    for d in(-1,1): poly(k,((64,50),(64+d*28,44),(64+d*28,78),(64,85))); [k.l([(64+d*7,58+i*8),(64+d*22,55+i*8)],sh(PALE,.6),2.6,False) for i in range(3)]
    k.l([(64,50),(64,85)],OUT,3,False)
def chain(k):
    for x,y in((48,76),(80,52)):
        k.c.save(); k.c.translate(x,y); k.c.rotate(-.64); k.r(-17,-10,34,20,None,OUT,12,10); k.r(-17,-10,34,20,None,PALE,6,10); k.c.restore()
    k.l([(55,71),(73,57)],PALE,6,True,3)
def broadcast_icon(n,scale=1):
    """Something sent out: waves on both sides."""
    k=K(128,128,scale); col=rgb(BROADCASTS[n])
    for r in(47,58):
        for a in(0,math.pi):
            for f,w in((OUT,10),(sh(col,1.2),5)): k.c.new_path(); k.c.arc(64,64,r,a-.62,a+.62); k.c.set_source_rgb(*f); k.c.set_line_width(w); k.c.stroke()
    k.e(64,64,40,k.grad(24,104,sh(col,1.12),sh(col,.85)),OUT,4); dict(Goodwill=heart,CallIn=phone,Charity=gift,Recruitment=person,Distress=alarm)[n](k); return k
def target_icon(n,scale=1):
    """Something picked up: a scope around it."""
    k=K(128,128,scale); col=rgb(TARGETS[n]); k.e(64,64,56,k.grad(8,120,sh(LITE,1.05),STEEL),OUT,4); k.e(64,64,46,k.grad(18,110,sh(col,.85),sh(col,.6)),OUT,3)
    k.e(64,64,34,None,sh(col,1.3),2); [k.l([(64+a*39,64+b*39),(64+a*46,64+b*46)],sh(col,1.5),3,False) for a,b in((0,1),(0,-1),(1,0),(-1,0))]
    dict(Chatter=bubble,Distress=alarm,Ancient=ruin,Rumors=rumors,Factions=flags)[n](k); return k
def intercom_icon(n,scale=1):
    """Something said out loud: a speech bubble around it."""
    k=K(128,128,scale); col=rgb(ANNOUNCEMENTS[n]); c=k.c
    for f,w in((OUT,8),(None,0)): c.new_path(); c.arc(64,60,51,math.pi*.80,math.pi*2.64); c.line_to(22,120); c.close_path(); f and (c.set_source_rgb(*f),c.set_line_width(w),c.stroke()) or k.fs(k.grad(8,116,sh(col,1.12),sh(col,.82)),None)
    c.save(); c.translate(0,-4); dict(Mood=face,Work=pick,Calm=moon,Ideology=book,Slaves=chain)[n](k); c.restore(); return k
if __name__=="__main__":
    def out(k,p): p=os.path.join(ROOT,"Textures",p+".png"); os.makedirs(os.path.dirname(p),exist_ok=True); k.save(p)
    for n,fn in STATIONS.items():
        for f in("north","south","east"): out(fn(f),"Things/Building/RR_%s/RR_%s_%s"%(n,n,f))
    for f in("north","south","east"): out(speaker(f),"Things/Building/RR_IntercomSpeaker/RR_IntercomSpeaker_"+f)
    out(speaker_menu(),"Things/Building/RR_IntercomSpeaker/RR_IntercomSpeaker_MenuIcon")
    out(tower(3),"Things/Building/RR_RadioTower"); out(grav_tower(),"Things/Building/RR_GravRadioTower")
    for n in BROADCASTS: out(broadcast_icon(n),"UI/Commands/RR_Broadcast_"+n)
    for n in TARGETS: out(target_icon(n),"UI/Commands/RR_Listen_"+n)
    for n in ANNOUNCEMENTS: out(intercom_icon(n),"UI/Commands/RR_Intercom_"+n)
