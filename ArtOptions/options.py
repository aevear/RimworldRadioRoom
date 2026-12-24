"""Art options for the 3x1 stations and their 2x1 gravship versions. python3 -B ArtOptions/options.py"""
import os,sys
HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,os.path.join(HERE,"..","Source","Art"))
from designs import *
from PIL import Image,ImageDraw,ImageFont
WALNUT,OAK,CREAM,TEAL,RUST,WHITE,BRASS,INK,MAROON=map(rgb,("6e4631","9a6b3f","cfc3a0","3f7673","8a5538","c3c8cc","c39a4a","2c2f36","7a3436"))
# ---- parts lying on the desk
def turntable(col=RED,body=DARK):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); r=d/2-5; x=r+6; k.e(x,d/2,r,INK,OUT,2.4)
        for q in(.82,.64): k.e(x,d/2,r*q,None,sh(DARK,1.25),1.3)
        k.e(x,d/2,r*.4,col,OUT,1.6); k.e(x,d/2,2,CRM,None); X=w-9; k.l([(X,9),(X,d*.6),(x+r*.55,d*.72)],LITE,3); k.e(X,9,4.5,STEEL,OUT,1.8)
    return f
def buttons(cols=(CRM,RED,AMB,GRN),body=DARK,step=12):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); nx=int((w-8)/step); ny=max(1,int((d-6)/step)); a=(w-8)/nx; b=(d-7)/ny
        for i in range(nx):
            for j in range(ny): k.r(4+i*a+1.5,3.5+j*b+1.5,a-3,b-3,cols[(i*5+j*3)%len(cols)],OUT,1.5,2)
    return f
def typewriter(k,w,d):
    k.r(w*.18,-10,w*.64,20,CRM,OUT,2,1); [k.l([(w*.25,-6+i*5),(w*(.7-.1*(i%2)),-6+i*5)],sh(CRM,.6),1.5,False) for i in range(2)]
    k.r(0,6,w,9,LITE,OUT,2.4,4); k.plate(4,12,w-8,d-12,sh(TEAL,.7),OUT,2.6,5)
    for j in range(3): [k.e(12+j*2+i*(w-26)/7,21+j*(d-24)/3,2.6,CRM,OUT,1.1) for i in range(8)]
def handset(col=RED,body=DARK):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,5); k.l([(10,d*.32),(w-10,d*.32)],col,8,True,2.5); [k.r(x-8,d*.32-8,16,16,col,OUT,2.4,5) for x in(11,w-11)]
        [k.r(w/2-15+i*11,d*.62+j*7,8,5,CRM,OUT,1.2,1) for i in range(3) for j in range(2)]
    return f
def crate(k,w,d): k.plate(0,0,w,d,OAK,OUT,2.6,2); [k.l([(3,d*i/3),(w-3,d*i/3)],sh(OAK,.6),2,False) for i in(1,2)]
def cable(col): return lambda k,w,d:(k.c.new_path(),k.c.move_to(0,d/2),k.c.curve_to(w*.3,-d,w*.6,d*2,w,d/2),k.fs(None,OUT,6),k.c.new_path(),k.c.move_to(0,d/2),k.c.curve_to(w*.3,-d,w*.6,d*2,w,d/2),k.fs(None,col,3))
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
def dish(k,x,y,t=1,col=WHITE):
    x=max(x,26*t+6); y=max(y,56*t+6); k.shadow(x,y+3,20*t,8*t,.4); k.e(x,y,12*t,DARK,OUT,2.4,7*t); k.l([(x,y-2),(x,y-20*t)],STEEL,5*t)
    k.e(x,y-32*t,24*t,k.grad(y-54*t,y-10*t,sh(col,.72),sh(col,1.1)),OUT,3,20*t); k.e(x,y-32*t,15*t,None,sh(col,.62),1.8,12.5*t)
    for a in(-1,1): k.l([(x+a*15*t,y-24*t),(x,y-36*t)],DARK,2,False)
    k.e(x,y-37*t,4.5*t,RED,OUT,2)
