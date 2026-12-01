var sb = new System.Text.StringBuilder();
sb.Append("done tick=" + UnityEditor.EditorPrefs.GetInt("ph_done") + "\n");
var parts = UnityEditor.EditorPrefs.GetString("ph_log","").Split('|');
string last=""; int s=-1;
foreach (var p in parts) {
  if (string.IsNullOrEmpty(p)) continue;
  var kv=p.Split(':'); int idx=int.Parse(kv[0]); string state=kv[1];
  if (state!=last) { if (last!="") sb.Append("  " + last + "  [" + s + ".." + (idx-1) + "]\n"); last=state; s=idx; }
}
if (last!="") sb.Append("  " + last + "  [" + s + ".." + (parts.Length-1) + "]\n");
var comp = GameObject.Find("Player").GetComponent("player");
sb.Append("player 组件已恢复启用=" + comp.GetType().GetProperty("enabled").GetValue(comp));
return sb.ToString();