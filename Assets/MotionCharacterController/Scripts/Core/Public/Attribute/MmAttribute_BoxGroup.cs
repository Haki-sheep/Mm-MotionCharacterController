using System;

namespace MotionCharacterController
{
    /// <summary>
    /// 在 Inspector 中把字段或属性归入同一分组框
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class MmAttribute_BoxGroup : Attribute
    {
        public string GroupName { get; }

        public MmAttribute_BoxGroup(string groupName)
        {
            GroupName = groupName;
        }
    }
}