def chimes(k,x,y,t=1):
    x=max(x,27*t+6); y=max(y,50*t+6); k.shadow(x,y+3,26*t,8*t,.4); k.r(x-24*t,y-6*t,48*t,11*t,WALNUT,OUT,2.6,3)
    for d in(-1,1): k.l([(x+d*21*t,y-6*t),(x+d*21*t,y-47*t)],WALNUT,4*t)
    k.l([(x-22*t,y-47*t),(x+22*t,y-47*t)],WALNUT,4.5*t); [k.r(x-15.5*t+i*8*t,y-44*t,6*t,(33-i*5)*t,BRASS,OUT,1.8,2) for i in range(4)]
# ---- parts for the back panel
def cone(k,x,y,r,col=STEEL): k.e(x,y,r,DARK,OUT,2.6); k.e(x,y,r*.74,sh(col,.75),OUT,1.5); k.e(x,y,r*.3,LITE,OUT,1.5)
def grille(k,x,y,w,h,col=STEEL): k.r(x,y,w,h,sh(col,.45),OUT,2.4,4); [k.e(x+6+i*(w-12)/max(1,int(w/8)-1),y+6+j*(h-12)/max(1,int(h/8)-1),1.9,sh(col,1.3),None) for i in range(int(w/8)) for j in range(max(1,int(h/8)))]
def jacks(k,x,y,w,h,n=16,rows=3):
    k.r(x,y,w,h,INK,OUT,2.4,3); P=lambda i,j:(x+9+i*(w-18)/(n-1),y+7+j*(h-14)/(rows-1)); [k.e(*P(i,j),3,BRASS,OUT,1.2) for i in range(n) for j in range(rows)]
    for a,b,c in((1,6,RED),(4,2,AMB),(9,13,CY),(14,10,GRN)):
        for f,q in((OUT,5.5),(c,2.8)): k.c.new_path(); k.c.move_to(*P(a,0)); k.c.curve_to(P(a,0)[0],y+h*1.25,P(b,1)[0],y+h*1.25,*P(b,1)); k.c.set_source_rgb(*f); k.c.set_line_width(q); k.c.stroke()
def plan(k,x,y,w,h,col=CY):
    """Floor plan of the colony. Lit rooms are being addressed."""
    k.r(x,y,w,h,sh(col,.3),OUT,2.4,3); x+=5;y+=5;w-=10;h-=10
    for a,b,c,d,f in((0,0,.24,.55,AMB),(.24,0,.3,.55,None),(.54,0,.2,1,GRN),(.74,0,.26,.45,None),(.74,.45,.26,.55,AMB),(0,.55,.54,.45,None)): k.r(x+a*w,y+b*h,c*w,d*h,mix(sh(col,.4),f,.6) if f else sh(col,.42),sh(col,1.25),1.6,0)
def radar(k,x,y,r,col=GRN):
    k.e(x,y,r,DARK,OUT,2.6); k.e(x,y,r*.85,sh(col,.38),None); [k.e(x,y,r*q,None,sh(col,.75),1.2) for q in(.3,.58)]; c=k.c; c.new_path(); c.move_to(x,y); c.arc(x,y,r*.83,-1.5,-.6); c.close_path(); c.set_source_rgba(*sh(col,1.2),.5); c.fill(); k.l([(x,y),(x+r*.68,y-r*.47)],sh(col,1.4),2,False); [k.e(x+a*r,y+b*r,2.4,sh(col,1.5),None) for a,b in((-.4,-.3),(.2,.5),(.5,-.1))]
def clock(k,x,y,r,a=-1,b=.6): k.e(x,y,r,CRM,OUT,2.6); k.l([(x,y),(x+math.cos(a)*r*.68,y+math.sin(a)*r*.68)],OUT,2,False); k.l([(x,y),(x+math.cos(b)*r*.48,y+math.sin(b)*r*.48)],OUT,2.6,False)
def cork(k,x,y,w,h):
    k.r(x,y,w,h,mix(OAK,CRM,.3),OUT,2.4,2); pts=[]
    for i,(a,b) in enumerate(((.08,.4),(.27,.55),(.47,.4),(.68,.58),(.9,.42))): k.paper(x+a*w,y+b*h,19,h*.55,(-.12,.1,.05,-.08,.12)[i]); pts.append((x+a*w,y+b*h-h*.2))
    k.l(pts,RED,2,False); [k.e(*p,2.8,RED,OUT,1.2) for p in pts]
