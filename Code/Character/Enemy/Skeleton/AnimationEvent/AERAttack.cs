using RPG2D.Core.AnimationEvent;
namespace RPG2D.Character.Enemy.Skeleton
{
    public class AERAttack : AnimationEventReceiver
    {
        // 攻击判定
        public void AttackJudge() => target.OnAnimationEvent(AEType.AttackJudge);
        // 攻击结束
        public void AttackEnd() => target.OnAnimationEvent(AEType.AttackEnd);
    }
}