var sb = new System.Text.StringBuilder();
var player = GameObject.Find("Player");
var script = player.GetComponent<MonoBehaviour>();

// 脚本里的 rb 字段到底指向哪个物体？
var so = new UnityEditor.SerializedObject(script);
var rbProp = so.FindProperty("rb");
var rbTarget = rbProp == null ? null : rbProp.objectReferenceValue;
sb.Append("脚本 rb 字段 -> " + (rbTarget == null ? "NULL(没赋值!)" : rbTarget.name + " 属于物体 " + ((rbTarget as Component).gameObject.name)) + "\n");
var ownRb = player.GetComponent<Rigidbody2D>();
sb.Append("Player 自己的 RB -> " + (ownRb == null ? "无" : ownRb.name) + " 同一个物体? " + (rbTarget == ownRb) + "\n");
var animProp = so.FindProperty("Animator");
sb.Append("Animator 字段 -> " + (animProp.objectReferenceValue == null ? "NULL" : animProp.objectReferenceValue.name) + "\n");
var srProp = so.FindProperty("spriteRenderer");
sb.Append("spriteRenderer 字段 -> " + (srProp.objectReferenceValue == null ? "NULL" : srProp.objectReferenceValue.name) + "\n");

// 关掉脚本，纯物理滑行
if (script != null) script.enabled = false;
ownRb.position = new Vector2(-30f, -1.0f);
ownRb.linearVelocity = new Vector2(5f, 0f);
ownRb.WakeUp();
UnityEditor.EditorPrefs.SetString("coast", Time.time.ToString("F4") + "|" + (-30f).ToString("F4"));
sb.Append("滑行开始: t=" + Time.time.ToString("0.000") + " x=-30.00 vel=5.00");
return sb.ToString();