def rack(k,l,h,n,cols,body=DARK):
    w=(l-8)/n
    for i in range(n): k.c.save(); k.c.translate(4+i*w,3); receiver(cols[i%len(cols)],body)(k,w-3,h-6); k.c.restore()
def deck2(k,col=HULL,lit=CY,clamp=AMB):
    k.desk(col,14); s=k.M
    for x in(s+7,k.w-s-31): k.r(x,k.h-s-11,24,8,clamp,OUT,1.8,2)
    k.r(k.w/2-22,k.h-s-9.5,44,5,lit,OUT,1.4,2)
def shipback(col,lit): return lambda k,l,h:(k.vents(l*.08,8,l*.2,h-16,3,sh(col,.5)),k.vents(l*.72,8,l*.2,h-16,3,sh(col,.5)),k.r(l*.36,h/2-4,l*.28,7,lit,OUT,1.6,2))
def pa(k,w,d): k.paper(w/2,d/2,w,d,.1)
FLIP=lambda k:1 if k.face=="east" else -1
def make(L,col,hutch,flats=(),props=(),grain=False,ship=None,hc=None,hh=38,dep=10):
    def f(face,scale=1):
        k=Desk(L,1,face,scale)
        if ship: deck2(k,col,*ship)
        else: k.desk(col,14); grain and wood(k,col)
        b=hc or DARK; k.hutch(dep,hh,b,hutch,shipback(b,ship[0]) if ship else None)
        for a in flats: k.flat(*a)
        k.props(*[(u,v,(lambda x,y,g=g:g(k,x,y))) for u,v,g in props]); k.finish(); return k
    return f
