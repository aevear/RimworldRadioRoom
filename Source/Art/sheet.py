import sys; from designs import *
BG=rgb("6f6350")
def paste(c,k,x,y,s): c.save(); c.translate(x,y); c.scale(s*k.w/k.sf.get_width(),s*k.h/k.sf.get_height()); c.set_source_surface(k.sf,0,0); c.get_source().set_filter(cairo.FILTER_BEST); c.paint(); c.restore()
def sheet(W,H,title):
    s=K(W,H); s.c.set_source_rgb(*BG); s.c.paint(); text(s,16,28,title,22); return s
def text(s,x,y,t,z=16,col=(1,1,1)): s.c.select_font_face("DejaVu Sans",0,1); s.c.set_font_size(z); s.c.set_source_rgb(*col); s.c.move_to(x,y); s.c.show_text(t)
NM={"A":"A  Classic studio","B":"B  Field radio","C":"C  Modern"}
TN={"A":"A  Lattice mast","B":"B  Transmitter block","C":"C  Antenna array"}
DN={"A":"A  Tape cabinet","B":"B  Reel machine","C":"C  Server rack"}
OUTD=sys.argv[1]
import os
def out(k,*p): p=os.path.join(OUTD,*p); os.makedirs(os.path.dirname(p),exist_ok=True); k.save(p)
def desks(fn,L,D,gl,name,gname,title,fnm):
    s=sheet(1330,60+3*(D*128+230 if D>1 else 330),title); y=44
    a1=lambda t,f,grav=False:(fn(t,gl if grav else L,f,1,True) if grav else fn(t,L,f)) if fn is booth else fn(t,1 if grav else D,f,1,grav)
    a2=lambda t,f,grav=False:(fn(t,gl if grav else L,f,2,grav)) if fn is booth else fn(t,1 if grav else D,f,2,grav)
    for t in "ABC":
        text(s,16,y+14,NM[t])
        for grav,x,w,d,nm in((False,16,L,D,name),(True,700,gl,1,gname)):
            for f in("north","south","east"): out(a1(t,f,grav),t,nm,nm+"_"+f+".png")
            paste(s.c,a2(t,"north",grav),x,y+24,1); k=.62; yy=y+24+d*128+10
            paste(s.c,a2(t,"south",grav),x,yy,k); 
            paste(s.c,a2(t,"east",grav),x+w*128+14,y+24,k)
            paste(s.c,a2(t,"north",grav),x+w*128*k+16,yy,.3)
        y+=D*128+230 if D>1 else 330
    s.save(os.path.join(OUTD,fnm))
desks(booth,3,1,2,"RR_RecordingBooth","RR_GravRecordingBooth","Recording Booth (left), gravship version (right)","1_RecordingBooth.png")
desks(station,3,2,3,"RR_RadioStation","RR_GravRadioStation","Radio Station (left), gravship version (right)","2_RadioStation.png")
s=sheet(1260,760,"Radio Tower (top), gravship version (bottom), in-game size (small)")
for i,t in enumerate("ABC"):
    x=20+i*412; text(s,x,62,TN[t]); paste(s.c,tower(t,3,2),x,72,1); paste(s.c,tower(t,2,2,True),x,478,1); paste(s.c,tower(t,3,2),x+266,500,.3); paste(s.c,tower(t,2,2,True),x+266,640,.3)
    out(tower(t,3),t,"RR_RadioTower.png"); out(tower(t,2,1,True),t,"RR_GravRadioTower.png")
s.save(os.path.join(OUTD,"3_RadioTower.png"))
s=sheet(1000,350,"Radio Show Database")
for i,t in enumerate("ABC"): x=20+i*325; text(s,x,62,DN[t]); paste(s.c,database(t,4),x,76,2); paste(s.c,database(t),x+262,285,.3); out(database(t),t,"RR_RadioShowDatabase.png")
s.save(os.path.join(OUTD,"4_RadioShowDatabase.png"))
