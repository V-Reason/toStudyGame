using UnityEngine;

namespace RPG2D.Core.Data
{
    [CreateAssetMenu(fileName = "DamageableActorData", menuName = "ActorData/DamageableActorData")]
    public class DamageableActorData : ActorData
    {
        // 不要在基类写枚举
        // public enum Skill
        // {

        // }

        [Header("最大生命值")]
        public float maxHp;

        protected override void Reset()
        {
            base.Reset();
            maxHp = 3f;
        }
    }
}