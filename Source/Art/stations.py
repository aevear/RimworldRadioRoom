"""Six more ideas for the normal Radio Station (3x2)."""
from designs import *
import sys,os
CREAM,MAROON,GOLD,FELT,RUST,NIGHT,PINK,WHITE,NAVY=map(rgb,("d8cba6","7d2f31","c79a45","4f6e55","8a5a3c","3b3550","e0609f","b9bcb8","3f5570"))
def grille(k,x,y,w,h,cloth=rgb("6b5236"),trim=GOLD):
    k.r(x,y,w,h,cloth,OUT,2.6,h/2 if w>h*1.2 else 8); c=k.c; c.save(); k.path(x,y,w,h,h/2 if w>h*1.2 else 8); c.clip(); i=x+6
    while i<x+w: k.l([(i,y),(i,y+h)],trim,2.4,False); i+=9
    k.l([(x,y+h/2),(x+w,y+h/2)],trim,2.4,False); c.restore()
def cone(k,x,y,r,col=DARK): k.e(x,y,r,sh(col,.8),OUT,2.6); k.e(x,y,r*.76,sh(col,1.35),OUT,1.6); k.e(x,y,r*.32,sh(col,.7),OUT,1.6)
def clock(k,x,y,r,h=-1.6): k.e(x,y,r,CRM,OUT,2.4); k.l([(x,y),(x+math.cos(h)*r*.65,y+math.sin(h)*r*.65)],OUT,2,False); k.l([(x,y),(x+r*.45,y+r*.2)],RED,1.8,False)
def spines(k,x,y,w,h,seed=1,cols=(RED,CRM,CY,AMB,PINK,GRN)):
    R=random.Random(seed); k.r(x,y,w,h,sh(DARK,.6),OUT,2.4,2); i=x+3
    while i<x+w-7: v=R.uniform(.72,.94)*h; k.r(i,y+h-v,5.4,v-1.5,R.choice(cols),OUT,1.2,.8); i+=6.2
def tube(k,x,y,s=1): k.glow(x,y-9*s,15*s,AMB,.55); k.r(x-5*s,y-18*s,10*s,18*s,sh(AMB,1.2),OUT,2,5*s); k.l([(x,y-13*s),(x,y-5*s)],RED,2,False); k.r(x-6*s,y-3*s,12*s,5*s,DARK,OUT,1.6,1)
def typewriter(k,w,d):
    k.r(w*.2,0,w*.6,d*.45,CRM,OUT,2,1); [k.l([(w*.28,5+i*5),(w*.66,5+i*5)],sh(CRM,.6),1.4,False) for i in range(2)]
    k.plate(0,d*.3,w,d*.7,NAVY,OUT,2.6,6); k.r(-3,d*.3,w+6,9,DARK,OUT,2,4)
    for r in range(3):
        for i in range(7): k.e(9+i*(w-18)/6,d*.58+r*9,2.8,CRM,OUT,1.2)
def rug(col,rad=10,edge=None): 
    return lambda k,w,d:(k.r(0,0,w,d,col,OUT,2.4,rad),k.r(5,5,w-10,d-10,None,sh(edge or col,1.3),2,max(rad-4,1)))
def map_(k,x,y,w,h):
    k.r(x,y,w,h,sh(NAVY,.75),OUT,2.4,3); c=k.c; c.save(); k.path(x+2,y+2,w-4,h-4,2); c.clip()
    for pts in(((.05,.2),(.24,.12),(.3,.3),(.2,.5),(.13,.42)),((.22,.55),(.31,.6),(.27,.92),(.23,.85)),((.42,.2),(.56,.12),(.6,.3),(.46,.38)),((.44,.44),(.58,.44),(.55,.85),(.49,.8)),((.6,.14),(.92,.16),(.88,.45),(.72,.55),(.63,.38)),((.8,.66),(.92,.68),(.9,.86),(.81,.84))):
        c.new_path(); [c.line_to(x+a*w,y+b*h) for a,b in pts]; c.close_path(); k.fs(mix(GRN,CRM,.35),OUT,1.4)
    c.restore(); [k.led(x+a*w,y+b*h,RED,2.6) for a,b in((.18,.3),(.52,.62),(.78,.32))]
def neon(k,pts,col,w=3): k.l(pts,(*col,.3),w*3.4,False); k.l(pts,mix(col,(1,1,1),.35),w,False)
def wood(k,col):
    c=k.c; c.save(); k.path(k.M+2,k.M+2,k.w-2*k.M-4,k.h-2*k.M-18,4); c.clip(); c.set_source_rgba(*sh(col,.76),.5); c.set_line_width(2)
    n=1
    while n*24<(k.w if k.face=="east" else k.h): 
        (c.move_to(n*24,0),c.line_to(n*24,k.h)) if k.face=="east" else (c.move_to(0,n*24),c.line_to(k.w,n*24)); n+=1
    c.stroke(); c.restore()
