using System.Collections.Generic;
using RPG2D.Core.AnimationEvent;
using RPG2D.Core.Checker;
using RPG2D.Core.Combat;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 攻击状态
    /// </summary>
    public class AttackState : EnemyState
    {
        private AttackRangeChecker attackRangeChecker;
        private readonly HashSet<IDamageable> alreadyHitTargets = new();

        public AttackState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetTrigger(stateMachine.animator.Attack);
            attackRangeChecker = stateMachine.detector.GetChecker<AttackRangeChecker>();
            alreadyHitTargets.Clear();
        }

        public override void OnAnimationEvent(AEType eventType)
        {
            base.OnAnimationEvent(eventType);

            switch (eventType)
            {
                case AEType.AttackJudge:
                    stateMachine.actor.Attack(attackRangeChecker, alreadyHitTargets);
                    break;

                case AEType.AttackEnd:
                    stateMachine.SwitchState<ChaseState>();
                    return;
                //break;

                default:
                    break;
            }
        }
    }
}