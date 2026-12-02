using System;
using UnityEngine;

namespace MotionCharacterController
{
    /// <summary>
    /// 自定义字段 属性或枚举项在 Inspector 中的显示文本
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class MmAttribute_LabelText : PropertyAttribute
    {
        public string Text { get; }

        public MmAttribute_LabelText(string text)
        {
            Text = text;
        }
    }
}
