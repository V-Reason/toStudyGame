using UnityEngine;
using RPG2D.Core.Actor;
using RPG2D.Utilities;

namespace RPG2D.Character.Player
{
    /// <summary>
    /// 滑墙状态
    /// </summary>
    public class WallState : PlayerState
    {
        private Direction wallDir;

        public WallState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();

            // 调整转向
            wallDir = stateMachine.detector.wallDir;
            stateMachine.actor.FlipTo(wallDir);

            // 刹住速度
            // stateMachine.actor.Stop();

            // 动画设置
            stateMachine.animator.SetBool(stateMachine.animator.IsWall, true);
            stateMachine.animator.SetInteger(stateMachine.animator.WallDir, (int)wallDir);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (stateMachine.detector.IsGrounded || !stateMachine.detector.TouchedWall)
            {
                stateMachine.SwitchState<FallState>();
                return;
            }
            if (stateMachine.controller.inputData.Jump)
            {
                stateMachine.StartTimer(PlayerData.Action.Lock_Move, stateMachine.actorData.wallJumpLockMoveDuration);       // 锁定Move()
                stateMachine.actor.Jump(stateMachine.actorData.wallJumpOffset * -(int)wallDir);
                // stateMachine.actor.FlipTo(wallDir == Direction.Left ? Direction.Right : Direction.Left);
                // stateMachine.StartTimer(PlayerData.Skill.Lock_Direction, stateMachine.actorData.wallJumpLockMoveDuration);  // 锁定Direction
                // stateMachine.SwitchState<FallState>();
                return;
            }
            // 滑墙
            stateMachine.actor.WallSilde();
            // 允许移动
            stateMachine.actor.Move();
        }

        public override void Exit()
        {
            base.Exit();

            // 调整转向
            stateMachine.actor.FlipTo(wallDir == Direction.Left ? Direction.Right : Direction.Left);

            // 动画设置
            stateMachine.animator.SetBool(stateMachine.animator.IsWall, false);
        }
    }
}