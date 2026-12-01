from PIL import Image
im = Image.open(r"D:\unity\项目\Demo\Assets\Boss\Sprite Sheet\Bringer-of-Death-SpritSheet.png").convert("RGBA")
W,H = im.size
pivx, pivy = 106.81, 29.80
PPU=100.0; SCALE=7.59
def ink(x,y,w,h):
    top = H-(y+h)
    c = im.crop((x, top, x+w, top+h))
    bb = c.split()[3].getbbox()
    if bb is None: return None
    l,u,r,lo = bb
    # 以“帧底为 0、向上为正”的像素坐标
    return dict(left=l, right=r, bottom=h-lo, top=h-u)
for name,(y,idxs) in {"idle":(651,[0,4]),"walk":(558,[0,4,7]),"attack":(465,[0,1,2]),"hurt":(372,[1])}.items():
    for i in idxs:
        d = ink(i*140,y,140,93)
        if not d: continue
        cx = (d['left']+d['right'])/2 - pivx
        print(f"{name}{i}: inkX {d['left']}..{d['right']}  centerX_rel_pivot={cx:+.1f}px = {cx/PPU*SCALE:+.2f}world | inkY {d['bottom']}..{d['top']}  headTop_rel_pivot={d['top']-pivy:+.1f}px = {(d['top']-pivy)/PPU*SCALE:+.2f}world  feet={d['bottom']-pivy:+.1f}px")
print()
print("Monster2/Monster1 参考：血条 canvas local y=0.14, scale 5.21 -> world", 0.14*5.21, " + slider 0.73*0.1*5.21 =", round(0.73*0.1*5.21,2), "=> 合计", round(0.14*5.21+0.0380,2))
