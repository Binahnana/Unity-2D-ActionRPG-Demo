var sb = new System.Text.StringBuilder();
int done = UnityEditor.EditorPrefs.GetInt("a2_done");
sb.Append("跑了 " + done + " tick\n");
var parts = UnityEditor.EditorPrefs.GetString("animlog2","").Split('|');
// 压缩成状态段
string last = ""; int start = -1;
foreach (var p in parts)
{
    if (string.IsNullOrEmpty(p)) continue;
    var seg = p.Split(':');
    int idx = int.Parse(seg[0]);
    string body = seg.Length > 1 ? seg[1] : "";
    string state = body.Split(' ')[0];
    if (state != last)
    {
        if (last != "") sb.Append("   tick " + start + "-" + (idx - 1) + " : " + last + "\n");
        last = state; start = idx;
    }
}
sb.Append("   tick " + start + "-" + parts.Length + " : " + last + "\n");
sb.Append("末尾几条原始记录:\n");
int n = 0; foreach (var p in parts) { if (string.IsNullOrEmpty(p)) continue; n++; }
int shown = 0;
foreach (var p in parts) { if (string.IsNullOrEmpty(p)) continue; if (n - shown <= 6) sb.Append("   " + p + "\n"); shown++; }
return sb.ToString();