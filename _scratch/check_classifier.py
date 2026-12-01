import csv
from collections import Counter

full = {r["sprite"]: r for r in csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\FullTiles.csv", encoding="utf-8"))}
used = [r["sprite"] for r in csv.DictReader(open(r"D:\unity\项目\Demo\_scratch\Tiles.csv", encoding="utf-8")) if r["set"] == "fill"]

c = Counter(full[k]["edge"] for k in used if k in full)
print("我当初当作「实心填充」用的 %d 个件，被自动朝向分类判成：" % len(used))
print("  ", dict(c))
print("  样例:")
for k in used[:10]:
    if k in full:
        print("     %-22s -> %s" % (k, full[k]["edge"]))
