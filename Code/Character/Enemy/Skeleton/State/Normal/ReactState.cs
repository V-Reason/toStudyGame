using RPG2D.Core.AnimationEvent;
using RPG2D.Core.Checker;
using UnityEngine;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 警觉状态
    /// </summary>
    public class ReactState : EnemyState
    {
        private SightChecker sightChecker;

        public ReactState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetTrigger(stateMachine.animator.React);
            sightChecker = stateMachine.detector.GetChecker<SightChecker>();

            // 定身
            stateMachine.actor.Stop();

            // 转身面向目标
            if (sightChecker?.detectedTarget != null)
            {
                float dirX = Mathf.Sign(sightChecker.detectedTarget.transform.position.x - stateMachine.transform.position.x);
                stateMachine.actor.FlipTo(dirX > 0 ? Core.Actor.Direction.Right : Core.Actor.Direction.Left);
            }
        }

        public override void OnAnimationEvent(AEType eventType)
        {
            base.OnAnimationEvent(eventType);

            switch (eventType)
            {
                // 警觉
                case AEType.ReactEnd:
                    if (sightChecker?.detectedTarget != null && sightChecker.canSeeTarget)
                    {
                        stateMachine.SwitchState<ChaseState>();
                        return;
                    }
                    else
                    {
                        stateMachine.SwitchState<IdleState>();
                        return;
                    }
                // break;

                default:
                    break;
            }
        }
    }
}