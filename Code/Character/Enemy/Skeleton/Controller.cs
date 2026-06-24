using UnityEngine;
using RPG2D.Core.Controller;

namespace RPG2D.Character.Enemy.Skeleton
{
    /// <summary>
    /// 敌人角色的虚拟控制器
    /// 本身不读取输入，由具体的State内部写入模拟输入
    /// 最终会转发给Actor进行执行
    /// </summary>
    public class Controller : BaseController<EnemyInputData>
    {
        /// <summary>
        /// 重置所有输入
        /// </summary>
        public void ResetAllInput()
        {
            // inputData = new EnemyInputData(); // GC表现不好
            inputData.Move = Vector2.zero;
        }

        /// <summary>
        /// 设置移动输入
        /// </summary>
        public void SetMoveInput(Vector2 move)
        {
            inputData.Move = move;
        }

        public override void OnUpdate()
        {
        }
    }
}