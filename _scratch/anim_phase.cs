var sb = new System.Text.StringBuilder();
var go = GameObject.Find("Player");
var anim = go.GetComponent<Animator>();
var comp = go.GetComponent("player");
int hIdle = Animator.StringToHash("idle"), hMove = Animator.StringToHash("move"), hJump = Animator.StringToHash("JUMP");
System.Func<int, string> nm = (h) => h == hIdle ? "idle" : h == hMove ? "move" : h == hJump ? "JUMP" : ("?" + h);

// 临时禁用脚本，纯测状态机（Move 不会再抢 Isrun）
comp.GetType().GetProperty("enabled").SetValue(comp, false);
anim.SetBool("Isrun", false);
anim.SetBool("IsAirborne", false);
UnityEditor.EditorPrefs.SetString("ph_log", "");
UnityEditor.EditorPrefs.SetFloat("ph_stop", 0f);
int[] tick = new int[1];

UnityEditor.EditorApplication.CallbackFunction rec = null;
rec = () =>
{
    tick[0]++;
    var st = anim.GetCurrentAnimatorStateInfo(0);
    UnityEditor.EditorPrefs.SetString("ph_log", UnityEditor.EditorPrefs.GetString("ph_log") + "|" + tick[0] + ":" + nm(st.shortNameHash));

    if (tick[0] == 4) { anim.SetBool("IsAirborne", true); }                 // 起飞
    if (tick[0] == 40) { anim.SetBool("IsAirborne", false); anim.SetBool("Isrun", true); }  // 落地且按着方向
    if (tick[0] == 80) { anim.SetBool("Isrun", false); }                     // 停下
    if (tick[0] == 110) { anim.SetBool("IsAirborne", true); }                // 再跳
    if (tick[0] == 140) { anim.SetBool("IsAirborne", false); }               // 落地不按方向

    if (tick[0] >= 165)
    {
        UnityEditor.EditorApplication.update -= rec;
        UnityEditor.EditorPrefs.SetInt("ph_done", tick[0]);
        comp.GetType().GetProperty("enabled").SetValue(comp, true);
    }
};
UnityEditor.EditorApplication.update += rec;
UnityEngine.Application.runInBackground = true;
return "相位测试启动: 4=起飞 40=落地+按方向 80=松方向 110=再跳 140=落地不按";