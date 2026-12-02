using UnityEngine;

namespace Demo
{
    // Monster2 复用 Monster1 的全部 AI：巡逻(左右边界+转身停顿)、检测盒(随朝向镜像)、追击、
    // 前摇攻击(attackDelay 出盒)、受击硬直、死亡销毁，以及"攻击期间锁状态/玩家死亡后停手"这些规则。
    //
    // 两只怪的差异只走 Inspector 数值（记得按这只怪自己的动画长度填，别照抄 Monster1）：
    //   attackDelay=0.7  attack 的武器帧在 t=0.75/0.875（像素实测最远 2.45 单位）
    //   attackTime=1.0   Attack clip 长度
    //   hurtTime=0.5     TakeDmg clip 长度（Monster1 是 0.667，不能共用）
    //   dieTime=2.0      尸体保留时长
    //
    // 以后要让 Monster2 有独特行为，就在这里 override 父类的 virtual 方法，例如：
    //   public override void AttackEnter() { base.AttackEnter(); /* 追加特效/音效 */ }
    //   public override void PursuitUpdate() { /* 换成远程怪的风筝逻辑 */ }
    public class Monster2 : EnemyController
    {

    }
}
