using System;

namespace MotionCharacterController
{
    /// <summary>
    /// 在 Inspector 中显示非序列化字段或属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class MmAttribute_ShowInInspector : Attribute
    {
    }
}