def D(k):  # talk show: host and guest
    col=rgb("6e4631"); k.desk(col); wood(k,col)
    k.hutch(16,42,sh(FOAMC,1.2),lambda k,l,h:(k.foam(4,3,l-8,h-6,FOAMC,15),onair(k,l/2-36,h/2-12,72,24)))
    k.flat(.5,.5,330,120,rug(FELT,40)); k.flat(.5,.52,70,60,mixer())
    k.flat(.31,.3,24,30,lambda k,w,d:k.paper(w/2,d/2)); k.flat(.69,.3,24,30,lambda k,w,d:k.paper(w/2,d/2,a=-.12))
    k.props((.17,.3,lambda x,y:k.mic_dyn(x,y,1.25,LITE,RED)),(.83,.3,lambda x,y:k.mic_dyn(x,y,1.25,LITE,CY,1 if k.face=="east" else -1)),(.35,.8,lambda x,y:k.phones(x,y,.85)),(.65,.8,lambda x,y:k.phones(x,y,.85,DARK,CY)))
def E(k):  # salvaged
    k.desk(RUST); 
    k.flat(.17,.55,112,128,lambda k,w,d:(k.plate(0,0,w,d,STEEL,OUT,2.4,2),k.bolts(0,0,w,d,8,2.6)));k.flat(.86,.32,84,74,lambda k,w,d:(k.plate(0,0,w,d,OLIVE,OUT,2.4,2),k.bolts(0,0,w,d,8,2.6)))
    def f(k,l,h):
        k.r(5,4,l*.36,h-8,OLIVE,OUT,2.2,2); k.gauge(26,h/2,14,-2); k.gauge(60,h/2,10,-1); k.knob(86,h/2,6,AMB); k.r(l*.39,3,l*.3,h-6,STEEL,OUT,2.2,2); cone(k,l*.46,h/2,h*.36); k.screen(l*.52,7,l*.155,h-14,"scope",GRN); k.r(l*.71,5,l*.27,h-9,DARK,OUT,2.2,2)
        for i in range(4): tube(k,l*.75+i*l*.063,h-9,1.25)
        k.l([(l*.34,h-9),(l*.38,h-4),(l*.42,h-9)],RED,3); k.l([(l*.66,8),(l*.7,4),(l*.74,8)],AMB,3)
    k.hutch(18,46,sh(RUST,.9),f)
    k.flat(.17,.55,92,56,tapedeck(LITE,rgb("4a4238"))); k.flat(.84,.34,76,50,mixer((AMB,LITE,GRN),rgb("55503f"),seed=7))
    k.props((.5,.16,lambda x,y:k.mic_retro(x,y,1.45,rgb("b89468"),STEEL)),(.68,.78,lambda x,y:tube(k,x,y,1.3)),(.36,.82,lambda x,y:k.mug(x,y,1,STEEL)),(.9,.84,lambda x,y:k.phones(x,y,.85,DARK,AMB)))
def F(k):  # golden age
    k.desk(MAROON,18,14); k.flat(.5,.5,352,142,lambda k,w,d:k.r(0,0,w,d,None,GOLD,3,16))
    k.hutch(20,50,CREAM,lambda k,l,h:(grille(k,l/2-66,5,132,h-10),k.gauge(42,h/2,17,-2),k.gauge(84,h/2,13,-1),k.gauge(l-42,h/2,17,-1.2),k.gauge(l-84,h/2,13,-2.2),[k.l([(12,y),(l/2-76,y)],GOLD,2,False) or k.l([(l/2+76,y),(l-12,y)],GOLD,2,False) for y in(4,h-4)]),lambda k,l,h:[k.l([(14,y),(l-14,y)],GOLD,2.4,False) for y in(12,h/2,h-12)],12)
    k.flat(.19,.5,96,84,turntable); k.flat(.81,.5,100,62,mixer((GOLD,CRM,RED),rgb("4a2325"),step=13))
    k.props((.5,.15,lambda x,y:k.mic_retro(x,y,1.75,rgb("d9b765"),MAROON)))
