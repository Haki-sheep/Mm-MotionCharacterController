using UnityEngine;

namespace MotionCharacterController.Samples
{
    /// <summary>
    /// 角色单帧采样输入快照
    /// </summary>
    public struct SampleCharacterInput
    {
        /// <summary>世界空间移动输入向量</summary>
        public Vector3 MoveInput;
        /// <summary>本帧是否按下跳跃</summary>
        public bool JumpDown;
        /// <summary>是否按住下蹲</summary>
        public bool CrouchHeld;
    }
}
