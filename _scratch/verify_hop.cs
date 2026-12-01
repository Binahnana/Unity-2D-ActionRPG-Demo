var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
var col = go.GetComponent<Collider2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

// 1. 写入新值到场景组件
var so = new UnityEditor.SerializedObject(comp);
so.FindProperty("jumpVelocity").floatValue = 11.5f;
so.ApplyModifiedProperties();
sb.Append("jumpVelocity -> " + so.FindProperty("jumpVelocity").floatValue + "\n");

// 2. 确定性验证：从坑底起跳，看能不能落到木台顶面
type.GetProperty("enabled").SetValue(comp, false);
Physics2D.simulationMode = SimulationMode2D.Script;
var fX = type.GetField("XInput", B);
var fG = type.GetField("groundedNow", B);
float feetOffset = col.bounds.min.y - go.transform.position.y;   // 碰撞盒底边相对 transform 的偏移
sb.Append("碰撞盒底边相对 transform 偏移 = " + feetOffset.ToString("0.000") + "\n");
sb.Append("起点x | 落点x | 落点y | 踩在 | 台面y | 结果\n");

foreach (float startX in new[] { -6f, -4.5f, -3f, -1.5f })
{
    float pitTop = -6.84f;
    rb.position = new Vector2(startX, pitTop - feetOffset);
    rb.linearVelocity = Vector2.zero;
    Physics2D.SyncTransforms();
    fX.SetValue(comp, 0f);
    type.GetMethod("CheckGround").Invoke(comp, null);
    type.GetMethod("FixMove").Invoke(comp, null);
    Physics2D.Simulate(1f / 60f);
    type.GetMethod("CheckGround").Invoke(comp, null);
    float ymax = rb.position.y;

    fX.SetValue(comp, 1f);
    type.GetMethod("Jump").Invoke(comp, null);
    int steps = 0; bool landed = false;
    for (int i = 0; i < 300; i++)
    {
        type.GetMethod("FixMove").Invoke(comp, null);
        Physics2D.Simulate(1f / 60f);
        type.GetMethod("CheckGround").Invoke(comp, null);
        steps++;
        if (rb.position.y > ymax) ymax = rb.position.y;
        if (i > 8 && (bool)fG.GetValue(comp)) { landed = true; break; }
    }
    var down = Physics2D.Raycast(new Vector2(rb.position.x, rb.position.y - feetOffset - 0.05f), Vector2.down, 1f, ~0);
    string who = down.collider == null ? "无" : down.collider.gameObject.name;
    float surf = down.collider ? down.point.y : float.NaN;
    bool onPlat = who.Contains("platform");
    sb.Append("  " + startX.ToString("0.0") + " | " + rb.position.x.ToString("0.00") + " | " + rb.position.y.ToString("0.00") +
              " | " + who + " | " + (float.IsNaN(surf) ? "--" : surf.ToString("0.00")) +
              " | " + (onPlat ? "跳上木台 ✓" : "没上去 ✗") + " 升高" + (ymax - (pitTop - feetOffset)).ToString("0.00") + " 滞空" + (steps / 60f).ToString("0.00") + "s\n");
}

Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
type.GetProperty("enabled").SetValue(comp, true);
fX.SetValue(comp, 0f);
rb.position = new Vector2(-28.41f, -1.32f);
rb.linearVelocity = Vector2.zero;
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
return sb.Append("已还原位置并启用组件（场景未保存）").ToString();
