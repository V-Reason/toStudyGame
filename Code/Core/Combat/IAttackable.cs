using System.Collections.Generic;
using RPG2D.Core.Checker;

namespace RPG2D.Core.Combat
{
    /// <summary>
    /// 可攻击的对象
    /// </summary>
    public interface IAttackable
    {
        /// <summary>
        /// 攻击
        /// </summary>
        void Attack(in DamageData damageData, in AttackRangeChecker attackChecker, in HashSet<IDamageable> hitRegistry);
    }
}