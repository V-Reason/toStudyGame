using RPG2D.Core.AnimatorWrapper;
using RPG2D.Core.Checker;

namespace RPG2D.Character.Player
{
    public class Animator : BaseAnimator
    {
        // 对外参数
        //状态值
        public readonly int IsIdle = UnityEngine.Animator.StringToHash("isIdle");
        public readonly int IsMoving = UnityEngine.Animator.StringToHash("isMoving");

        public readonly int YVelocity = UnityEngine.Animator.StringToHash("yVelocity");
        public readonly int XVelocity = UnityEngine.Animator.StringToHash("xVelocity");

        public readonly int IsGrounded = UnityEngine.Animator.StringToHash("isGrounded");

        public readonly int Dash = UnityEngine.Animator.StringToHash("Dash");
        public readonly int IsDashing = UnityEngine.Animator.StringToHash("isDashing");

        public readonly int Attack = UnityEngine.Animator.StringToHash("Attack");
        public readonly int IsAttacking = UnityEngine.Animator.StringToHash("isAttacking");
        public readonly int ComboIndex = UnityEngine.Animator.StringToHash("comboIndex");

        public readonly int IsWall = UnityEngine.Animator.StringToHash("isWall");
        public readonly int WallDir = UnityEngine.Animator.StringToHash("wallDir");

        //Tag
        public readonly int AttackTag = UnityEngine.Animator.StringToHash("Attack");


        public override void OnUpdate(CheckData checkData)
        {
            PlayerCheckData _checkData = checkData as PlayerCheckData;
            SetBool(IsGrounded, _checkData.IsGrounded);
            SetFloat(XVelocity, _checkData.Velocity.x);
            SetFloat(YVelocity, _checkData.Velocity.y);
        }
    }
}