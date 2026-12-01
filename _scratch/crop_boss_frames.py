from PIL import Image
import os
src = r"D:\unity\项目\Demo\Assets\Boss\Sprite Sheet\Bringer-of-Death-SpritSheet.png"
im = Image.open(src).convert("RGBA")
W,H = im.size
print("sheet", W, H)
# unity rect (x,y,w,h) with y from bottom
frames = {"idle0":(0,651,140,93), "walk8":(0,558,140,93), "walk11":(420,558,140,93), "atk16":(0,465,140,93), "atk20":(560,465,140,93), "hurt26":(280,372,140,93)}
scale = 4
bg = Image.new("RGBA", (0,0))
crops=[]
for k,(x,y,w,h) in frames.items():
    top = H - (y+h)
    c = im.crop((x, top, x+w, top+h))
    crops.append((k,c))
tw = sum(c.width for _,c in crops)*scale + 10*(len(crops)+1)
th = max(c.height for _,c in crops)*scale + 20
out = Image.new("RGBA",(tw,th),(255,255,255,255))
# checkerboard
for idx,(k,c) in enumerate(crops):
    c2 = c.resize((c.width*scale, c.height*scale), Image.NEAREST)
    xx = 10 + sum(cc.width*scale for _,cc in crops[:idx]) + 10*idx
    out.paste(c2,(xx,10),c2)
outp = r"D:\unity\项目\Demo\_scratch\boss_frames.png"
out.save(outp)
print(outp, out.size)