def G(k):  # soundproof nook
    col=rgb("5c6470"); k.desk(col)
    glass=lambda k,l,h:(k.foam(4,3,l-8,h-6,NAVY,15),k.r(l*.22,4,l*.56,h-8,mix(CY,DARK,.35),OUT,3,4),k.l([(l*.3,h-10),(l*.36,9)],WHITE,3,False),k.l([(l*.34,h-10),(l*.4,9)],WHITE,2,False),onair(k,l*.62,h/2-9,44,18))
    k.hutch(16,48,NAVY,glass,lambda k,l,h:(k.r(l*.22,6,l*.56,h-12,mix(CY,DARK,.45),OUT,3,4),k.l([(l*.3,h-12),(l*.36,12)],WHITE,3,False)))
    dep=152 if k.face!="east" else 178
    for u in(.04,.96): k.flat(u,.5,30,dep,lambda k,w,d:k.foam(0,0,w,d,NAVY,15))
    k.flat(.3,.42,104,72,mixer((CY,LITE,AMB))); k.flat(.76,.42,84,40,keys(AMB))
    k.props((.53,.14,lambda x,y:k.mic_cond(x,y,1.55,LITE,AMB)),(.72,.84,lambda x,y:k.phones(x,y,.95,DARK,AMB)),(.86,.84,lambda x,y:k.mug(x,y,1)))
def H(k):  # night DJ
    k.desk(NIGHT); k.flat(.5,.02,340,8,lambda k,w,d:neon(k,[(4,d/2),(w-4,d/2)],PINK))
    k.hutch(18,50,sh(NIGHT,.85),lambda k,l,h:(cone(k,28,h/2,20),cone(k,l-28,h/2,20),spines(k,54,5,96,h-10,2),spines(k,l-150,5,96,h-10,6),k.r(154,5,l-308,h-10,DARK,OUT,2.4,3),neon(k,[(l/2-22,h/2),(l/2-12,h/2),(l/2-6,10),(l/2+4,h-10),(l/2+10,h/2),(l/2+22,h/2)],PINK)),lambda k,l,h:neon(k,[(l*.2,h/2),(l*.8,h/2)],PINK))
    k.flat(.15,.55,96,86,turntable); k.flat(.85,.55,96,86,turntable); k.flat(.5,.64,104,58,mixer((PINK,CY,LITE),sh(DARK,.9)))
    k.props((.5,.1,lambda x,y:k.mic_dyn(x,y,1.3,LITE,PINK)),(.3,.12,lambda x,y:k.phones(x,y,.85,DARK,PINK)))
def I(k):  # newsroom
    k.desk(WHITE)
    k.hutch(18,52,NAVY,lambda k,l,h:(map_(k,l*.26,3,l*.48,h-6),clock(k,26,h/2,16,-1.6),clock(k,68,h/2,16,-.4),clock(k,l-68,h/2,16,2.6),clock(k,l-26,h/2,16,.9)))
    k.flat(.18,.5,84,72,typewriter); k.flat(.8,.6,92,48,mixer((RED,CRM,CY)))
    for u,v,a in((.36,.66,.2),(.39,.6,-.1),(.66,.2,.1),(.9,.16,-.2)): k.flat(u,v,26,32,lambda k,w,d,a=a:k.paper(w/2,d/2,26,32,a))
    k.props((.52,.15,lambda x,y:k.mic_dyn(x,y,1.5,LITE,RED)),(.78,.14,lambda x,y:k.mug(x,y,1,RED)))
IDEAS=((D,"D  Talk show"),(E,"E  Salvaged"),(F,"F  Golden age"),(G,"G  Soundproof nook"),(H,"H  Night DJ"),(I,"I  Newsroom"))
def make(fn,face,scale=1): k=Desk(3,2,face,scale); fn(k); k.finish(); return k
if __name__=="__main__":
    sys.argv=[sys.argv[0],sys.argv[1]]; from sheet import sheet as S,text,paste
    s=S(1290,1390,"Radio Station: six more ideas")
    for n,(fn,t) in enumerate(IDEAS):
        x=16+(n%2)*640; y=44+(n//2)*446; text(s,x,y+14,t)
        paste(s.c,make(fn,"north",2),x,y+24,1); paste(s.c,make(fn,"east",2),x+396,y+24,.62); paste(s.c,make(fn,"south",2),x,y+284,.55); paste(s.c,make(fn,"north",2),x+230,y+284,.3)
        for f in("north","south","east"):
            p=os.path.join(sys.argv[1],t[0],"RR_RadioStation","RR_RadioStation_%s.png"%f); os.makedirs(os.path.dirname(p),exist_ok=True); make(fn,f).save(p)
    s.save(os.path.join(sys.argv[1],"5_RadioStation_MoreIdeas.png"))
