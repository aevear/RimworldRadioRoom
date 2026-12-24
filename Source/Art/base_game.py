"""Base game art for the animation, read from the installed game. Nothing from it is saved in this mod: it goes to a cache folder.

Needs zstd and the .NET SDK, and the mod sitting in the game's Mods folder.
"""
import glob,os,shutil,struct,subprocess,tempfile,zipfile
from PIL import Image
HERE=os.path.dirname(os.path.abspath(__file__))
GAME=os.path.join(HERE,"..","..","..","..")
CACHE=os.path.expanduser("~/.cache/rimradio_art")

def fetch(names,fonts=()):
    """Fills the cache. Names are texture paths as in the defs, fonts are file names."""
    want={"Resources/Textures/"+n:n.replace("/","__") for n in names if not os.path.exists(path(n))}
    want.update({"Resources/Fonts/"+n:n for n in fonts if not os.path.exists(os.path.join(CACHE,n))})
    if not want: return
    os.makedirs(CACHE,exist_ok=True); G=os.path.join(GAME,"Assets.zip"); z=zipfile.ZipFile(G); found=set()
    with tempfile.TemporaryDirectory() as T,open(G,"rb") as f:
        for d in("in","out","build"): os.mkdir(os.path.join(T,d))
        for i in z.infolist():
            key=i.filename if i.filename in want else i.filename.split(".")[0]
            if key not in want: continue
            f.seek(i.header_offset); h=f.read(30); f.seek(sum(struct.unpack("<HH",h[26:30])),1); d=f.read(i.compress_size)
            if i.compress_type==93: d=subprocess.run(["zstd","-dcq"],input=d,capture_output=True,check=True).stdout # Python 3.12 can't read zstd
            font=key.startswith("Resources/Fonts/"); found.add(key)
            with open(os.path.join(CACHE,want[key]) if font else os.path.join(T,"in",want[key]+"."+i.filename.split(".",1)[1]),"wb") as o: o.write(d)
        assert found==set(want),("not in the game",set(want)-found)
        dotnet=shutil.which("dotnet") or os.path.expanduser("~/.dotnet/dotnet"); env=dict(os.environ,DOTNET_ROOT=os.path.dirname(os.path.realpath(dotnet)))
        shutil.copy(os.path.join(HERE,"extract","Program.cs"),os.path.join(T,"build"))
        with open(os.path.join(HERE,"extract","extract.csproj")) as s,open(os.path.join(T,"build","extract.csproj"),"w") as o: o.write(s.read().replace("../../../../../",os.path.realpath(GAME)+"/"))
        subprocess.run([dotnet,"run","--project",os.path.join(T,"build"),"--",os.path.join(T,"in"),os.path.join(T,"out")],check=True,env=env)
        for p in glob.glob(os.path.join(T,"out","*.rgba")):
            with open(p,"rb") as r: d=r.read()
            Image.frombytes("RGBA",struct.unpack("<ii",d[:8]),d[8:]).save(os.path.join(CACHE,os.path.basename(p)[:-5]+".png"))
def path(n): return os.path.join(CACHE,n.replace("/","__")+".png")
def load(n): return Image.open(path(n)).convert("RGBA")
