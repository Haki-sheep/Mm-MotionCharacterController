using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MotionCharacterController.Editor
{
    /// <summary>
    /// MCC 枚举中文标签与只读绘制器
    /// </summary>
    [CustomPropertyDrawer(typeof(RigidbodyInteractionType))]
    [CustomPropertyDrawer(typeof(StepHandlingMethod))]
    [CustomPropertyDrawer(typeof(MovementSweepState))]
    public class MmAttribute_EnumLabelDrawer : PropertyDrawer
    {
        private static readonly Dictionary<Type, GUIContent[]> enumLabelCacheDict = new Dictionary<Type, GUIContent[]>();
        private static readonly Dictionary<Type, bool> enumReadOnlyCacheDict = new Dictionary<Type, bool>();

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Enum)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            var FieldType = fieldInfo != null ? fieldInfo.FieldType : null;
            if (FieldType == null || !FieldType.IsEnum)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            GUIContent[] OptionLabelList = GetEnumLabels(FieldType, property.enumDisplayNames);
            bool isReadOnly = IsEnumReadOnly(FieldType);

            using (new EditorGUI.DisabledScope(isReadOnly))
            {
                EditorGUI.BeginProperty(position, label, property);
                int currentIndex = property.enumValueIndex;
                int nextIndex = EditorGUI.Popup(position, label, currentIndex, OptionLabelList);
                if (nextIndex != currentIndex)
                {
                    property.enumValueIndex = nextIndex;
                }

                EditorGUI.EndProperty();
            }
        }

        private static GUIContent[] GetEnumLabels(Type enumType, string[] fallbackNameList)
        {
            if (enumLabelCacheDict.TryGetValue(enumType, out GUIContent[] CachedList))
            {
                return CachedList;
            }

            string[] EnumNameList = Enum.GetNames(enumType);
            var ResultList = new GUIContent[EnumNameList.Length];
            for (int i = 0; i < EnumNameList.Length; i++)
            {
                FieldInfo MemberField = enumType.GetField(EnumNameList[i], BindingFlags.Public | BindingFlags.Static);
                MmAttribute_LabelText LabelAttr = MemberField != null
                    ? MemberField.GetCustomAttribute<MmAttribute_LabelText>()
                    : null;
                string displayText = LabelAttr != null
                    ? LabelAttr.Text
                    : (i < fallbackNameList.Length ? fallbackNameList[i] : EnumNameList[i]);
                ResultList[i] = new GUIContent(displayText);
            }

            enumLabelCacheDict[enumType] = ResultList;
            return ResultList;
        }

        private static bool IsEnumReadOnly(Type enumType)
        {
            if (enumReadOnlyCacheDict.TryGetValue(enumType, out bool cached))
            {
                return cached;
            }

            bool isReadOnly = enumType.GetCustomAttribute<MmAttribute_ReadOnly>() != null;
            enumReadOnlyCacheDict[enumType] = isReadOnly;
            return isReadOnly;
        }
    }
}
