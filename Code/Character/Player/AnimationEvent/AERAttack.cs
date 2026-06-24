using RPG2D.Core.AnimationEvent;
namespace RPG2D.Character.Player
{
    /// <summary>
    /// 继承自AnimationEventReceiver的特化接收器
    /// </summary>
    /// <remarks>
    /// 为方便Unity视口上显示，这里简短命名
    /// </remarks>
    public class AERAttack : AnimationEventReceiver
    {
        // 攻击判定
        public void AttackJudge() => target.OnAnimationEvent(AEType.AttackJudge);
        // 攻击偏移
        public void AttackOffset() => target.OnAnimationEvent(AEType.AttackOffset);
        // 攻击状态解锁
        public void AttackUnlocked() => target.OnAnimationEvent(AEType.AttackUnlocked);
        // 攻击状态结束
        public void AttackEnd() => target.OnAnimationEvent(AEType.AttackEnd);
        // 刹车
        public void Brake() => target.OnAnimationEvent(AEType.Brake);
    }
}