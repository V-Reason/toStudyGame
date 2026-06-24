using UnityEngine;
using RPG2D.Core.Data;
using RPG2D.Core.Combat;
using RPG2D.Core.Checker;
using System.Collections.Generic;

namespace RPG2D.Core.Actor
{
    /// <summary>
    /// 可战斗/受击的对象
    /// </summary>
    public abstract class CombatActor<TActorData> : BaseActor<TActorData>, IAttackable, IDamageable
        where TActorData : DamageableActorData
    {
        protected float maxHp;
        protected float currentHp;

        public SpriteFX fx { get; protected set; }

        protected override void Awake()
        {
            base.Awake();
            fx = GetComponentInChildren<SpriteFX>();
        }

        protected override void Start()
        {
            currentHp = maxHp = actorData.maxHp;
        }

        public virtual void Attack(in DamageData damageData, in AttackRangeChecker attackChecker, in HashSet<IDamageable> hitRegistry)
        {
            if (attackChecker == null)
                return;

            if (!attackChecker.framCheck) attackChecker.Check();

            if (!attackChecker.inRange) return;

            // 碰撞判定与伤害分发
            for (int i = 0; i < attackChecker.hitCnt; ++i)
            {
                Collider2D hitCollider = attackChecker[i];
                if (hitCollider == null) continue;
                if (hitCollider.TryGetComponent<IDamageable>(out var target))
                {
                    if (!hitRegistry.Contains(target))
                    {
                        target.Damage(damageData);
                        hitRegistry.Add(target);
                    }
                }
            }
        }

        public virtual void Damage(in DamageData damageData)
        {
            if (currentHp <= 0) return;

            // 调试Log
            Debug.Log(
                $"[Combat] " +
                $"{gameObject.name} 受到攻击，" +
                $"方向{damageData.attackerDir}，" +
                $"伤害{damageData.damageValue}，" +
                $"生命{currentHp}/{maxHp}"
            );

            // 扣血
            currentHp -= damageData.damageValue;
            currentHp = Mathf.Max(0, currentHp);

            // 特效
            fx?.PlayFlash();

            // 物理击退
            KnockBack(damageData.knockbackImpluse, damageData.attackerDir);

            // 回调
            OnDamaged(damageData);

            // 死亡检测
            if (currentHp <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 回调函数，子类重写
        /// </summary>
        protected virtual void OnDamaged(in DamageData damageData)
        {
            // 空逻辑
        }

        /// <summary>
        /// 物理击退
        /// </summary>
        public virtual void KnockBack(Vector2 impulse, Direction attackerDir)
        {
            if (impulse == Vector2.zero) return;

            // 击退方向与攻击者面朝方向一致
            Vector2 finalImpulse = new Vector2(impulse.x * (float)attackerDir, impulse.y);
            ApplyImpulse(finalImpulse);
        }

        /// <summary>
        /// 死亡逻辑
        /// </summary>
        protected virtual void Die()
        {
            Debug.Log($"[Combat] {gameObject.name}死亡！！！");
        }
    }
}