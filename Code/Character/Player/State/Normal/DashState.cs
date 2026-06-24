using UnityEngine;
using RPG2D.Utilities;
using RPG2D.Core.AnimationEvent;

namespace RPG2D.Character.Player
{
    /// <summary>
    /// 冲刺状态
    /// </summary>
    /// <remarks>
    /// 冲刺过程会被跳跃打断，
    /// 打断与否会影响冲刺结束时的惯性。
    /// 内含一个冲刺过程的计时器，用于确定冲刺状态。
    /// 同时调用状态机的冷却计时器，用于开启冲刺冷却。
    /// </remarks>
    public class DashState : PlayerState
    {
        public DashState(StateMachine stateMachine) : base(stateMachine) { }

        private bool isInterrupted;
        private bool isSlide;
        private Timer dashTimer = new Timer();

        public override void Enter()
        {
            base.Enter();
            isInterrupted = false;

            stateMachine.animator.SetTrigger(stateMachine.animator.Dash);
            stateMachine.animator.SetBool(stateMachine.animator.IsDashing, true);

            stateMachine.StartTimer(PlayerData.Action.CoolDown_Dash, stateMachine.actorData.dashCooldown);
            dashTimer.Start(stateMachine.actorData.dashDuration);


            stateMachine.actor.StartDash();

            // 滑铲特化
            isSlide = stateMachine.detector.IsGrounded;
            if (isSlide)
            {
                CapsuleCollider2D cld = stateMachine.actor.cld;
                PlayerData playerData = stateMachine.actorData;
                cld.offset = playerData.slideOffset;
                cld.size = playerData.slideSize;
                cld.direction = playerData.slideCldDirction;
            }
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            dashTimer.Tick(Time.deltaTime);
            stateMachine.actor.MaintainDash();

            if (stateMachine.controller.inputData.Jump)   // 冲刺被打断
                isInterrupted = true;

            if (isInterrupted)
            {
                stateMachine.SwitchState<JumpState>();
                return;
            }
            if (dashTimer.IsFinished)
            {
                stateMachine.SwitchState<FallState>();
                return;
            }
        }

        public override void Exit()
        {
            base.Exit();
            dashTimer.Stop();

            stateMachine.actor.StopDash(isInterrupted);
            stateMachine.animator.SetBool(stateMachine.animator.IsDashing, false);

            // 滑铲特化
            if (isSlide)
            {
                CapsuleCollider2D cld = stateMachine.actor.cld;
                PlayerData playerData = stateMachine.actorData;
                cld.offset = playerData.standOffset;
                cld.size = playerData.standSize;
                cld.direction = playerData.standCldDirction;
            }
        }
    }
}