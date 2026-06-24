using System;
using UnityEngine;
using RPG2D.Core.Actor;
using RPG2D.Core.Checker;
using RPG2D.Core.Combat;
using System.Collections.Generic;

namespace RPG2D.Character.Player
{
    /// <summary>
    /// 玩家对象行为执行器，以及数值存放（血量，体力等）
    /// 不用于逻辑判断，仅仅会执行相应动作，
    /// 是否应该执行交给上层处理
    /// </summary>
    public class Actor : CombatActor<PlayerData>
    {
        // 内部参数
        private PlayerData playerData => actorData;
        private float originalGravityScale; // 辅助变量

        // 对外
        [HideInInspector]
        public CapsuleCollider2D cld;

        protected override void Awake()
        {
            base.Awake();
            cld = GetComponent<CapsuleCollider2D>();
        }

        /// <summary>
        /// 攻击
        /// </summary>
        public void Attack(int comboIndex, in AttackRangeChecker attackChecker, in HashSet<IDamageable> hitRegistry)
        {
            if (comboIndex < 0)
                return;

            // TODO: 伤害计算
            DamageData damageData = playerData.combos[comboIndex].damageData;
            damageData.attackerDir = currFacing;

            // 碰撞判定与伤害分发
            Attack(damageData, attackChecker, hitRegistry);
        }

        /// <summary>
        /// 攻击位移
        /// </summary>
        public void AttackOffset(Vector2 impulse)
        {
            impulse = new Vector2(impulse.x * (float)currFacing, impulse.y);
            ApplyImpulse(impulse);
        }

        /// <summary>
        /// 角色开始冲刺，
        /// 会冻结重力，
        /// 水平定速，纵向归零
        /// </summary>
        public void StartDash()
        {
            // 记录并冻结重力
            originalGravityScale = rb.gravityScale;
            rb.gravityScale = 0;

            // 计算方向
            Direction dashDir = currFacing;

            // 冲！
            //水平得速，纵向归零
            ApplyVelocity(new Vector2((float)dashDir * playerData.dashSpeed, 0));
        }
        /// <summary>
        /// 角色保持冲刺，
        /// 水平保持，纵向持零
        /// </summary>
        public void MaintainDash()
        {
            // 计算方向
            Direction dashDir = currFacing;
            // 水平持速，纵向归零
            ApplyVelocity(new Vector2((float)dashDir * playerData.dashSpeed, 0));
        }
        /// <summary>
        /// 角色结束冲刺，
        /// 恢复重力，计算惯性
        /// </summary>
        /// <param name="isInterrupted">用于抉择惯性的大小</param>
        public void StopDash(bool isInterrupted)
        {
            // 恢复重力
            rb.gravityScale = originalGravityScale;
            // 是否被打断
            float inertia = playerData.dashInertia;
            if (isInterrupted) inertia = playerData.dashInertiaByInterrupted;
            // 保留惯性
            ApplyVelocity(new Vector2(rb.velocity.x * playerData.dashInertia, 0));
        }

        // 滑墙
        public void WallSilde()
        {
            // 下落减速
            float currentSpeed = rb.velocity.y;                 // 当前速度
            float targetSpeed = actorData.wallSlideMaxSpeed;    // 目标速度

            bool isReachedTarget = Mathf.Abs(currentSpeed) >= Mathf.Abs(targetSpeed);
            if (!isReachedTarget) return;

            float speedDif = targetSpeed - currentSpeed;    // 速度差
            float impulse = speedDif * rb.mass / 10;        // 加速动量

            ApplyImpulse(Vector2.up * impulse);
        }
    }
}