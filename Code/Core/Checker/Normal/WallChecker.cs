using UnityEngine;

namespace RPG2D.Core.Checker
{
    public class WallChecker : RayChecker
    {
        // 门面模式，对外接口
        [HideInInspector]
        public Vector2 wallNormal => normal;
        [HideInInspector]
        public bool touchedGrounded => isTouched;
    }
}