using RPG2D.Core.Actor;
using UnityEngine;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 移动状态
    /// </summary>
    public class MoveState : EnemyState
    {
        private bool NeedToFlip => stateMachine.detector.TouchedWall || stateMachine.detector.IsCliff;

        public MoveState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, true);

            // 判断刚刚是不是在边缘发呆，是则转身
            if (NeedToFlip)
            {
                stateMachine.actor.Flip();
                stateMachine.detector.OnceDetect();
            }

            stateMachine.StartTimer(EnemyData.Action.Move, stateMachine.actorData.MoveTime);
        }
        public override void OnUpdate()
        {
            base.OnUpdate();
            if (stateMachine.IsTimeUp(EnemyData.Action.Move) || NeedToFlip)
            {
                // 可能会在边缘发会呆
                // stateMachine.actor.Flip();
                stateMachine.SwitchState<IdleState>();
                return;
            }
            if (stateMachine.detector.SeeTarget)
            {
                stateMachine.SwitchState<ReactState>();
                return;
            }
            stateMachine.actor.Move();
        }
        public override void Exit()
        {
            base.Exit();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, false);
        }
    }
}