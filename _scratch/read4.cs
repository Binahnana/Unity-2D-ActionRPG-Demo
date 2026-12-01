var sb = new System.Text.StringBuilder();
sb.Append("总 tick=" + UnityEditor.EditorPrefs.GetInt("ticks4") + "  落地后切换发生在 tick=" + UnityEditor.EditorPrefs.GetInt("landedAt") + "\n");
var parts = UnityEditor.EditorPrefs.GetString("log4","").Split('|');
string last=""; int sIdx=-1; var segs=new System.Collections.Generic.List<string>();
foreach (var p in parts) {
  if (string.IsNullOrEmpty(p)) continue;
  var kv=p.Split(':'); int idx=int.Parse(kv[0]); string body=kv[1];
  string state=body.Split(' ')[0];
  if (state!=last) { if (last!="") segs.Add(last+" ["+sIdx+".."+(idx-1)+"]"); last=state; sIdx=idx; }
}
if (last!="") segs.Add(last+" ["+sIdx+".."+parts.Length+"]");
foreach (var x in segs) sb.Append("  " + x + "\n");
sb.Append("  末条: " + parts[parts.Length-1]);
return sb.ToString();