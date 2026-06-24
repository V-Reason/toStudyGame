namespace RPG2D.Character.Player
{
    /// <summary>
    /// 移动状态
    /// </summary>
    public class MoveState : PlayerState
    {
        public MoveState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, true);
        }
        public override void OnUpdate()
        {
            base.OnUpdate();
            if (!stateMachine.detector.IsMoving)
            {
                stateMachine.SwitchState<IdleState>();
                return;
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

            stateMachine.actor.Move();
        }
        public override void Exit()
        {
            base.Exit();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, false);
        }
    }
}