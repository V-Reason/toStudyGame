namespace RPG2D.Character.Player
{
    /// <summary>
    /// 待机状态
    /// </summary>
    public class IdleState : PlayerState
    {
        public IdleState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetBool(stateMachine.animator.IsIdle, true);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (stateMachine.detector.IsMoving)
            {
                stateMachine.SwitchState<MoveState>();
                return; // 立即切断逻辑！！！
            }
            if (!stateMachine.detector.IsGrounded)
            {
                stateMachine.SwitchState<FallState>();
                return;
            }
            if (stateMachine.detector.IsGrounded && stateMachine.controller.inputData.Jump)
            {
                stateMachine.SwitchState<JumpState>();
                return;
            }
            if (stateMachine.controller.inputData.Attack)
            {
                stateMachine.SwitchState<AttackState>();
                return;
            }
        }

        public override void Exit()
        {
            base.Exit();
            stateMachine.animator.SetBool(stateMachine.animator.IsIdle, false);
        }
    }
}