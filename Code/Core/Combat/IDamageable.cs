namespace RPG2D.Core.Combat
{
    /// <summary>
    /// 可受击/可破坏的对象
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// 接受伤害
        /// </summary>
        /// <param name="damageData"></param>
        void Damage(in DamageData damageData);
    }
}