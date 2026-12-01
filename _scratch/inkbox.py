from PIL import Image
im = Image.open(r"D:\unity\项目\Demo\Assets\Boss\Sprite Sheet\Bringer-of-Death-SpritSheet.png").convert("RGBA")
W,H = im.size
PPU=100.0
def inkbox(x,y,w,h):
    top = H-(y+h)
    c = im.crop((x, top, x+w, top+h))
    a = c.split()[3]
    bb = a.getbbox()  # (left, upper, right, lower) in crop space
    return bb
# pivot for all frames
pivx, pivy = 106.81, 29.80
rows = {"idle":(651,8),"walk":(558,8),"attack":(465,10),"hurt":(372,3),"dead":(279,10),"skill":(186,9)}
for name,(y,n) in rows.items():
    centers=[]
    for i in range(n):
        x = i*140
        bb = inkbox(x,y,140,93)
        if bb is None: continue
        l,u,r,lo = bb
        cx = (l+r)/2.0
        centers.append((name+str(i), l,r, round(cx,1), round(cx-pivx,1), round((u+lo)/2- pivy,1)))
    print(name, "frame pivot=(%.1f,%.1f)"%(pivx,pivy))
    for c in centers: print("   ", c)
    if centers:
        avg = sum(z[3] for z in centers)/len(centers)
        print("    avg ink centerX rel pivot = %.2f px = %.3f local = %.2f world(7.59)" % (avg-pivx, (avg-pivx)/PPU, (avg-pivx)/PPU*7.59))
