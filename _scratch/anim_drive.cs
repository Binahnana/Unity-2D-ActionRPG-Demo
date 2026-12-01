var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var anim = go.GetComponent<Animator>();
var comp = go.GetComponent("player");
var type = comp.GetType();
var rb = go.GetComponent<Rigidbody2D>();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

int hIdle = Animator.StringToHash("idle"), hMove = Animator.StringToHash("move"), hJump = Animator.StringToHash("JUMP");
System.Func<int, string> nm = (h) => h == hIdle ? "idle" : h == hMove ? "move" : h == hJump ? "JUMP" : ("?" + h);

// 手动驱动：禁用组件，由记录器每帧喂输入并调用它的方法
type.GetProperty("enabled").SetValue(comp, false);
var fX = type.GetField("XInput", B);
var fG = type.GetField("groundedNow", B);
var mCheck = type.GetMethod("CheckGround");
var mFix = type.GetMethod("FixMove");
var mMove = type.GetMethod("Move");

UnityEditor.EditorPrefs.SetString("animlog2", "");
UnityEditor.EditorPrefs.SetFloat("a2_t0", UnityEngine.Time.time);
UnityEditor.EditorPrefs.SetFloat("a2_stop", 0f);
UnityEditor.EditorPrefs.SetFloat("a2_y0", rb.position.y);
int[] tick = new int[1];

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    tick[0]++;
    fX.SetValue(comp, 1f);              // 假装一直按着右
    mCheck.Invoke(comp, null);
    mFix.Invoke(comp, null);
    mMove.Invoke(comp, null);           // 让 Isrun 变 true

    bool g = (bool)fG.GetValue(comp);
    var st = anim.GetCurrentAnimatorStateInfo(0);
    string line = tick[0].ToString() + ":" + nm(st.shortNameHash) + (g ? "地面" : "空中") + " y=" + rb.position.y.ToString("0.00") + " x=" + rb.position.x.ToString("0.00");
    UnityEditor.EditorPrefs.SetString("animlog2", UnityEditor.EditorPrefs.GetString("animlog2") + "|" + line);

    if (tick[0] == 3) type.GetMethod("Jump").Invoke(comp, null);          // 第 3 帧起跳
    if (tick[0] >= 150 || (tick[0] > 20 && g && nm(st.shortNameHash) == "move"))
    {
        UnityEditor.EditorPrefs.SetFloat("a2_stop", 1f);
    }
    if (UnityEditor.EditorPrefs.GetFloat("a2_stop") > 0f)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetFloat("a2_stop", 0f);
        type.GetProperty("enabled").SetValue(comp, true);
        UnityEditor.EditorPrefs.SetInt("a2_done", tick[0]);
    }
};
UnityEditor.EditorApplication.update += rec;
UnityEngine.Application.runInBackground = true;
return "手动驱动记录器已启动（第 3 帧起跳），tick=" + tick[0];
