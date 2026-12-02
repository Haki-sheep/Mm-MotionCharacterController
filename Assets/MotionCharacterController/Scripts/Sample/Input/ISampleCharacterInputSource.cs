using UnityEngine;

namespace MotionCharacterController.Samples
{
    /// <summary>
    /// 角色输入采样源接口 由上层控制器独立持有
    /// </summary>
    public interface ISampleCharacterInputSource
    {
        /// <summary>
        /// 采样当前帧输入
        /// </summary>
        /// <param name="characterCamera">参考相机</param>
        /// <param name="characterUp">角色上方向</param>
        /// <returns>输入快照</returns>
        SampleCharacterInput SampleInput(ExampleMCharacterCamera characterCamera, Vector3 characterUp);
    }
}
