// [暂时废除]
// using UnityEngine;
// using RPG2D.Core.InputHandler;

// namespace RPG2D.Core.Checker
// {
//     /// <summary>
//     /// 角色移动检测，反映的是物理现实，而非检测输入
//     /// </summary>
//     public class MoveChecker : BaseChecker
//     {
//         [HideInInspector]
//         public bool isMove
//         {
//             get => IsConditionMet;
//             set => IsConditionMet = value;
//         }

//         [Tooltip("移动检测阈值")]
//         [SerializeField] private float moveThreshold = 0.1f;

//         public override void Check()
//         {
//             InputData inputData = PlayerInputHandler.Instance.inputData;
//             isMove = inputData.Move.sqrMagnitude > moveThreshold * moveThreshold;
//         }
//     }
// }