var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var anim = go.GetComponent<Animator>();
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

int hIdle = Animator.StringToHash("idle"), hMove = Animator.StringToHash("move"), hJump = Animator.StringToHash("JUMP");
System.Func<int, string> nm = (h) => h == hIdle ? "idle" : h == hMove ? "move" : h == hJump ? "JUMP" : ("?" + h);

rb.position = new Vector2(-28.41f, -1.34f);
rb.linearVelocity = Vector2.zero;
Physics2D.SyncTransforms();

UnityEditor.EditorPrefs.SetString("log4", "");
UnityEditor.EditorPrefs.SetFloat("s4", 0f);
int[] tick = new int[1];
int[] groundedAfter = new int[1];

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    tick[0]++;
    bool g = (bool)type.GetField("groundedNow", B).GetValue(comp);
    var st = anim.GetCurrentAnimatorStateInfo(0);
    string state = nm(st.shortNameHash);

    // 落地后假装"按着方向键"，验证 JUMP -> move
    if (g && tick[0] > 10) { anim.SetBool("Isrun", true); }

    UnityEditor.EditorPrefs.SetString("log4", UnityEditor.EditorPrefs.GetString("log4") + "|" +
        tick[0] + ":" + state + (g ? "G" : "A") + " y=" + rb.position.y.ToString("0.00"));

    if (tick[0] == 5) type.GetMethod("Jump").Invoke(comp, null);
    if (g && tick[0] > 12 && state != "JUMP") groundedAfter[0] = tick[0];

    if (groundedAfter[0] > 0 && tick[0] > groundedAfter[0] + 12 || tick[0] > 900)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetFloat("s4", 0f);
        UnityEditor.EditorPrefs.SetInt("ticks4", tick[0]);
        UnityEditor.EditorPrefs.SetInt("landedAt", groundedAfter[0]);
    }
};
UnityEditor.EditorApplication.update += rec;
UnityEngine.Application.runInBackground = true;
return "记录器启动（跳→落地→强制 Isrun），tick=0";
