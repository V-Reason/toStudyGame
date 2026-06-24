using UnityEngine;
using RPG2D.Core.Checker;
using RPG2D.Core.Actor;
using System;

namespace RPG2D.Character.Enemy.Skeleton
{
    [RequireComponent(typeof(GroundChecker))]
    [RequireComponent(typeof(WallChecker))]
    [RequireComponent(typeof(SightChecker))]
    [RequireComponent(typeof(AttackRangeChecker))]
    public class Detector : RPG2D.Core.Detector.BaseDetector<EnemyCheckData>
    {
        // private Rigidbody2D rb;

        public bool IsCliff => !GetCondition<GroundChecker>();
        public bool IsMoving => controller.inputData.Move.x != 0;
        public bool TouchedWall => GetCondition<WallChecker>();
        public bool SeeTarget => GetCondition<SightChecker>();
        public bool CanAttack => GetCondition<AttackRangeChecker>();

        public Direction wallDir
        {
            get
            {
                if (GetChecker<WallChecker>() is WallChecker wallChecker)
                {
                    float x = wallChecker.wallNormal.x;
                    return Math.Sign(x) switch
                    {
                        1 => Direction.Left,    // 左墙
                        -1 => Direction.Right,  // 右墙
                        _ => Direction.Middle   // 无墙
                    };
                }
                return Direction.Middle;
            }
        }

        protected void Start()
        {
            // rb = GetComponent<StateMachine>().rb;
        }

    }
}