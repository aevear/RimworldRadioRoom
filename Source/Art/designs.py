"""Draws every building and icon of the mod into Textures, except the light glow and the transmit icon, which are plain images.

python3 Source/Art/designs.py
"""
import os
from kit import *
ROOT=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","..")
HULL,FOAMC,NAVY,FELT,OLIVE=map(rgb,("7d8a9c","4b4754","3f5570","4f6e55","6d7256"))
# ---- parts
def onair(k,x,y,w=46,h=18): k.glow(x+w/2,y+h/2,w*.5,RED,.45); k.r(x,y,w,h,RED,OUT,2.4,3); [k.l([(x+a*w,y+5),(x+a*w,y+h-5)],CRM,2.6,False) for a in(.2,.35,.55,.68,.82)]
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
def rug(col,rad=10): return lambda k,w,d:(k.r(0,0,w,d,col,OUT,2.4,rad),k.r(5,5,w-10,d-10,None,sh(col,1.3),2,max(rad-4,1)))
def map_(k,x,y,w,h,sea=sh(NAVY,.75),land=mix(GRN,CRM,.35),mark=RED):
    k.r(x,y,w,h,sea,OUT,2.4,3); c=k.c; c.save(); k.path(x+2,y+2,w-4,h-4,2); c.clip()
    for pts in(((.05,.2),(.24,.12),(.3,.3),(.2,.5),(.13,.42)),((.22,.55),(.31,.6),(.27,.92),(.23,.85)),((.42,.2),(.56,.12),(.6,.3),(.46,.38)),((.44,.44),(.58,.44),(.55,.85),(.49,.8)),((.6,.14),(.92,.16),(.88,.45),(.72,.55),(.63,.38)),((.8,.66),(.92,.68),(.9,.86),(.81,.84))):
        c.new_path(); [c.line_to(x+a*w,y+b*h) for a,b in pts]; c.close_path(); k.fs(land,OUT,1.4)
    c.restore(); [k.led(x+a*w,y+b*h,mark,2.6) for a,b in((.18,.3),(.52,.62),(.78,.32))]
def wood(k,col):
    c=k.c; c.save(); k.path(k.M+2,k.M+2,k.w-2*k.M-4,k.h-2*k.M-18,4); c.clip(); c.set_source_rgba(*sh(col,.76),.5); c.set_line_width(2)
    n=1
    while n*24<(k.w if k.face=="east" else k.h):
        (c.move_to(n*24,0),c.line_to(n*24,k.h)) if k.face=="east" else (c.move_to(0,n*24),c.line_to(k.w,n*24)); n+=1
    c.stroke(); c.restore()
def deck(k):
    """A ship's desk: deck clamps and a lit strip along the front, so it is easy to tell apart."""
    k.desk(HULL,14); s=k.M
    for x in(s+7,k.w-s-31): k.r(x,k.h-s-11,24,8,AMB,OUT,1.8,2)
    k.r(k.w/2-26,k.h-s-9.5,52,5,CY,OUT,1.4,2)
# ---- desks: each takes the side it is seen from
def radio_station(face,scale=1):
    k=Desk(3,2,face,scale); col=rgb("6e4631"); k.desk(col); wood(k,col)
    k.hutch(16,42,sh(FOAMC,1.2),lambda k,l,h:(k.foam(4,3,l-8,h-6,FOAMC,15),onair(k,l/2-36,h/2-12,72,24)))
    k.flat(.5,.5,330,120,rug(FELT,40)); k.flat(.5,.52,70,60,mixer())
    k.flat(.31,.3,24,30,lambda k,w,d:k.paper(w/2,d/2)); k.flat(.69,.3,24,30,lambda k,w,d:k.paper(w/2,d/2,a=-.12))
    k.props((.17,.3,lambda x,y:k.mic_dyn(x,y,1.25,LITE,RED)),(.83,.3,lambda x,y:k.mic_dyn(x,y,1.25,LITE,CY,1 if k.face=="east" else -1)),(.35,.8,lambda x,y:k.phones(x,y,.85)),(.65,.8,lambda x,y:k.phones(x,y,.85,DARK,CY)))
    k.finish(); return k
