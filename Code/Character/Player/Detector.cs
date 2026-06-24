using UnityEngine;
using RPG2D.Core.Checker;
using RPG2D.Core.Actor;
using System;

namespace RPG2D.Character.Player
{
    [RequireComponent(typeof(GroundChecker))]
    [RequireComponent(typeof(WallChecker))]
    public class Detector : RPG2D.Core.Detector.BaseDetector<PlayerCheckData>
    {
        private Rigidbody2D rb;

        public bool IsGrounded => GetCondition<GroundChecker>();
        public bool IsMoving => controller.inputData.Move.x != 0;
        public bool TouchedWall => GetCondition<WallChecker>();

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
            rb = GetComponent<StateMachine>().rb;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            UpdateCheckData();
        }

        private void UpdateCheckData()
        {
            checkData.IsGrounded = IsGrounded;
            checkData.IsMoving = IsMoving;
            checkData.TouchedWall = TouchedWall;
            checkData.Velocity = rb.velocity;
        }
    }
}