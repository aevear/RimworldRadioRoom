using Waylith.Graphics.Textures.BlockCompression;
// extract <in-dir> <out-dir>: unpacks the base game's compressed textures. Writes name.rgba = int32 width, int32 height, pixels.
foreach (var f in Directory.GetFiles(args[0])) {
  var d = File.ReadAllBytes(f); int h = BitConverter.ToInt32(d,12), w = BitConverter.ToInt32(d,16); uint fourcc = BitConverter.ToUInt32(d,84);
  int fmt = fourcc==0x30315844 ? BitConverter.ToInt32(d,128) : 0; int off = fourcc==0x30315844 ? 148 : 128;
  int mips = Math.Max(1, BitConverter.ToInt32(d,28)); var o = new byte[8+w*h*4]; BitConverter.GetBytes(w).CopyTo(o,0); BitConverter.GetBytes(h).CopyTo(o,4);
  var body = d.AsSpan(off);
  if (fmt is 98 or 99) {
    int n=0; for(int m=0;m<mips;m++) n += Math.Max(1,((w>>m)+3)/4)*Math.Max(1,((h>>m)+3)/4)*16;
    var bl = new byte[n]; if (f.EndsWith(".split")) { if(!Bc7StreamSplit.TryJoin(body, bl)) { Console.WriteLine("JOINFAIL "+f+" mips "+mips); continue; } } else body[..n].CopyTo(bl);
    var px = new byte[64]; int bw=(w+3)/4;
    for (int b=0;b<bw*((h+3)/4);b++) { BcBlockDecoder.DecodeBc7Block(bl.AsSpan(b*16,16), px);
      for(int y=0;y<4;y++) for(int x=0;x<4;x++){ int X=b%bw*4+x,Y=b/bw*4+y; if(X<w&&Y<h) px.AsSpan((y*4+x)*4,4).CopyTo(o.AsSpan(8+(Y*w+X)*4)); } }
  } else if (fmt == 80) { // BC4: endpoints then indices, spread to grey
    int n=0; for(int m=0;m<mips;m++) n += Math.Max(1,((w>>m)+3)/4)*Math.Max(1,((h>>m)+3)/4)*8; int nb=n/8, bw=(w+3)/4; var bl=new byte[8]; var px=new byte[64]; bool sp=f.EndsWith(".split");
    for (int b=0;b<bw*((h+3)/4);b++) { if(sp){ body.Slice(b*2,2).CopyTo(bl); body.Slice(nb*2+b*6,6).CopyTo(bl.AsSpan(2)); } else body.Slice(b*8,8).CopyTo(bl);
      BcBlockDecoder.DecodeBc4Block(bl, px);
      for(int y=0;y<4;y++) for(int x=0;x<4;x++){ int X=b%bw*4+x,Y=b/bw*4+y; if(X<w&&Y<h){ int q=8+(Y*w+X)*4; o[q]=o[q+1]=o[q+2]=px[(y*4+x)*4]; o[q+3]=255; } } }
  } else if (fmt is 28 or 29) body[..(w*h*4)].CopyTo(o.AsSpan(8));
  else { Console.WriteLine($"FMT {fmt} {fourcc:x} {f}"); continue; }
  File.WriteAllBytes(Path.Combine(args[1], Path.GetFileName(f).Split('.')[0]+".rgba"), o); }
