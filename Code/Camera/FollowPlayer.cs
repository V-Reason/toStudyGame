using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace RPG2D.Camera
{
    /// <summary>
    /// 简单的镜头跟随玩家对象的脚本，只用于开发调试
    /// </summary>
    public class FollowPlayer : MonoBehaviour
    {
        [Header("引用")]
        public GameObject FollowWho;

        [Header("偏移量")]
        public float XOffset = 0;
        public float YOffset = 2f;

        void Update()
        {
            Vector3 pos = FollowWho.transform.position;
            transform.position = new Vector3(pos.x + XOffset, pos.y + YOffset, -10f);
        }
    }
}