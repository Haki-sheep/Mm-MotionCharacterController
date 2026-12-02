using System;
using UnityEngine;

namespace MotionCharacterController
{
    /// <summary>
    /// 在 Inspector 中以只读方式绘制字段 属性或枚举类型
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Enum)]
    public sealed class MmAttribute_ReadOnly : PropertyAttribute
    {
    }
}