def listening_station(face,scale=1):
    k=Desk(3,2,face,scale); col=rgb("6e4631"); k.desk(col); wood(k,col)
    def panel(k,l,h):
        k.r(5,4,l-10,h-8,sh(DARK,.95),OUT,2,3); k.gauge(26,h/2,14,-2.1); k.gauge(60,h/2,14,-1.1); map_(k,l*.24,3,l*.5,h-6); k.screen(l*.76,5,l*.21,h-10,"scope",GRN)
    k.hutch(18,50,OLIVE,panel)
    k.flat(.5,.45,330,112,rug(NAVY,14)); k.flat(.21,.52,104,66,receiver()); k.flat(.8,.52,96,62,receiver(GRN,sh(OLIVE,.75)))
    k.flat(.52,.24,30,36,lambda k,w,d:k.paper(w/2,d/2,30,36,.06)); k.flat(.6,.42,24,30,lambda k,w,d:k.paper(w/2,d/2,a=-.2))
    k.props((.47,.66,lambda x,y:k.phones(x,y,1.25,DARK,AMB)),(.93,.12,lambda x,y:k.mug(x,y,1,CRM)))
    k.finish(); return k
def screens(k,face_): k.hutch(10,38,DARK,face_,lambda k,l,h:(k.vents(l*.1,8,l*.2,h-16,3,sh(DARK,.5)),k.vents(l*.7,8,l*.2,h-16,3,sh(DARK,.5)),k.r(l*.38,h/2-4,l*.24,7,CY,OUT,1.6,2)))
def grav_radio_station(face,scale=1):
    k=Desk(3,1,face,scale); deck(k)
    screens(k,lambda k,l,h:(k.screen(8,3,l*.27,h-6,"bars",CY,5),k.screen(l*.27+14,3,l*.42,h-6,"wave"),k.screen(l*.69+20,3,l*.31-28,h-6,"text",CY,8)))
    k.flat(.18,.42,98,38,mixer((CY,LITE,STEEL),sh(DARK,.9))); k.flat(.76,.4,72,28,keys()); k.props((.5,.16,lambda x,y:k.mic_cond(x,y,1.12)),(.93,.36,lambda x,y:k.phones(x,y,.8,DARK,CY)))
    k.finish(); return k
def grav_listening_station(face,scale=1):
    k=Desk(3,1,face,scale); deck(k)
    screens(k,lambda k,l,h:(k.screen(8,3,l*.25,h-6,"scope",GRN),map_(k,l*.25+14,3,l*.46,h-6,sh(CY,.3),sh(CY,.75),AMB),k.screen(l*.71+20,3,l*.29-28,h-6,"text",GRN,8)))
    k.flat(.19,.42,100,40,receiver(CY,sh(DARK,.9))); k.flat(.79,.4,84,28,keys(GRN)); k.props((.5,.42,lambda x,y:k.phones(x,y,.95,DARK,AMB)))
    k.finish(); return k
# ---- towers
def lerp(a,b,t): return (a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t)
def beacon(k,x,y,r=13): k.glow(x,y,r*3.2,RED,.6); k.e(x,y,r,k.grad(y-r,y+r,sh(RED,1.35),sh(RED,.8))); k.e(x-r*.3,y-r*.35,r*.25,(1,.85,.8),None)
def tower(n,scale=1,grav=False):
    """Square lattice mast, seen from above."""
    k=K(128*n,128*n,scale); q=n/3; k.c.scale(q,q); k.LW=3/q**.7; base=HULL if grav else rgb("8b8a84")
    k.box(8,8,368,368,20,base,8); k.r(38,34,308,302,sh(base,.72),OUT,3,4); m=(192,180)
    k.bolts(8,8,368,348,15,6,LITE)
    c0=[(44,40),(340,40),(340,330),(44,330)]; t4=[(m[0]+a*50,m[1]+b*50) for a,b in((-1,-1),(1,-1),(1,1),(-1,1))]; lv=(0,.42,.76,1) if not grav else (0,.52,1); W=9 if not grav else 11
    k.shadow(200,200,150,140,.35)
    for i in range(len(lv)-1):
        a=[lerp(p,q_,lv[i]) for p,q_ in zip(c0,t4)]; b=[lerp(p,q_,lv[i+1]) for p,q_ in zip(c0,t4)]
        for j in range(4): h=(j+1)%4; k.l([a[j],b[h]],LITE,4.5); k.l([a[h],b[j]],LITE,4.5)
        for j in range(4): h=(j+1)%4; k.l([a[j],a[h]],STEEL if i else sh(STEEL,.85),6)
        for j in range(4): k.l([a[j],b[j]],RED if i%2==0 else CRM,W)
    for p in c0: k.r(p[0]-14,p[1]-14,28,28,STEEL,OUT,3,3); k.e(*p,5,DARK,OUT,1.5)
    for x,y,w,h in((126,112,20,136),(238,112,20,136),(140,98,104,20),(140,242,104,20)): k.r(x,y,w,h,CRM,OUT,3,4)
    k.box(142,126,100,112,14,DARK,5); beacon(k,192,176,19); return k
