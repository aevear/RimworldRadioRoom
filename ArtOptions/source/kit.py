import cairo, math, random
OUT=(.13,.12,.13)
def rgb(h): return tuple(int(h[i:i+2],16)/255 for i in(0,2,4))
def sh(c,f): return tuple(max(0,min(1,v*f)) for v in c)
def mix(a,b,t): return tuple(x+(y-x)*t for x,y in zip(a,b))
RED,GRN,AMB,CY,CRM=map(rgb,("c9473c","6fbf73","e0a03c","6cc5d6","ded3b4"))
STEEL,DARK,LITE=map(rgb,("7c8188","3d4148","b3b8bd"))
class K:
    LW=3
    def __init__(s,w,h,scale=1):
        s.w,s.h=w,h; s.sf=cairo.ImageSurface(cairo.FORMAT_ARGB32,int(w*scale),int(h*scale)); s.c=cairo.Context(s.sf); s.c.scale(scale,scale); s.c.set_line_join(1); s.c.set_line_cap(1)
    def path(s,x,y,w,h,r=4):
        c=s.c; r=max(0,min(r,w/2,h/2)); c.new_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+h-r,r,0,math.pi/2); c.arc(x+r,y+h-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
    def fs(s,f,o=OUT,w=None):
        c=s.c
        if f is not None:
            if isinstance(f,cairo.Pattern): c.set_source(f)
            else: c.set_source_rgba(*f)
            c.fill_preserve()
        if o: c.set_source_rgba(*o); c.set_line_width(w or s.LW); c.stroke_preserve()
        c.new_path()
    def grad(s,y0,y1,a,b,x0=0,x1=0):
        g=cairo.LinearGradient(x0,y0,x1,y1); g.add_color_stop_rgb(0,*a); g.add_color_stop_rgb(1,*b); return g
    def r(s,x,y,w,h,f,o=OUT,lw=None,rad=4): s.path(x,y,w,h,rad); s.fs(f,o,lw)
    def plate(s,x,y,w,h,col,o=OUT,lw=None,rad=4):
        s.path(x,y,w,h,rad); s.fs(s.grad(y,y+h,sh(col,1.1),sh(col,.9)),o,lw)
    def box(s,x,y,w,h,front,col,rad=5,lw=None):
        """Solid seen from above and slightly south: lit top, dark front."""
        s.path(x,y,w,h,rad); s.fs(sh(col,.62),None)
        c=s.c; c.save(); s.path(x,y,w,h,rad); c.clip(); s.path(x,y,w,h-front,rad); s.fs(s.grad(y,y+h-front,sh(col,1.12),sh(col,.94)),None)
        c.set_source_rgba(1,1,1,.16); c.set_line_width(2.5); c.move_to(x+4,y+3.5); c.line_to(x+w-4,y+3.5); c.stroke()
        c.set_source_rgba(*sh(col,.4)); c.set_line_width(2); c.move_to(x,y+h-front); c.line_to(x+w,y+h-front); c.stroke(); c.restore()
        s.path(x,y,w,h,rad); s.fs(None,OUT,lw or s.LW)
    def shadow(s,x,y,rx,ry,a=.28):
        c=s.c; c.save(); c.translate(x,y); c.scale(rx,ry); g=cairo.RadialGradient(0,0,.3,0,0,1); g.add_color_stop_rgba(0,0,0,0,a); g.add_color_stop_rgba(1,0,0,0,0); c.set_source(g); c.arc(0,0,1,0,7); c.fill(); c.restore()
    def e(s,x,y,r,f,o=OUT,lw=None,ry=None):
        c=s.c; c.save(); c.translate(x,y); c.scale(1,(ry or r)/r); c.new_path(); c.arc(0,0,r,0,2*math.pi); c.restore(); s.fs(f,o,lw)
    def l(s,pts,f,w,o=True,ow=2):
        c=s.c
        for col,ww in(((OUT,w+2*ow),) if o else ())+((f,w),):
            c.new_path(); c.move_to(*pts[0]); [c.line_to(*p) for p in pts[1:]]; c.set_source_rgba(*col); c.set_line_width(ww); c.stroke()
    def glow(s,x,y,r,col,a=.55):
        g=cairo.RadialGradient(x,y,0,x,y,r); g.add_color_stop_rgba(0,*col,a); g.add_color_stop_rgba(1,*col,0); s.c.set_source(g); s.c.arc(x,y,r,0,7); s.c.fill()
    # parts
    def led(s,x,y,col,r=3): s.glow(x,y,r*2.4,col,.4); s.e(x,y,r,col,OUT,1.2)
    def knob(s,x,y,r=5,col=LITE,a=-.8): s.e(x,y,r,s.grad(y-r,y+r,sh(col,1.12),sh(col,.75)),OUT,1.8); s.l([(x,y),(x+math.cos(a)*r*.8,y+math.sin(a)*r*.8)],OUT,1.6,False)
    def screen(s,x,y,w,h,kind="wave",col=CY,seed=1):
        s.r(x,y,w,h,DARK,OUT,2.4,4); x+=4;y+=4;w-=8;h-=8; s.path(x,y,w,h,2); s.fs(s.grad(y,y+h,sh(col,.5),sh(col,.32)),None); c=s.c; c.save(); s.path(x,y,w,h,2); c.clip(); R=random.Random(seed)
        if kind=="wave":
            n=int(w/3.2)
            for i in range(n):
                a=(.18+.8*abs(math.sin(i*.55)*math.sin(i*.21+1)))*h*.42; xx=x+3+i*3.2; s.l([(xx,y+h/2-a),(xx,y+h/2+a)],sh(col,1.2),1.7,False)
        elif kind=="bars":
            n=max(3,int(w/8)); bw=w/n
            for i in range(n):
                v=R.uniform(.3,.92)*h; s.c.rectangle(x+i*bw+1.5,y+h-v,bw-3,v); s.c.set_source_rgb(*mix(GRN,AMB,v/h)); s.c.fill()
        elif kind=="scope":
            c.set_source_rgba(1,1,1,.12); c.set_line_width(1)
            for i in range(1,4): c.move_to(x+w*i/4,y);c.line_to(x+w*i/4,y+h)
            c.move_to(x,y+h/2);c.line_to(x+w,y+h/2);c.stroke()
            s.l([(x+i*w/24,y+h/2-math.sin(i*.75)*h*.32) for i in range(25)],sh(col,1.3),2.2,False)
        elif kind=="text":
            yy=y+4
            while yy<y+h-2: s.l([(x+4,yy),(x+4+R.uniform(.35,.85)*(w-8),yy)],sh(col,1.15),1.8,False); yy+=5
        c.set_source_rgba(1,1,1,.13); c.move_to(x,y);c.line_to(x+w*.45,y);c.line_to(x+w*.2,y+h);c.line_to(x,y+h);c.fill(); c.restore()
    def gauge(s,x,y,r=11,a=-.9): s.e(x,y,r,CRM,OUT,2.4); s.c.set_source_rgb(*RED); s.c.set_line_width(2.4); s.c.arc(x,y,r*.66,-.95,-.2); s.c.stroke(); s.l([(x,y+r*.35),(x+math.cos(a)*r*.75,y+r*.35+math.sin(a)*r*.95)],OUT,1.8,False)
    def reel(s,x,y,r,col=LITE,tape=rgb("5a3d2b")):
        s.e(x,y,r,tape,OUT,2.4); s.e(x,y,r*.74,col,sh(OUT,1),1.6)
        for i in range(3): a=i*2.094+.5; s.e(x+math.cos(a)*r*.42,y+math.sin(a)*r*.42,r*.2,sh(tape,.8),OUT,1.2)
        s.e(x,y,r*.13,DARK,None)
    def faders(s,x,y,n,dx,h,cols=(LITE,RED,AMB),seed=2):
        R=random.Random(seed)
        for i in range(n): xx=x+i*dx; s.l([(xx,y),(xx,y+h)],sh(DARK,.6),2.6,False); yy=y+R.uniform(.12,.88)*h; s.r(xx-3.6,yy-2.8,7.2,5.6,cols[i%len(cols)],OUT,1.4,1.5)
    def vents(s,x,y,w,h,n,col=DARK):
        for i in range(n): yy=y+h*(i+.5)/n; s.l([(x,yy),(x+w,yy)],col,2.6,False)
    def foam(s,x,y,w,h,col,step=16):
        s.r(x,y,w,h,col,None,0,0); nx=max(1,round(w/step)); ny=max(1,round(h/step)); a,b=w/nx,h/ny; c=s.c
        for i in range(nx):
            for j in range(ny):
                X,Y=x+i*a,y+j*b; m=(X+a/2,Y+b/2)
                for p,q,f in(((X,Y),(X+a,Y),1.35),((X,Y),(X,Y+b),1.12),((X+a,Y),(X+a,Y+b),.8),((X,Y+b),(X+a,Y+b),.58)): c.move_to(*p);c.line_to(*q);c.line_to(*m);c.close_path();c.set_source_rgb(*sh(col,f));c.fill()
        s.r(x,y,w,h,None,OUT,s.LW,3)
    # microphones: (x,y) is where the foot meets the desk
    def mic_dyn(s,x,y,k=1,head=LITE,band=RED,flip=1):
        """Round stage mic on a boom arm."""
        x=max(x,24*k+4); y=max(y,67*k+6)
        s.shadow(x,y+2,20*k,8*k,.4); s.e(x,y,12*k,DARK,OUT,2.4,7*k); e=(x+20*k*flip,y-42*k); s.l([(x,y-2),(x-8*k*flip,y-26*k),e],LITE,4*k); s.e(x-8*k*flip,y-26*k,4*k,STEEL,OUT,2)
        c=s.c; c.save(); c.translate(*e); c.rotate(.55*flip); s.path(-7*k,-2*k,14*k,26*k,5*k); s.fs(DARK); s.r(-8.5*k,-3*k,17*k,6*k,band,OUT,2,2)
        s.e(0,-12*k,12.5*k,s.grad(-24*k,0,sh(head,1.2),sh(head,.7)),OUT,3); c.arc(0,-12*k,11*k,0,7); c.clip(); c.set_source_rgba(*sh(DARK,.9),.75); c.set_line_width(1.5)
        for i in range(-4,5): c.move_to(i*5*k-14*k,-26*k);c.line_to(i*5*k+14*k,2*k); c.move_to(i*5*k+14*k,-26*k);c.line_to(i*5*k-14*k,2*k)
        c.stroke(); c.restore()
    def mic_retro(s,x,y,k=1,col=LITE,band=RED):
        """Chunky ribbed 1940s desk mic."""
        x=max(x,24*k+4); y=max(y,62*k+6)
        s.shadow(x,y+2,24*k,9*k,.4); s.e(x,y,17*k,DARK,OUT,2.6,8*k); s.l([(x,y-3),(x,y-18*k)],STEEL,6*k); X,Y,W,H=x-14*k,y-60*k,28*k,42*k
        s.path(X,Y,W,H,13*k); s.fs(s.grad(0,0,sh(col,1.2),sh(col,.68),X,X+W),OUT,3)
        for i in(-8,-2.7,2.7,8): s.l([(x+i*k,Y+6*k),(x+i*k,Y+17*k)],DARK,2.4*k,False); s.l([(x+i*k,Y+26*k),(x+i*k,Y+36*k)],DARK,2.4*k,False)
        s.r(X-1.5*k,Y+18*k,W+3*k,6.5*k,band,OUT,2,2)
    def mic_cond(s,x,y,k=1,col=LITE,ring=CY,flip=1):
        """Studio condenser in a shock mount behind a pop filter."""
        x=max(x,24*k+4); y=max(y,62*k+6)
        s.shadow(x,y+2,20*k,8*k,.4); s.e(x,y,13*k,DARK,OUT,2.4,7*k); s.l([(x,y-2),(x,y-18*k)],STEEL,4.5*k)
        s.e(x,y-34*k,18*k,None,OUT,6.5*k,18*k); s.e(x,y-34*k,18*k,None,ring,3*k,18*k)
        for a in(.8,2.35,3.95,5.5): s.l([(x+math.cos(a)*17*k,y-34*k+math.sin(a)*17*k),(x+math.cos(a)*7*k,y-34*k+math.sin(a)*7*k)],DARK,2,False)
        X,Y,W,H=x-9.5*k,y-60*k,19*k,45*k; s.path(X,Y,W,H,8*k); s.fs(s.grad(0,0,sh(col,1.18),sh(col,.7),X,X+W),OUT,3)
        c=s.c; c.save(); s.path(X+2.5,Y+2.5,W-5,20*k,7*k); c.clip(); s.r(X,Y,W,24*k,sh(DARK,1.1),None); c.set_source_rgba(*LITE,.75); c.set_line_width(1.3)
        for i in range(-2,9): c.move_to(X,Y+i*4*k);c.line_to(X+W,Y+(i+3)*4*k); c.move_to(X,Y+(i+3)*4*k);c.line_to(X+W,Y+i*4*k)
        c.stroke(); c.restore(); s.l([(X,Y+22*k),(X+W,Y+22*k)],OUT,2,False); s.led(x,Y+31*k,ring,2.2*k)
    def phones(s,x,y,k=1,col=DARK,pad=RED):
        x=max(x,21*k+4); y=max(y,19*k+6)
        s.shadow(x,y+8*k,20*k,9*k,.3); c=s.c
        for co,w in((OUT,9*k),(sh(col,1.5),4.5*k)): c.new_path(); c.arc(x,y,14*k,math.pi*1.02,-.02*math.pi); c.set_source_rgb(*co); c.set_line_width(w); c.stroke()
        for d in(-1,1): s.r(x+d*14*k-5.5*k,y-3*k,11*k,17*k,pad,OUT,2.4,4*k)
    def mug(s,x,y,k=1,col=CRM): s.shadow(x,y+3*k,12*k,8*k,.3); s.e(x+9*k,y,5*k,None,OUT,4.5*k); s.e(x,y,9*k,col,OUT,2.4); s.e(x,y,5.6*k,rgb("4a2f20"),None)
    def paper(s,x,y,w=24,h=30,a=.12):
        c=s.c; c.save(); c.translate(x,y); c.rotate(a); s.r(-w/2,-h/2,w,h,CRM,OUT,2,1); [s.l([(-w/2+4,-h/2+6+i*5),(w/2-(4 if i%3 else 9),-h/2+6+i*5)],sh(CRM,.6),1.5,False) for i in range(int((h-8)/5))]; c.restore()
    def tapes(s,x,y,n=3,w=26,cols=(RED,CRM,CY,AMB)):
        for i in range(n): s.r(x-w/2+(i%2)*2,y-i*7,w,8,cols[i%4],OUT,2,1.5)
    def bolts(s,x,y,w,h,m=9,r=3.2,col=LITE): [s.e(a,b,r,col,OUT,1.5) for a in(x+m,x+w-m) for b in(y+m,y+h-m)]
    def save(s,p): s.sf.write_to_png(p)
class Desk(K):
    """A work desk seen from any side. u runs 0..1 from the operator's left, v 0..1 from the operator to the back panel."""
    M=5
    def __init__(s,L,D,face,scale=1):
        s.face=face; s.L=L*128; s.D=D*128; super().__init__(*((s.L,s.D) if face!="east" else (s.D,s.L)),scale)
    def desk(s,col,front=16,rad=6): s.front=front; s.box(s.M,s.M,s.w-2*s.M,s.h-2*s.M,front,col,rad); s.hut=(0,0)
    def hutch(s,dep,hgt,col,content,back=None,rad=5,lean=.62):
        """Raised panel along the back edge. content(k,l,h) draws the side the operator sees."""
        M=s.M; s.lean=hgt*lean if s.face=="east" else hgt; s.hut=(dep,s.lean); c=s.c
        def go():
            if s.face=="north": s.shadow(s.w/2,M+dep+hgt+3,s.w/2-8,12,.4); s.box(M,M,s.w-2*M,dep+hgt,hgt,col,rad); c.save(); c.translate(M,M+dep); content(s,s.w-2*M,hgt); c.restore()
            elif s.face=="south":
                y=s.h-M-dep-hgt; s.box(M,y,s.w-2*M,dep+hgt,hgt,col,rad); c.save(); c.translate(M,y+dep); (back or (lambda k,l,h:k.vents(l*.3,5,l*.4,h-10,3,sh(col,.38))))(s,s.w-2*M,hgt); c.restore()
            else:
                l=s.h-2*M; x=s.w-M-dep; s.r(x-s.lean,M,s.lean+dep,l,sh(col,.74),OUT,None,rad); s.r(x,M,dep,l,s.grad(0,0,sh(col,1.12),sh(col,.95),x,x+dep),OUT,None,rad)
                c.save(); c.translate(x,M); c.rotate(math.pi/2); c.scale(1,lean); content(s,l,hgt); c.restore()
                s.r(x-s.lean,s.h-M-12,s.lean+dep,12,sh(col,.5),OUT,None,4)
        s._h=go
        if s.face!="south": go()
    def finish(s):
        if s.face=="south" and getattr(s,"_h",None): s._h()
    def pos(s,u,v):
        M=s.M; b=sum(s.hut)
        if s.face=="north": return M+u*(s.w-2*M), s.h-M-s.front-v*(s.h-2*M-s.front-b)
        if s.face=="south": return s.w-M-u*(s.w-2*M), M+v*(s.h-2*M-b)
        return M+v*(s.w-2*M-b), M+u*(s.h-2*M-s.front)
    def flat(s,u,v,w,d,fn):
        """Something lying on the desk. fn draws a w x d area, bottom towards the operator."""
        c=s.c; c.save(); c.translate(*s.pos(u,v)); c.rotate({"north":0,"south":math.pi,"east":math.pi/2}[s.face]); c.translate(-w/2,-d/2); fn(s,w,d); c.restore()
    def props(s,*items):
        for u,v,fn in sorted(items,key=lambda i:s.pos(i[0],i[1])[1]): fn(*s.pos(u,v))
