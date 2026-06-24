using UnityEngine;
using RPG2D.Core.Data;
using RPG2D.Core.Combat;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 敌人_骷髅怪数据配置文件
    /// </summary>
    [CreateAssetMenu(fileName = "SkeletonData", menuName = "ActorData/EnemyData/Skeleton")]
    public class EnemyData : DamageableActorData
    {
        public enum Action
        {
            Idle,
            Move,
            Hesitate,
            Chase,
        }

        public enum Role
        {
            Patrol,
            Guard,
        }

        // 配置数据
        // 此处可以覆写父类数值
        protected override void Reset()
        {
            base.Reset();
            moveSpeed = 2.0f;
        }

        [Header("行为角色")]
        public Role role = Role.Guard;

        [Header("状态持续时间")]
        public float IdleTime = 2.0f;
        public float MoveTime = 3.0f;
        public float HesitateTime = 0.8f;
        public float ChaseTime = 3.0f;

        [Header("攻击设置")]
        [Tooltip("攻击距离")]
        public float attackRange = 1.5f;
        [Tooltip("攻击数值")]
        public DamageData damageData = new(1f, new(1, 1), Core.Actor.Direction.Middle, true);
    }
}