S=lambda x,w,kind,col=CY,seed=1:lambda k,l,h:k.screen(x*l,3,w*l,h-6,kind,col,seed)
def many(*fs): return lambda k,l,h:[f(k,l,h) for f in fs]
SETS={
"RadioStation":(3,[
 ("Classic Studio","Walnut, foam wall, ON AIR sign, two mics",make(3,WALNUT,lambda k,l,h:(k.foam(4,3,l-8,h-6,FOAMC,15),onair(k,l/2-34,h/2-11,68,22)),[(.5,.42,104,42,mixer()),(.3,.4,22,28,pa),(.7,.4,22,28,pa)],[(.12,.3,lambda k,x,y:k.mic_dyn(x,y,1.1)),(.88,.3,lambda k,x,y:k.mic_dyn(x,y,1.1,LITE,CY,FLIP(k)))],True,hc=sh(FOAMC,1.2))),
 ("Record Deck","Two turntables with a mixer between them",make(3,INK,lambda k,l,h:([cone(k,x,h/2,h/2-4) for x in(24,60,l-60,l-24)],k.screen(86,3,l-172,h-6,"bars",CY,5)),[(.17,.45,84,50,turntable()),(.83,.45,84,50,turntable(CY)),(.5,.42,72,46,mixer())],[(.68,.3,lambda k,x,y:k.mic_dyn(x,y,.95,LITE,RED))],hc=MAROON)),
 ("News Desk","Navy desk, map and clocks, one studio mic",make(3,NAVY,lambda k,l,h:(map_(k,l*.3,3,l*.4,h-6),[clock(k,l*q,h/2,h/2-5,a,a+2) for q,a in((.07,-1),(.17,.4),(.83,-2),(.93,2))]),[(.27,.42,26,34,pa),(.36,.45,26,34,pa),(.76,.42,90,36,keys(AMB))],[(.54,.3,lambda k,x,y:k.mic_cond(x,y,1.05,LITE,RED)),(.09,.4,lambda k,x,y:k.mug(x,y))],hc=sh(NAVY,.7))),
 ("Valve Console","Cream and teal, big dials, chrome mic",make(3,CREAM,lambda k,l,h:([k.gauge(26+i*36,h/2,14,-2.2+i*.4) for i in range(3)],grille(k,l*.36,4,l*.28,h-8,BRASS),[k.gauge(l-26-i*36,h/2,14,-1-i*.4) for i in range(3)]),[(.22,.42,110,42,receiver(AMB,TEAL)),(.79,.42,104,42,mixer((CRM,RED,BRASS),TEAL))],[(.5,.3,lambda k,x,y:k.mic_dyn(x,y,1.15,WHITE,TEAL))],hc=TEAL)),
 ("Pirate Radio","Rusty scrap, crates, cables, odd receivers",make(3,RUST,lambda k,l,h:(k.r(6,5,l*.24,h-10,OLIVE,OUT,2.4,2),k.vents(16,9,l*.24-20,h-18,3),k.screen(l*.29,3,l*.24,h-6,"wave",AMB),cone(k,l*.6,h/2,h/2-4),cone(k,l*.7,h/2,h/2-4),onair(k,l*.79,h/2-10,60,20)),[(.13,.45,52,40,crate),(.32,.45,70,42,receiver(GRN,OLIVE)),(.55,.3,90,12,cable(AMB)),(.8,.42,86,42,mixer((LITE,AMB,GRN),sh(STEEL,.8),7))],[(.54,.35,lambda k,x,y:k.mic_dyn(x,y,1.1,STEEL,AMB)),(.13,.5,lambda k,x,y:k.phones(x,y,.8,DARK,AMB))],hc=sh(STEEL,.8)))]),
"ListeningStation":(3,[
 ("Field Post","Olive panel, map, two receivers (as now, slimmer)",make(3,WALNUT,lambda k,l,h:(k.gauge(24,h/2,14,-2.1),k.gauge(57,h/2,14,-1.1),map_(k,l*.23,3,l*.5,h-6),k.screen(l*.75,3,l*.23,h-6,"scope",GRN)),[(.17,.43,100,46,receiver()),(.82,.43,100,46,receiver(GRN,sh(OLIVE,.75))),(.63,.42,24,30,pa)],[(.44,.4,lambda k,x,y:k.phones(x,y,1.1,DARK,AMB))],True,hc=OLIVE)),
 ("Receiver Wall","Four receivers side by side, open logbook",make(3,sh(STEEL,.85),lambda k,l,h:rack(k,l,h,4,(AMB,GRN,CY,AMB)),[(.42,.42,34,40,pa),(.52,.42,34,40,pa),(.83,.42,84,40,mixer((LITE,AMB,GRN)))],[(.17,.4,lambda k,x,y:k.phones(x,y,1.15,DARK,RED)),(.65,.4,lambda k,x,y:k.mug(x,y))],hc=INK,hh=42)),
 ("Signal Lab","White lab bench, one long scope, spectrum bars",make(3,WHITE,many(S(.02,.6,"scope",GRN),S(.64,.34,"bars",CY,5)),[(.2,.42,110,40,mixer((CY,LITE,GRN),STEEL)),(.77,.42,96,34,keys(GRN))],[(.5,.4,lambda k,x,y:k.phones(x,y,1.1,STEEL,CY))],hc=sh(WHITE,.8))),
 ("Codebreaker","Pinboard with red string, typewriter, papers",make(3,OAK,lambda k,l,h:cork(k,4,3,l-8,h-6),[(.5,.36,84,44,typewriter),(.15,.43,94,46,receiver(AMB,WALNUT)),(.7,.42,26,34,pa),(.79,.46,26,34,pa)],[(.93,.35,lambda k,x,y:k.mug(x,y)),(.31,.4,lambda k,x,y:k.phones(x,y,.9,DARK,BRASS))],True,hc=WALNUT,hh=42)),
 ("Dish and Radar","Small dish on the desk, round radar screens",make(3,sh(NAVY,.9),lambda k,l,h:([radar(k,x,h/2,h/2-3) for x in(26,68)],k.screen(l*.26,3,l*.46,h-6,"wave",GRN),k.screen(l*.74,3,l*.24,h-6,"text",GRN,8)),[(.2,.42,110,42,receiver(GRN)),(.62,.42,84,34,keys(GRN))],[(.88,.25,lambda k,x,y:dish(k,x,y,1.15)),(.43,.4,lambda k,x,y:k.phones(x,y,.95,DARK,GRN))],hc=INK))]),
"IntercomStation":(3,[
 ("Switchboard","Brass jacks and patch cords, old exchange look",make(3,WALNUT,lambda k,l,h:jacks(k,5,3,l-10,h-6,22),[(.19,.42,100,40,buttons((CRM,CRM,AMB),sh(WALNUT,.7))),(.8,.42,72,44,handset(INK,BRASS))],[(.5,.35,lambda k,x,y:goose(k,x,y,1.05,AMB))],True,hc=sh(WALNUT,1.15),hh=42)),
 ("Loudhailer","Two horn speakers, paging mic in the middle",make(3,sh(STEEL,.9),lambda k,l,h:(grille(k,5,4,l*.3,h-8),k.screen(l*.34,3,l*.32,h-6,"wave",AMB),grille(k,l*.7-5,4,l*.3,h-8)),[(.3,.42,72,38,buttons()),(.7,.42,72,38,mixer((LITE,RED)))],[(.08,.25,lambda k,x,y:horn(k,x,y,1.2)),(.92,.25,lambda k,x,y:horn(k,x,y,1.2)),(.5,.3,lambda k,x,y:goose(k,x,y,1.1))],hc=DARK)),
 ("Colony Command","Floor plan with lit rooms, rows of buttons",make(3,NAVY,lambda k,l,h:(k.screen(6,3,l*.2,h-6,"text",CY,8),plan(k,l*.23,3,l*.54,h-6),k.screen(l*.79,3,l*.19,h-6,"bars",CY,5)),[(.2,.42,112,42,buttons((CY,LITE,AMB,CY),sh(DARK,.9))),(.8,.42,84,42,handset(CY,DARK))],[(.5,.35,lambda k,x,y:goose(k,x,y,1.05,CY))],hc=INK,hh=42)),
 ("Chime Desk","Cream desk, chimes for announcements, telephone",make(3,CREAM,lambda k,l,h:(grille(k,l*.04,4,l*.36,h-8,BRASS),clock(k,l/2,h/2,h/2-4),grille(k,l*.6,4,l*.36,h-8,BRASS)),[(.2,.42,76,46,handset(RED,MAROON)),(.51,.42,26,34,pa)],[(.82,.3,lambda k,x,y:chimes(k,x,y,1.1)),(.38,.3,lambda k,x,y:goose(k,x,y,1))],hc=MAROON)),
 ("Speaker Wall","Row of loudspeakers, red desk, stage mic",make(3,MAROON,lambda k,l,h:[cone(k,l*(i+.5)/8,h/2,h/2-3) for i in range(8)],[(.22,.42,116,42,mixer((LITE,RED,AMB),INK)),(.79,.42,96,42,buttons((RED,CRM,AMB),INK))],[(.52,.3,lambda k,x,y:k.mic_dyn(x,y,1.15,WHITE,AMB))],hc=INK,hh=44))]),
"GravRadioStation":(2,[
 ("Bridge Studio","Hull blue, bars and wave, studio mic (as now, shorter)",make(2,HULL,many(S(.03,.4,"bars",CY,5),S(.46,.51,"wave")),[(.22,.42,84,38,mixer((CY,LITE,STEEL),sh(DARK,.9)))],[(.6,.2,lambda k,x,y:k.mic_cond(x,y,1.05)),(.86,.4,lambda k,x,y:k.phones(x,y,.85,DARK,CY))],ship=(CY,AMB))),
 ("On Air","Big ON AIR sign, red light strip, two mics",make(2,HULL,lambda k,l,h:(k.screen(6,3,l*.26,h-6,"wave",AMB),onair(k,l*.33,5,l*.34,h-10),k.screen(l*.7,3,l*.27,h-6,"wave",AMB)),[(.5,.42,72,40,mixer())],[(.14,.3,lambda k,x,y:k.mic_dyn(x,y,1)),(.86,.3,lambda k,x,y:k.mic_dyn(x,y,1,LITE,CY,FLIP(k)))],ship=(RED,CRM))),
 ("White Hull","Clean white, one long wave screen",make(2,WHITE,S(.03,.94,"wave"),[(.24,.42,88,38,mixer((CY,LITE),STEEL)),(.8,.42,72,32,keys())],[(.54,.2,lambda k,x,y:k.mic_cond(x,y,1.05,WHITE,CY))],ship=(CY,STEEL),hc=sh(WHITE,.8))),
 ("Night Shift","Black hull, amber lights, one turntable",make(2,INK,many(S(.03,.55,"bars",AMB,5),S(.61,.36,"text",AMB,8)),[(.2,.45,80,46,turntable(AMB,DARK)),(.77,.42,88,40,mixer((AMB,LITE)))],[(.5,.3,lambda k,x,y:k.mic_dyn(x,y,1.05,LITE,AMB))],ship=(AMB,BRASS),hc=sh(STEEL,.7))),
 ("Salvaged","Rust and bare steel, speaker cones, old receiver",make(2,RUST,lambda k,l,h:(cone(k,22,h/2,h/2-4),cone(k,56,h/2,h/2-4),k.screen(l*.34,3,l*.36,h-6,"wave",GRN),k.r(l*.74,5,l*.23,h-10,OLIVE,OUT,2.4,2),k.vents(l*.77,9,l*.17,h-18,3)),[(.24,.43,92,42,receiver(GRN,OLIVE)),(.8,.42,72,40,mixer())],[(.54,.3,lambda k,x,y:k.mic_dyn(x,y,1.05,STEEL,GRN))],ship=(GRN,AMB),hc=sh(STEEL,.8)))]),
"GravListeningStation":(2,[
 ("Star Map","Hull blue, lit map and scope (as now, shorter)",make(2,HULL,lambda k,l,h:(map_(k,6,3,l*.6,h-6,sh(CY,.3),sh(CY,.75),AMB),k.screen(l*.66,3,l*.31,h-6,"scope",GRN)),[(.24,.42,88,40,receiver(CY,sh(DARK,.9))),(.82,.42,68,30,keys(GRN))],[(.55,.4,lambda k,x,y:k.phones(x,y,.95,DARK,AMB))],ship=(CY,AMB))),
 ("Radar Post","Two round radar screens, green light strip",make(2,HULL,lambda k,l,h:(radar(k,25,h/2,h/2-2),k.screen(l*.21,3,l*.58,h-6,"wave",GRN),radar(k,l-25,h/2,h/2-2)),[(.5,.42,92,34,keys(GRN))],[(.13,.4,lambda k,x,y:k.phones(x,y,.95,DARK,GRN)),(.87,.4,lambda k,x,y:k.mug(x,y))],ship=(GRN,AMB),hh=42)),
 ("White Hull","Clean white, one long scope",make(2,WHITE,S(.03,.94,"scope",CY),[(.24,.42,90,40,receiver(CY,STEEL)),(.8,.42,74,32,keys())],[(.54,.4,lambda k,x,y:k.phones(x,y,.95,STEEL,CY))],ship=(CY,STEEL),hc=sh(WHITE,.8))),
 ("Deep Listener","Black hull, two built-in receivers, amber",make(2,INK,lambda k,l,h:rack(k,l,h,2,(AMB,AMB)),[(.26,.42,96,38,mixer((AMB,LITE))),(.84,.42,30,36,pa)],[(.6,.4,lambda k,x,y:k.phones(x,y,1.05,STEEL,AMB))],ship=(AMB,BRASS),hc=sh(STEEL,.7),hh=42)),
 ("Dish Mount","Small dish bolted to the desk",make(2,sh(OLIVE,1.1),many(S(.03,.42,"scope",GRN),S(.48,.3,"text",GRN,8)),[(.24,.42,90,40,receiver(GRN)),(.59,.42,52,30,keys(GRN))],[(.86,.25,lambda k,x,y:dish(k,x,y,1.1))],ship=(GRN,AMB)))]),
"GravIntercomStation":(2,[
 ("Ship Plan","Hull blue, deck plan with lit rooms",make(2,HULL,lambda k,l,h:(plan(k,6,3,l*.62,h-6),k.screen(l*.68,3,l*.29,h-6,"text",CY,8)),[(.22,.42,84,40,buttons((CY,LITE,AMB),sh(DARK,.9))),(.82,.42,66,42,handset(CY,DARK))],[(.54,.35,lambda k,x,y:goose(k,x,y,1,CY))],ship=(CY,AMB),hh=42)),
 ("Bosun","One horn speaker, paging mic, red strip",make(2,HULL,lambda k,l,h:(grille(k,5,4,l*.3,h-8),k.screen(l*.36,3,l*.4,h-6,"wave",AMB)),[(.2,.42,76,40,buttons())],[(.86,.25,lambda k,x,y:horn(k,x,y,1.2)),(.54,.35,lambda k,x,y:goose(k,x,y,1))],ship=(RED,CRM))),
 ("White Hull","Clean white, speaker grille and telephone",make(2,WHITE,lambda k,l,h:(grille(k,5,4,l*.44,h-8),k.screen(l*.5,3,l*.47,h-6,"wave")),[(.22,.42,72,42,handset(CY,STEEL)),(.8,.42,76,38,buttons((CY,WHITE,LITE),STEEL))],[(.52,.35,lambda k,x,y:goose(k,x,y,1,CY))],ship=(CY,STEEL),hc=sh(WHITE,.8))),
 ("Alert Deck","Black hull, five speakers, amber lights",make(2,INK,lambda k,l,h:[cone(k,l*(i+.5)/5,h/2,h/2-3,BRASS) for i in range(5)],[(.24,.42,92,40,buttons((AMB,RED,LITE))),(.82,.42,66,40,mixer((AMB,LITE)))],[(.54,.3,lambda k,x,y:k.mic_dyn(x,y,1.05,LITE,AMB))],ship=(AMB,BRASS),hc=sh(STEEL,.7),hh=44)),
 ("Ship's Chimes","Brass chimes, clock, patch cords",make(2,sh(TEAL,1.05),lambda k,l,h:(jacks(k,5,3,l*.6,h-6,12),clock(k,l*.71,h/2,h/2-4),grille(k,l*.8,4,l*.18,h-8,BRASS)),[(.2,.42,72,42,handset(BRASS,INK))],[(.8,.3,lambda k,x,y:chimes(k,x,y,1)),(.5,.35,lambda k,x,y:goose(k,x,y,1,AMB))],ship=(AMB,BRASS),hh=42))])}
