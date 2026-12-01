var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var anim = go.GetComponent<Animator>();
var comp = go.GetComponent("player");
var type = comp.GetType();
System.Reflection.BindingFlags B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

// 名字表
int hIdle = Animator.StringToHash("idle"), hMove = Animator.StringToHash("move"),
    hJump = Animator.StringToHash("JUMP"), hAtk = Animator.StringToHash("attack");
System.Func<int, string> nm = (h) => h == hIdle ? "idle" : h == hMove ? "move" : h == hJump ? "JUMP" : h == hAtk ? "attack" : ("其他" + h);

UnityEditor.EditorPrefs.SetString("animlog", "");
UnityEditor.EditorPrefs.SetFloat("anim_t0", UnityEngine.Time.time);
UnityEditor.EditorPrefs.SetFloat("anim_stop", 0f);
int[] counter = new int[1];

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    counter[0]++;
    if (counter[0] % 4 == 0)
    {
        var st = anim.GetCurrentAnimatorStateInfo(0);
        float t = UnityEngine.Time.time - UnityEditor.EditorPrefs.GetFloat("anim_t0");
        bool g = (bool)type.GetField("groundedNow", B).GetValue(comp);
        bool air = false;
        var par = new AnimatorControllerParameter[0];
        air = !g;
        UnityEditor.EditorPrefs.SetString("animlog",
            UnityEditor.EditorPrefs.GetString("animlog") + "|" + t.ToString("0.00") + ":" + nm(st.shortNameHash) + (air ? "(空中)" : "(地面)"));
    }
    if (UnityEditor.EditorPrefs.GetFloat("anim_stop") > 0f)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetFloat("anim_stop", 0f);
    }
};
UnityEditor.EditorApplication.update += rec;

UnityEngine.Application.runInBackground = true;
// 起跳
type.GetMethod("CheckGround").Invoke(comp, null);
type.GetMethod("Jump").Invoke(comp, null);
sb.Append("已起跳，记录动画状态序列中…");
return sb.ToString();
