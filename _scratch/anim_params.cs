var sb = new System.Text.StringBuilder();
string path = "D:/unity/项目/Demo/Assets/Animator/PlayerAnim.controller";
var ac = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.RuntimeAnimatorController>(path);
if (ac == null) return "鎵句笉鍒?controller: " + path;
sb.Append("鍙傛暟:\n");
foreach (var p in ac.parameters) sb.Append("   " + p.name + " : " + p.type + "\n");
sb.Append("鐘舵€?\n");
var layers = ac.layerCount;
for (int l = 0; l < layers; l++) {
    var st = ac.layers[l].stateMachine;
    foreach (var s in st.states) sb.Append("   [" + st.name + "] " + s.name + "\n");
}
return sb.ToString();
