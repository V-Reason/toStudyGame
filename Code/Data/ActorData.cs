using UnityEngine;

namespace RPG2D.Core.Data
{
    [CreateAssetMenu(fileName = "ActorData", menuName = "ActorData/ActorData")]
    public class ActorData : ScriptableObject
    {
        // 不要在基类写枚举
        // public enum Skill
        // {

        // }

        [Header("移动")]
        public float moveSpeed;

        [Header("跳跃")]
        public float jumpForce;

        [Header("线性阻力")]
        public float linearDrah;

        protected virtual void Reset()
        {
            moveSpeed = 5.0f;
            jumpForce = 10.0f;
            linearDrah = 1.0f;
        }
    }
}