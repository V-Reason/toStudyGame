using RPG2D.Core.AnimationEvent;
namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 继承自AnimationEventReceiver的特化接收器
    /// </summary>
    /// <remarks>
    /// 为方便Unity视口上显示，这里简短命名
    /// </remarks>
    public class AERReact : AnimationEventReceiver
    {
        // 警觉
        public void ReactEnd() => target.OnAnimationEvent(AEType.ReactEnd);
    }
}