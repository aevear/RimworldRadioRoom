from kit import *
WOOD,OLIVE,HULL,GUN,FOAMC=map(rgb,("8a6040","6d7256","7d8a9c","50565f","4b4754"))
# ---- content of raised panels
def onair(k,x,y,w=46,h=18): k.glow(x+w/2,y+h/2,w*.5,RED,.45); k.r(x,y,w,h,RED,OUT,2.4,3); [k.l([(x+a*w,y+5),(x+a*w,y+h-5)],CRM,2.6,False) for a in(.2,.35,.55,.68,.82)]
def base(k,theme,grav):
    col={"A":HULL if grav else WOOD,"B":mix(OLIVE,HULL,.45) if grav else OLIVE,"C":HULL if grav else GUN}[theme]
    k.desk(col,14 if grav else 16)
    if theme=="A" and not grav:
        c=k.c; c.save(); k.path(k.M+2,k.M+2,k.w-2*k.M-4,k.h-2*k.M-18,4); c.clip(); c.set_source_rgba(*sh(WOOD,.72),.55); c.set_line_width(2); R=random.Random(4)
        n=k.L//42
        for i in range(1,int(k.D//22)+1):
            if k.face!="east": y=k.M+i*21; c.move_to(0,y); c.curve_to(k.w*.3,y+R.uniform(-4,4),k.w*.6,y+R.uniform(-4,4),k.w,y)
            else: x=k.M+i*21; c.move_to(x,0); c.curve_to(x+R.uniform(-4,4),k.h*.3,x+R.uniform(-4,4),k.h*.6,x,k.h)
        c.stroke(); c.restore()
    if theme=="B": k.bolts(k.M,k.M,k.w-2*k.M,k.h-2*k.M-k.front,8,2.8,sh(col,1.35))
    if grav: # deck clamps and a lit strip along the front, so a ship's version is easy to tell apart
        s=k.M
        for x in(s+7,k.w-s-31): k.r(x,k.h-s-11,24,8,AMB,OUT,1.8,2)
        k.r(k.w/2-26,k.h-s-9.5,52,5,CY,OUT,1.4,2)
    return col
def mixer(cols=(LITE,RED,AMB),body=DARK,seed=2,step=11):
    def f(k,w,d):
        k.plate(0,0,w,d,body,OUT,2.6,4); n=max(3,int((w-14)/step)); x0=(w-(n-1)*step)/2; rows=1 if d<44 else 2
        for r in range(rows):
            for i in range(n): k.knob(x0+i*step,8+r*10,3.6,cols[(i+r)%len(cols)],-2+i*.5)
        k.faders(x0,8+rows*10-1,n,step,d-rows*10-14,cols,seed)
    return f
def tapedeck(col=LITE,body=DARK):
    def f(k,w,d): k.plate(0,0,w,d,body,OUT,2.6,4); r=min(w*.22,d*.36); k.reel(w*.26,d*.42,r,col); k.reel(w*.74,d*.42,r,col); k.r(w/2-9,d-14,18,9,STEEL,OUT,1.8,2); k.led(w*.12,d-8,GRN,2.4); k.led(w*.88,d-8,RED,2.4)
    return f
def turntable(k,w,d): k.plate(0,0,w,d,DARK,OUT,2.6,4); r=min(w,d)*.41; k.e(w*.45,d/2,r,rgb("26242a"),OUT,2); k.e(w*.45,d/2,r*.7,None,(.35,.34,.38),1.2); k.e(w*.45,d/2,r*.36,RED,OUT,1.5); k.e(w*.45,d/2,2,CRM,None); k.l([(w-8,8),(w-9,d*.55),(w*.62,d*.68)],LITE,2.6)
def keys(col=CY):
    def f(k,w,d):
        k.plate(0,0,w,d,sh(DARK,.9),OUT,2.4,3); nx=int((w-8)/8); ny=max(2,int((d-6)/8))
        for i in range(nx):
            for j in range(ny): k.r(5+i*(w-9)/nx,4+j*(d-7)/ny,(w-9)/nx-2,(d-7)/ny-2,col if (i*3+j*5)%11==0 else STEEL,None,0,1)
    return f
def booth(theme,L,face,scale=1,grav=False):
    k=Desk(L,1,face,scale); col=base(k,theme,grav); big=L>=3
    if theme=="A":
        def face_(k,l,h): k.foam(4,3,l-8,h-6,FOAMC,15); onair(k,l/2-21 if big else l-52,h/2-9,42,17)
        k.hutch(14,34,sh(FOAMC,1.25) if not grav else col,face_)
        if big: k.flat(.2,.46,86,44,mixer()); k.props((.52,.18,lambda x,y:k.mic_dyn(x,y,1.12)),(.76,.42,lambda x,y:k.paper(x,y,26,32,.15)),(.91,.4,lambda x,y:k.phones(x,y,.95)))
        else: k.flat(.24,.46,80,42,mixer()); k.props((.6,.18,lambda x,y:k.mic_dyn(x,y,1.05)),(.86,.42,lambda x,y:k.phones(x,y,.88)))
    if theme=="B":
        def face_(k,l,h):
            k.r(5,4,l-10,h-8,sh(DARK,.95),OUT,2,3); n=4 if big else 2; w=l/(n+(3 if big else 2.2))
            for i in range(n): k.gauge(22+i*27,h/2,11,-2.1+i*.45)
            x=22+n*27; k.screen(x-6,5,58 if big else 44,h-10,"scope",GRN); x+=64 if big else 50
            while x<l-14: k.knob(x,h/2,6,CRM,x); x+=17
        k.hutch(12,34,col,face_)
        if big: k.flat(.22,.46,92,46,tapedeck()); k.props((.54,.16,lambda x,y:k.mic_retro(x,y,1.05)),(.74,.4,lambda x,y:k.phones(x,y,.95,DARK,rgb("7a5a3a"))),(.91,.32,lambda x,y:k.tapes(x,y,3)))
        else: k.flat(.27,.46,84,44,tapedeck()); k.props((.66,.16,lambda x,y:k.mic_retro(x,y,1)),(.89,.42,lambda x,y:k.phones(x,y,.85,DARK,rgb("7a5a3a"))))
    if theme=="C":
        def face_(k,l,h):
            if big: k.screen(8,3,l*.4,h-6,"wave"); k.screen(l*.4+14,3,l*.28,h-6,"bars"); k.screen(l*.68+20,3,l*.32-28,h-6,"text")
            else: k.screen(8,3,l*.56,h-6,"wave"); k.screen(l*.56+14,3,l*.44-22,h-6,"bars")
        k.hutch(10,38,DARK,face_,lambda k,l,h:(k.vents(l*.12,7,l*.25,h-14,3,sh(DARK,.5)),k.r(l*.5,h/2-3,l*.36,5,CY,OUT,1.4,2)))
        if big: k.flat(.22,.4,84,30,keys()); k.props((.52,.16,lambda x,y:k.mic_cond(x,y,1.08)),(.77,.36,lambda x,y:k.phones(x,y,.95,DARK,CY)),(.93,.4,lambda x,y:k.mug(x,y,1)))
        else: k.flat(.25,.4,78,30,keys()); k.props((.63,.16,lambda x,y:k.mic_cond(x,y,1)),(.87,.36,lambda x,y:k.phones(x,y,.86,DARK,CY)))
    k.finish(); return k
def station(theme,D,face,scale=1,grav=False):
    k=Desk(3,D,face,scale); col=base(k,theme,grav); deep=D>=2; H=46 if deep else 34
    if theme=="A":
        def face_(k,l,h): k.r(5,4,l-10,h-8,DARK,OUT,2,3); k.gauge(26,h/2,h*.32,-2); k.gauge(56 if not deep else 62,h/2,h*.32,-1.2); onair(k,l/2-30,h/2-11,60,22); k.screen(l-128,5,116,h-10,"wave",AMB)
        k.hutch(20 if deep else 12,H,sh(col,.88),face_)
        if deep: k.flat(.15,.5,90,80,turntable); k.flat(.46,.5,126,76,mixer(step=12)); k.props((.73,.2,lambda x,y:k.mic_dyn(x,y,1.45)),(.91,.5,lambda x,y:k.phones(x,y,1.05)),(.91,.12,lambda x,y:k.mug(x,y,1)))
        else: k.flat(.17,.46,100,44,mixer()); k.flat(.86,.46,66,48,turntable); k.props((.5,.17,lambda x,y:k.mic_dyn(x,y,1.15)),(.68,.42,lambda x,y:k.phones(x,y,.95)))
    if theme=="B":
        def face_(k,l,h):
            k.r(5,4,l-10,h-8,sh(DARK,.95),OUT,2,3); r=h*.33
            for i in range(4): k.gauge(24+i*(r*2+6),h/2,r,-2.2+i*.4)
            x=24+4*(r*2+6)-4; k.screen(x,5,76,h-10,"scope",GRN); x+=92
            i=0
            while x<l-14: k.knob(x,h*.34,5.5,CRM,i); k.led(x,h*.74,(GRN,AMB,RED)[i%3],3); x+=18; i+=1
        k.hutch(20 if deep else 12,H,col,face_)
        if deep: k.flat(.2,.5,124,82,tapedeck()); k.flat(.8,.52,124,62,mixer((CRM,RED,LITE),step=13)); k.props((.5,.14,lambda x,y:k.mic_retro(x,y,1.5)),(.63,.8,lambda x,y:k.mug(x,y,1.1)),(.36,.86,lambda x,y:k.tapes(x,y,3,24)))
        else: k.flat(.18,.46,98,46,tapedeck()); k.flat(.8,.46,92,44,mixer((CRM,RED,LITE))); k.props((.5,.16,lambda x,y:k.mic_retro(x,y,1.1)))
    if theme=="C":
        def face_(k,l,h): k.screen(8,3,l*.27,h-6,"bars",CY,5); k.screen(l*.27+14,3,l*.42,h-6,"wave"); k.screen(l*.69+20,3,l*.31-28,h-6,"text",CY,8)
        k.hutch(16 if deep else 10,52 if deep else 38,DARK,face_,lambda k,l,h:(k.vents(l*.1,8,l*.2,h-16,3,sh(DARK,.5)),k.vents(l*.7,8,l*.2,h-16,3,sh(DARK,.5)),k.r(l*.38,h/2-4,l*.24,7,CY,OUT,1.6,2)))
        if deep: k.flat(.21,.44,130,66,mixer((CY,LITE,STEEL),sh(DARK,.9),step=13)); k.flat(.8,.36,116,40,keys()); k.props((.5,.13,lambda x,y:k.mic_cond(x,y,1.45)),(.72,.86,lambda x,y:k.phones(x,y,.95,DARK,CY)),(.93,.84,lambda x,y:k.mug(x,y,1.05)))
        else: k.flat(.18,.42,98,38,mixer((CY,LITE,STEEL),sh(DARK,.9))); k.flat(.76,.4,72,28,keys()); k.props((.5,.16,lambda x,y:k.mic_cond(x,y,1.12)),(.93,.36,lambda x,y:k.phones(x,y,.8,DARK,CY)))
    k.finish(); return k
def lerp(a,b,t): return (a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t)
def beacon(k,x,y,r=13): k.glow(x,y,r*3.2,RED,.6); k.e(x,y,r,k.grad(y-r,y+r,sh(RED,1.35),sh(RED,.8))); k.e(x-r*.3,y-r*.35,r*.25,(1,.85,.8),None)
def tower(theme,n,scale=1,grav=False):
    k=K(128*n,128*n,scale); q=n/3; k.c.scale(q,q); k.LW=3/q**.7; S=384
    base_=HULL if grav else rgb("8b8a84")
    if theme=="A": # square lattice mast, seen from above
        k.box(8,8,368,368,20,base_,8); k.r(38,34,308,302,sh(base_,.72),OUT,3,4); m=(192,180)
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
        k.box(142,126,100,112,14,DARK,5); beacon(k,192,176,19)
    if theme=="B": # transmitter block with panel aerials on every corner
        b=mix(OLIVE,HULL,.45) if grav else OLIVE
        k.r(8,8,368,368,sh(base_,.8),OUT,None,8)
        for i in range(12): x=12+i*31; k.c.save(); k.path(10,356,364,18,4); k.c.clip(); k.c.move_to(x,376);k.c.line_to(x+15,376);k.c.line_to(x+31,354);k.c.line_to(x+16,354);k.c.close_path();k.c.set_source_rgb(*AMB);k.c.fill();k.c.restore()
        k.r(10,356,364,18,None,OUT,2.5,4)
        k.box(26,20,332,334,92,b,6); k.bolts(26,20,332,242,16,5,sh(b,1.4))
        k.r(58,276,110,62,sh(b,.8),OUT,3,4); k.r(176,276,86,62,sh(b,.8),OUT,3,4); k.vents(188,282,62,50,5,sh(b,.32)); k.r(150,302,8,14,LITE,OUT,2,2); k.vents(74,284,54,18,2,sh(b,.32))
        k.r(270,276,72,62,DARK,OUT,3,4); k.gauge(290,297,13,-2); k.gauge(322,297,13,-1); [k.led(284+i*15,325,c,4) for i,c in enumerate((GRN,GRN,AMB,RED))]
        k.r(92,64,200,156,sh(b,.78),OUT,3,5)
        for x in(44,298):
            for y in(38,146): k.shadow(x+28,y+92,34,12,.4); k.box(x,y,42,94,16,CRM,5); k.l([(x+14,y+12),(x+14,y+68)],sh(CRM,.7),3,False); k.l([(x+28,y+12),(x+28,y+68)],sh(CRM,.7),3,False)
        a=[(116,82),(268,82),(268,202),(116,202)]; t=[(166,116),(218,116),(218,162),(166,162)]
        for j in range(4): h=(j+1)%4; k.l([a[j],t[h]],LITE,4); k.l([a[h],t[j]],LITE,4)
        for j in range(4): k.l([a[j],a[(j+1)%4]],STEEL,7); k.l([a[j],t[j]],RED,9)
        k.box(160,108,64,62,12,DARK,4); beacon(k,192,134,15)
    if theme=="C": # flat square antenna array
        b=HULL if grav else GUN; k.box(8,8,368,368,34,b,8); N=3 if grav else 5; x0,y0,w,h=26,24,332,300; k.r(x0,y0,w,h,sh(DARK,.8),OUT,None,4); a,bh=w/N,h/N
        for i in range(N):
            for j in range(N):
                x,y=x0+i*a+4,y0+j*bh+4; W,H=a-8,bh-8
                if (i,j)==(N//2,N//2): continue
                k.box(x,y,W,H,6,mix(LITE,CY,.12) if (i+j)%2 else sh(LITE,.86),4,2.6); u=min(W,H)*.27; cx,cy=x+W/2,y+H/2-3
                k.l([(cx-u,cy),(cx+u,cy)],rgb("c08a3e"),4.5,True,1.5); k.l([(cx,cy-u),(cx,cy+u)],rgb("c08a3e"),4.5,True,1.5)
        i=N//2; x,y=x0+i*a,y0+i*bh; k.box(x-2,y-6,a+4,bh+8,12,DARK,5); beacon(k,x+a/2,y+bh/2-6,min(a,bh)*.26)
        k.r(120,351,144,12,CY,OUT,2.5,4); k.glow(192,357,24,CY,.25)
        for x in(34,58,82): k.led(x,357,GRN if x<80 else AMB,5)
        k.vents(284,346,66,22,3,sh(b,.35))
    return k
def database(theme,scale=2):
    k=K(128,128,scale)
    if theme=="A": # tape cabinet
        k.box(8,8,112,114,84,WOOD,6); k.r(16,42,96,74,sh(WOOD,.42),OUT,2.6,3); R=random.Random(3); cols=(RED,CRM,CY,AMB,GRN,rgb("8b6aa8"))
        for r in range(2):
            x=19; y=45+r*36
            while x<106: w=R.choice((6,7,8)); h=R.choice((25,28,29)); k.r(x,y+31-h,w,h,R.choice(cols),OUT,1.7,1.2); k.l([(x+w/2,y+37-h),(x+w/2,y+43-h)],CRM,2,False); x+=w+1
            k.r(14,y+31,100,6,WOOD,OUT,2.2,1)
        k.reel(46,23,12); k.r(70,15,34,14,DARK,OUT,2.2,3); [k.led(77+i*10,22,c,2.6) for i,c in enumerate((GRN,GRN,AMB))]
    if theme=="B": # reel-to-reel data machine
        k.box(8,8,112,114,90,OLIVE,6); k.bolts(8,8,112,24,8,2.6,sh(OLIVE,1.4)); k.r(16,38,96,48,DARK,OUT,2.6,4); k.reel(40,61,18); k.reel(88,61,18); k.r(58,72,12,10,LITE,OUT,2,2)
        k.r(16,90,96,26,sh(OLIVE,.85),OUT,2.4,3); k.gauge(31,103,9,-1.9); k.gauge(54,103,9,-1); [k.led(72+i*11,97,c,3) for i,c in enumerate((GRN,GRN,AMB,RED))]; k.vents(69,104,38,9,2,sh(OLIVE,.35))
        k.r(40,14,48,13,sh(OLIVE,.7),OUT,2,3)
    if theme=="C": # server rack
        k.box(10,6,108,116,92,GUN,6); k.r(18,36,92,80,sh(DARK,.75),OUT,2.6,3); R=random.Random(5)
        for i in range(5):
            y=39+i*15; k.r(21,y,86,12.5,sh(STEEL,.78),OUT,1.8,2); k.vents(26,y+2,28,8.5,2,sh(DARK,.7))
            for j in range(4): k.led(66+j*7.5,y+6.2,R.choice((GRN,GRN,CY,AMB)),2.2)
            k.r(96,y+3,8,6.5,CY if i%2 else DARK,OUT,1.3,1)
        k.vents(34,11,60,14,3,sh(GUN,.45)); k.glow(64,76,50,CY,.1)
    return k
