using System;
using UnityEngine;

namespace MotionCharacterController.Samples
{
    /// <summary>
    /// 示例玩法层移动与跳跃参数 与马达物理配置 MccConfig 解耦
    /// </summary>
    [Serializable]
    public class SampleMovementConfig
    {
        [Header("地面与转向")]
        [Tooltip("地面目标移动速度")]
        public float moveSpeed = 10f;

        [Tooltip("转向速度")]
        public float rotationSpeed = 10f;

        [Tooltip("地面速度插值锐度")]
        public float stableMovementSharpness = 15f;

        [Header("空中与跳跃")]
        [Tooltip("空中水平加速度")]
        public float airAcceleration = 30f;

        [Tooltip("空中水平速度上限")]
        public float maxAirMoveSpeed = 10f;

        [Tooltip("起跳向上速度")]
        public float jumpSpeed = 10f;

        [Tooltip("重力加速度")]
        public float gravity = -30f;

        [Tooltip("空中阻力")]
        public float airDrag = 0f;
    }
}