TITLES={"RadioStation":"Radio Station  3x1","ListeningStation":"Listening Station  3x1","IntercomStation":"Intercom Station  3x1","GravRadioStation":"Gravship Radio Station  2x1","GravListeningStation":"Gravship Listening Station  2x1","GravIntercomStation":"Gravship Intercom Station  2x1"}
F=lambda n,b=True:ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf"%("-Bold" if b else ""),n)
def pil(k): k.sf.flush(); return Image.frombuffer("RGBA",(k.sf.get_width(),k.sf.get_height()),bytes(k.sf.get_data()),"raw","BGRa",0,1)
if __name__=="__main__":
    for i,(n,(L,opts)) in enumerate(SETS.items()):
        W=L*128; cw=W+128+90; ch=W+110 if L==3 else W+130; im=Image.new("RGB",(3*cw+20,2*ch+80),(92,86,78)); d=ImageDraw.Draw(im); d.text((24,20),TITLES[n],fill="white",font=F(32))
        for j,(name,desc,fn) in enumerate(opts):
            x=20+(j%3)*cw; y=80+(j//3)*ch; d.rounded_rectangle((x,y,x+cw-20,y+ch-20),10,fill=(112,105,95)); d.text((x+16,y+10),"%d  %s"%(j+1,name),fill="white",font=F(24)); d.text((x+16,y+42),desc,fill=(235,228,212),font=F(14 if L==3 else 12,False))
            ims={f:pil(fn(f)) for f in("north","south","east")}; p=os.path.join(HERE,n,str(j+1)); os.makedirs(p,exist_ok=True); [fn(f).save(os.path.join(p,"RR_%s_%s.png"%(n,f))) for f in ims]
            y0=y+72; im.paste(ims["north"],(x+16,y0),ims["north"]); im.paste(ims["south"],(x+16,y0+W-128 if L==2 else y0+170),ims["south"]); im.paste(ims["east"],(x+W+42,y0),ims["east"])
        im.save(os.path.join(HERE,"%d_%s.png"%(i+1,n)))
