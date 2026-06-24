namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 待机状态
    /// </summary>
    public class IdleState : EnemyState
    {
        public IdleState(StateMachine stateMachine) : base(stateMachine) { }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetBool(stateMachine.animator.IsIdle, true);

            stateMachine.StartTimer(EnemyData.Action.Idle, stateMachine.actorData.IdleTime);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (stateMachine.actorData.role != EnemyData.Role.Guard
            && stateMachine.IsTimeUp(EnemyData.Action.Idle))
            {
                stateMachine.SwitchState<MoveState>();
                return;
            }
            if (stateMachine.detector.SeeTarget)
            {
                stateMachine.SwitchState<ReactState>();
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