# ---- icons for the stations' choices, on a 128 x 128 canvas
BROADCASTS={"Goodwill":"49a35c","Animosity":"c23a36","Charity":"d9a53a","Recruitment":"4a7bc8","Distress":"d9702c"}
TARGETS={"Factions":"8b6aa8","Ancient":"2b97a3"}
PALE=rgb("f6f1e4")
def poly(k,pts,f=PALE): k.c.new_path(); [k.c.line_to(*p) for p in pts]; k.c.close_path(); k.fs(f,OUT,3)
def heart(k):
    c=k.c; c.new_path(); c.move_to(64,88); c.curve_to(34,68,40,44,53,44); c.curve_to(60,44,64,50,64,54); c.curve_to(64,50,68,44,75,44); c.curve_to(88,44,94,68,64,88); c.close_path(); k.fs(PALE,OUT,3)
def bolt(k): poly(k,((70,36),(45,68),(60,68),(54,92),(83,57),(67,57)))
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
def broadcast_icon(n,scale=1):
    """Something sent out: waves on both sides."""
    k=K(128,128,scale); col=rgb(BROADCASTS[n])
    for r in(47,58):
        for a in(0,math.pi):
            for f,w in((OUT,10),(sh(col,1.2),5)): k.c.new_path(); k.c.arc(64,64,r,a-.62,a+.62); k.c.set_source_rgb(*f); k.c.set_line_width(w); k.c.stroke()
    k.e(64,64,40,k.grad(24,104,sh(col,1.12),sh(col,.85)),OUT,4); dict(Goodwill=heart,Animosity=bolt,Charity=gift,Recruitment=person,Distress=alarm)[n](k); return k
def target_icon(n,scale=1):
    """Something picked up: a scope around it."""
    k=K(128,128,scale); col=rgb(TARGETS[n]); k.e(64,64,56,k.grad(8,120,sh(LITE,1.05),STEEL),OUT,4); k.e(64,64,46,k.grad(18,110,sh(col,.85),sh(col,.6)),OUT,3)
    k.e(64,64,34,None,sh(col,1.3),2); [k.l([(64+a*39,64+b*39),(64+a*46,64+b*46)],sh(col,1.5),3,False) for a,b in((0,1),(0,-1),(1,0),(-1,0))]
    dict(Factions=flags,Ancient=ruin)[n](k); return k
if __name__=="__main__":
    def out(k,p): p=os.path.join(ROOT,"Textures",p+".png"); os.makedirs(os.path.dirname(p),exist_ok=True); k.save(p)
    for n,fn in(("RadioStation",radio_station),("ListeningStation",listening_station),("GravRadioStation",grav_radio_station),("GravListeningStation",grav_listening_station)):
        for f in("north","south","east"): out(fn(f),"Things/Building/RR_%s/RR_%s_%s"%(n,n,f))
    out(tower(3),"Things/Building/RR_RadioTower"); out(tower(2,1,True),"Things/Building/RR_GravRadioTower")
    for n in BROADCASTS: out(broadcast_icon(n),"UI/Commands/RR_Broadcast_"+n)
    for n in TARGETS: out(target_icon(n),"UI/Commands/RR_Listen_"+n)
