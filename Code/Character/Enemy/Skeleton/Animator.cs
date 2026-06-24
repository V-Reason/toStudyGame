using RPG2D.Core.AnimatorWrapper;
using RPG2D.Core.Checker;

namespace RPG2D.Character.Enemy.Skeleton
{
    public class Animator : BaseAnimator
    {
        // 对外参数
        //状态值
        public readonly int IsIdle = UnityEngine.Animator.StringToHash("isIdle");
        public readonly int IsMoving = UnityEngine.Animator.StringToHash("isMoving");
        public readonly int React = UnityEngine.Animator.StringToHash("React");
        public readonly int Attack = UnityEngine.Animator.StringToHash("Attack");

        public override void OnUpdate(CheckData checkData)
        {
            EnemyCheckData _checkData = checkData as EnemyCheckData;
        }
    }
}