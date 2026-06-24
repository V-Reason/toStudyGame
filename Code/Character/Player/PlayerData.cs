using UnityEngine;
using RPG2D.Core.Data;
using RPG2D.Core.Combat;
using RPG2D.Core.Actor;

namespace RPG2D.Character.Player
{
    [System.Serializable]
    public struct ComboData
    {
        [Tooltip("结束后的连击窗口时间")]
        public float window;
        [Tooltip("水平冲量")]
        public float impulseX;
        [Tooltip("攻击数值")]
        public DamageData damageData;
    }

    /// <summary>
    /// 玩家数据配置文件
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerData", menuName = "ActorData/PlayerData")]
    public class PlayerData : DamageableActorData
    {
        /// <summary>
        /// 技能枚举
        /// </summary>
        /// <remarks>
        /// 分为 冷却型CoolDown 和 窗口型Window，
        /// 冷却型CoolDown：普通的技能冷却计时，使用CoolDown_开头
        /// 窗口型Window：表示技能持续的窗口时间，使用Window_开头
        /// </remarks>
        public enum Action
        {
            CoolDown_Dash,
            Window_Attack,
            Lock_Move,
            Lock_Direction,
        }

        // 配置数据
        [Header("碰撞体大小参数")]
        [Tooltip("站立Vertical")]
        public Vector2 standOffset = new Vector2(0, -0.08f);
        public Vector2 standSize = new Vector2(1, 2);
        public CapsuleDirection2D standCldDirction = CapsuleDirection2D.Vertical;
        [Tooltip("滑铲Horizontal")]
        public Vector2 slideOffset = new Vector2(0, -0.58f);
        public Vector2 slideSize = new Vector2(2, 1);
        public CapsuleDirection2D slideCldDirction = CapsuleDirection2D.Horizontal;

        [Header("突进")]
        public float dashSpeed = 20f;
        public float dashDuration = 0.3f;
        public float dashCooldown = 0.8f;
        [Tooltip("突进时是否无视重力")]
        public bool dashFreezeGravity = true;
        [Tooltip("冲刺惯性")]
        public float dashInertia = 0.1f;
        [Tooltip("冲刺惯性（被打断时）")]
        public float dashInertiaByInterrupted = 0.0f;

        [Header("攻击")]
        [Tooltip("攻击连段配置")]
        public ComboData[] combos =
        {
            new ComboData {window = 0.8f,   impulseX = 0,       damageData = new(1f, new(1,1), Direction.Middle, false)},
            new ComboData {window = 1.6f,   impulseX = 0,       damageData = new(1f, new(1,1), Direction.Middle, false)},
            new ComboData {window = 0,      impulseX = 20.0f,   damageData = new(3f, new(3,3), Direction.Middle, false)},
        };
        [Tooltip("最大连击次数")]
        public int attackComboCount => combos.Length;

        [Header("滑墙")]
        public float wallSlideMaxSpeed = 7.0f;
        [Header("蹬墙跳")]
        public float wallJumpLockMoveDuration = 0.2f;
        public Vector2 wallJumpOffset = new Vector2(8.0f, 0);

        // 此处可以覆写父类数值
        protected override void Reset()
        {
            base.Reset();
            moveSpeed = 5.0f;
            jumpForce = 10.0f;
        }
    }
}