using UnityEngine;
using RPG2D.Core.Actor;
using RPG2D.Core.Combat;
using RPG2D.Core.Checker;
using System.Collections.Generic;
using static RPG2D.Utilities.Logger;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 玩家对象行为执行器，以及数值存放（血量，体力等）
    /// 不用于逻辑判断，仅仅会执行相应动作，
    /// 是否应该执行交给上层处理
    /// </summary>
    public class Actor : CombatActor<EnemyData>
    {
        // 内部参数
        private EnemyData EnemyData => actorData;
        private new Controller controller => base.controller as Controller;

        protected override void OnDamaged(in DamageData damageData)
        {
            base.OnDamaged(damageData);

            var stateMachine = GetComponent<StateMachine>();
            stateMachine?.SwitchState<ChaseState>();
        }

        public void Attack(in AttackRangeChecker attackChecker, in HashSet<IDamageable> hitRegistry)
        {
            DamageData damageData = EnemyData.damageData;
            damageData.attackerDir = currFacing;
            Attack(damageData, attackChecker, hitRegistry);
        }

        public override void Move()
        {
            controller.SetMoveInput(new Vector2((float)currFacing, 0));
            base.Move();
        }

        public void Chase(Vector2 targetPos)
        {
            // 计算方向
            float dirX = Mathf.Sign(targetPos.x - transform.position.x);
            // 控制转向
            FlipTo(dirX > 0 ? Direction.Right : Direction.Left);
            // 执行追击
            Move();
        }
        public void StopChase()
        {
            controller.ResetAllInput();
            // Stop();
        }
    }
}