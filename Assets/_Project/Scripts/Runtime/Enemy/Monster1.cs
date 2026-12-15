namespace Demo
{
    /// <summary>
    /// 哥布林（Monster1）：继承自抽象基类 EnemyController。
    /// 基础巡逻/追击/攻击/受击/死亡 AI 与数值配置均复用基类 + Enemies.json（enemyId = "goblin"）。
    /// 后续如需为哥布林增加专属机制，可在此 override 基类虚方法或扩展专属状态。
    /// </summary>
    public class Monster1 : EnemyController
    {
    }
}
