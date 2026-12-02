using UnityEditor;
using UnityEngine;

namespace MotionCharacterController.Editor
{
    /// <summary>
    /// 字段显示名特性绘制器
    /// </summary>
    [CustomPropertyDrawer(typeof(MmAttribute_LabelText))]
    public class MmAttribute_LabelTextDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var LabelAttr = (MmAttribute_LabelText)attribute;
            var CustomLabel = new GUIContent(LabelAttr.Text, label.tooltip);
            return EditorGUI.GetPropertyHeight(property, CustomLabel, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var LabelAttr = (MmAttribute_LabelText)attribute;
            var CustomLabel = new GUIContent(LabelAttr.Text, label.tooltip);
            EditorGUI.PropertyField(position, property, CustomLabel, true);
        }
    }
}
