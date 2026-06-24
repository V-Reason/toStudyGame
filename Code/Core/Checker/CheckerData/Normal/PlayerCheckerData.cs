using UnityEngine;

/// <summary>
/// 用于封装所有Checker的参数，
/// 打包给别的组件作为数据
/// </summary>
namespace RPG2D.Core.Checker
{
    public class PlayerCheckData : CheckData
    {
        public bool IsGrounded { get; set; }
        public bool IsMoving { get; set; }
        public bool TouchedWall { get; set; }
        public Vector2 Velocity { get; set; }
    }
}