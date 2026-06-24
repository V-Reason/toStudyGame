using UnityEngine;
using RPG2D.Core.Actor;

namespace RPG2D.Core.Combat
{
    /// <summary>
    /// 瞬时伤害负载数据
    /// </summary>
    [System.Serializable]
    public struct DamageData
    {
        public float damageValue;               // 伤害数值
        public Vector2 knockbackImpluse;        // 击退力
        public Direction attackerDir;           // 攻击者的朝向
        public bool isParryable;                // 是否可弹反

        public DamageData(float damageValue, Vector2 knockbackImpluse, Direction attackerDir, bool isParryable = false)
        {
            this.damageValue = damageValue;
            this.knockbackImpluse = knockbackImpluse;
            this.attackerDir = attackerDir;
            this.isParryable = isParryable;
        }
    }
}