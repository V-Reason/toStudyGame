using RPG2D.Character.Player;
using RPG2D.Core.Checker;
using RPG2D.Core.Data;
using UnityEngine;
using static RPG2D.Utilities.Logger;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 追击状态
    /// </summary>
    public class ChaseState : EnemyState
    {
        private SightChecker sightChecker;
        private AttackRangeChecker attackChecker;
        private Transform target;
        private bool isHesitating;

        public ChaseState(StateMachine stateMachine) : base(stateMachine) { }

        private void EnterHesitatingAnimation()
        {
            stateMachine.animator.SetBool(stateMachine.animator.IsIdle, true);
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, false);
        }
        private void ExitHesitatingAnimation()
        {
            stateMachine.animator.SetBool(stateMachine.animator.IsIdle, false);
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, true);
        }

        public override void Enter()
        {
            base.Enter();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, true);

            sightChecker = stateMachine.detector.GetChecker<SightChecker>();
            attackChecker = stateMachine.detector.GetChecker<AttackRangeChecker>();
            attackChecker.framCheck = true; // 感官开启

            // 仅在检测到新目标时才更新target
            if (sightChecker?.detectedTarget != null)
            {
                target = sightChecker.detectedTarget.transform;
            }
            // 追击时看不见目标时不删除历史记忆target
            if (target != null && !sightChecker.canSeeTarget)
            {
                stateMachine.StartTimer(EnemyData.Action.Chase, stateMachine.actorData.ChaseTime);
            }

            isHesitating = false;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();

            // 是否丢失目标
            if (target == null || (!sightChecker.canSeeTarget && stateMachine.IsTimeUp(EnemyData.Action.Chase)))
            {
                stateMachine.SwitchState<IdleState>();
                return;
            }

            // 丢失目标也保持一段时间的追逐
            if (sightChecker.canSeeTarget)
            {
                target = sightChecker?.detectedTarget.transform;
                stateMachine.StartTimer(EnemyData.Action.Chase, stateMachine.actorData.ChaseTime);
            }

            // 被绕后愣神
            Vector2 targetPos = target.transform.position;
            float dirToPlayer = Mathf.Sign(targetPos.x - stateMachine.transform.position.x);
            bool isPlayerBehind = dirToPlayer != (float)stateMachine.actor.currFacing;

            if (isPlayerBehind && !isHesitating)
            {
                EnterHesitatingAnimation();
                stateMachine.StartTimer(EnemyData.Action.Hesitate, stateMachine.actorData.HesitateTime);
            }

            if (isHesitating = stateMachine.IsRunning(EnemyData.Action.Hesitate))
            {
                return;
            }
            ExitHesitatingAnimation();

            // 执行追击
            stateMachine.actor.Chase(targetPos);

            // 攻击检测
            if (stateMachine.detector.CanAttack)
            {
                stateMachine.SwitchState<AttackState>();
                return;
            }
        }

        public override void Exit()
        {
            base.Exit();
            stateMachine.animator.SetBool(stateMachine.animator.IsMoving, false);
            // 取消
            stateMachine.actor.StopChase();
            attackChecker.framCheck = false;    // 感官关闭
        }
    }
}