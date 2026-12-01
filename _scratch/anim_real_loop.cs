var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var anim = go.GetComponent<Animator>();
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

int hIdle = Animator.StringToHash("idle"), hMove = Animator.StringToHash("move"), hJump = Animator.StringToHash("JUMP");
System.Func<int, string> nm = (h) => h == hIdle ? "idle" : h == hMove ? "move" : h == hJump ? "JUMP" : ("?" + h);

// 先把玩家放回地面起点，避免上一次测试把它推走了
rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();

UnityEditor.EditorPrefs.SetString("log3", "");
UnityEditor.EditorPrefs.SetFloat("s3", 0f);
UnityEditor.EditorPrefs.SetFloat("y0", rb.position.y);
int[] tick = new int[1];

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    tick[0]++;
    bool g = (bool)type.GetField("groundedNow", B).GetValue(comp);
    var st = anim.GetCurrentAnimatorStateInfo(0);
    UnityEditor.EditorPrefs.SetString("log3", UnityEditor.EditorPrefs.GetString("log3") + "|" +
        tick[0] + ":" + nm(st.shortNameHash) + (g ? "G" : "A") + " y=" + rb.position.y.ToString("0.00"));
    if (tick[0] == 5) type.GetMethod("Jump").Invoke(comp, null);
    if (tick[0] >= 120 || UnityEditor.EditorPrefs.GetFloat("s3") > 0f)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetFloat("s3", 0f);
        UnityEditor.EditorPrefs.SetInt("ticks3", tick[0]);
    }
};
UnityEditor.EditorApplication.update += rec;
UnityEngine.Application.runInBackground = true;
UnityEditor.EditorApplication.isPaused = false;
return "已复位到 x=-28.41，记录器启动，第 5 tick 起跳";
