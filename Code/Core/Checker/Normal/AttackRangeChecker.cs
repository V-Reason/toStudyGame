using UnityEngine;

namespace RPG2D.Core.Checker
{
    public class AttackRangeChecker : MultiCircleChecker
    {
        // 门面模式，对外接口
        [HideInInspector]
        public bool inRange
        {
            get => overlapped;
            protected set => overlapped = value;
        }
    }
}