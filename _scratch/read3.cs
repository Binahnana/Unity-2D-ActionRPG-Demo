var sb = new System.Text.StringBuilder();
sb.Append("ticks=" + UnityEditor.EditorPrefs.GetInt("ticks3") + "\n");
var parts = UnityEditor.EditorPrefs.GetString("log3","").Split('|');
string last=""; int startIdx=-1; var segs=new System.Collections.Generic.List<string>();
foreach (var p in parts) {
  if (string.IsNullOrEmpty(p)) continue;
  var kv = p.Split(':'); int idx=int.Parse(kv[0]); string body=kv[1];
  string state = body.Split(' ')[0];
  if (state != last) { if (last!="") segs.Add(last + " [" + startIdx + "-" + (idx-1) + "]"); last = state; startIdx = idx; }
}
if (last!="") segs.Add(last + " [" + startIdx + "-" + parts.Length + "]");
foreach (var s in segs) sb.Append("  " + s + "\n");
sb.Append("  首条: " + parts[0] + "\n  末条: " + parts[parts.Length-1]);
return sb.ToString();