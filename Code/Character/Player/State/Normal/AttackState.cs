using UnityEngine;
using RPG2D.Utilities;
using RPG2D.Core.AnimationEvent;
using RPG2D.Core.Checker;
using System.Collections.Generic;
using RPG2D.Core.Combat;

namespace RPG2D.Character.Player
{
    public class AttackState : PlayerState
    {
        // 内部参数
        private Counter comboCounter;   // 连击索引
        private bool isLocked;          // 状态锁定
        private bool continueCombo;
        private int comboIndex => comboCounter.currentCount - 1; // 方便取索引

        private AttackRangeChecker attackRangeChecker;
        private readonly HashSet<IDamageable> alreadyHitTargets = new();  // 登记已命中的目标，防止多次判定

        public AttackState(StateMachine stateMachine) : base(stateMachine)
        {
            // 初始化comboCounter
            comboCounter = new Counter();
            comboCounter.Start(stateMachine.actorData.attackComboCount, 1, 0);
        }

        public override void Enter()
        {
            base.Enter();
            // combo计数
            if (stateMachine.IsTimeUp(PlayerData.Action.Window_Attack))
                comboCounter.Reset();
            comboCounter.Increment(true);
            // 逻辑执行
            isLocked = true;
            continueCombo = false;
            attackRangeChecker = stateMachine.detector.GetChecker<AttackRangeChecker>();
            alreadyHitTargets.Clear();
            // stateMachine.actor.Attack(comboIndex);
            // 动画设置
            stateMachine.animator.SetTrigger(stateMachine.animator.Attack);
            stateMachine.animator.SetBool(stateMachine.animator.IsAttacking, true);
            stateMachine.animator.SetInteger(stateMachine.animator.ComboIndex, comboIndex);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            // 状态锁定
            if (isLocked) return;
            // 状态解除，以下允许添加打断逻辑
            // 预输入
            if (stateMachine.controller.inputData.Attack)
                continueCombo = true;
            // 状态保护，防止动画被打断导致的AttackLock/AttackEnd未触发，而卡死状态
            AnimatorStateInfo stateInfo = stateMachine.animator.GetCurrentAnimatorStateInfo();
            if (stateInfo.tagHash != stateMachine.animator.AttackTag) // 需要在动画状态中设置tag
            {
                // 强制退出
                stateMachine.SwitchState<IdleState>();
                return;
            }
        }

        public override void Exit()
        {
            base.Exit();
            // 连击窗口启动
            stateMachine.StartTimer(
                PlayerData.Action.Window_Attack,
                stateMachine.actorData.combos[comboIndex].window
                );
            // 动画设置
            stateMachine.animator.SetBool(stateMachine.animator.IsAttacking, false);
        }

        /// <summary>
        /// 动画事件回调函数
        /// </summary>
        /// <remarks>
        /// 需要经过状态机StateMachine转发
        /// </remarks>
        public override void OnAnimationEvent(AEType eventType)
        {
            base.OnAnimationEvent(eventType);
            // 分拣器
            switch (eventType)
            {
                // 攻击
                case AEType.AttackJudge:
                    stateMachine.actor.Attack(comboIndex, attackRangeChecker, alreadyHitTargets);
                    break;

                // 攻击位移
                case AEType.AttackOffset:
                    Vector2 impulse = new Vector2(stateMachine.actorData.combos[comboIndex].impulseX, 0);
                    stateMachine.actor.AttackOffset(impulse);
                    break;

                // 状态锁定解除
                case AEType.AttackUnlocked:
                    isLocked = false;
                    break;

                // 刹车
                case AEType.Brake:
                    stateMachine.actor.ApplyVelocity(new Vector2(0, 0));
                    break;

                // 攻击结束
                case AEType.AttackEnd:
                    if (continueCombo)
                        stateMachine.SwitchState<AttackState>();
                    else
                        stateMachine.SwitchState<IdleState>();
                    return;
                //break;

                default:
                    break;
            }
        }
    }
}