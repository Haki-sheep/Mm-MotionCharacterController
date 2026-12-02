using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MotionCharacterController.Editor
{
    /// <summary>
    /// MotionCC 自定义检视器 支持 MmAttribute 分组与只读属性展示
    /// </summary>
    [CustomEditor(typeof(MotionCC), true)]
    public class MotionCCEditor : UnityEditor.Editor
    {
        private sealed class InspectorMemberEntry
        {
            public string PropertyName;
            public PropertyInfo ReflectedProperty;
            public string DisplayLabel;
            public bool IsReadOnly;
        }

        private readonly List<string> groupOrderList = new List<string>();
        private readonly Dictionary<string, List<InspectorMemberEntry>> groupedMemberDict = new Dictionary<string, List<InspectorMemberEntry>>();
        private readonly List<InspectorMemberEntry> ungroupedMemberList = new List<InspectorMemberEntry>();

        private void OnEnable()
        {
            RebuildLayoutCache();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawScriptHeader();

            for (int i = 0; i < groupOrderList.Count; i++)
            {
                string groupName = groupOrderList[i];
                List<InspectorMemberEntry> EntryList = groupedMemberDict[groupName];
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.LabelField(groupName, EditorStyles.boldLabel);
                for (int j = 0; j < EntryList.Count; j++)
                {
                    DrawEntry(EntryList[j]);
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(2f);
            }

            for (int i = 0; i < ungroupedMemberList.Count; i++)
            {
                DrawEntry(ungroupedMemberList[i]);
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawScriptHeader()
        {
            SerializedProperty ScriptProperty = serializedObject.FindProperty("m_Script");
            if (ScriptProperty == null)
            {
                return;
            }

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(ScriptProperty);
            }
        }

        private void DrawEntry(InspectorMemberEntry entry)
        {
            if (entry.PropertyName != null)
            {
                SerializedProperty Property = serializedObject.FindProperty(entry.PropertyName);
                if (Property == null)
                {
                    return;
                }

                using (new EditorGUI.DisabledScope(entry.IsReadOnly))
                {
                    GUIContent Label = string.IsNullOrEmpty(entry.DisplayLabel)
                        ? null
                        : new GUIContent(entry.DisplayLabel);
                    if (Label != null)
                    {
                        EditorGUILayout.PropertyField(Property, Label, true);
                    }
                    else
                    {
                        EditorGUILayout.PropertyField(Property, true);
                    }
                }

                return;
            }

            if (entry.ReflectedProperty != null)
            {
                DrawReflectedProperty(entry);
            }
        }

        private void DrawReflectedProperty(InspectorMemberEntry entry)
        {
            object Value = entry.ReflectedProperty.GetValue(target);
            string label = string.IsNullOrEmpty(entry.DisplayLabel)
                ? ObjectNames.NicifyVariableName(entry.ReflectedProperty.Name)
                : entry.DisplayLabel;

            using (new EditorGUI.DisabledScope(entry.IsReadOnly || !entry.ReflectedProperty.CanWrite))
            {
                if (Value is bool boolValue)
                {
                    EditorGUILayout.Toggle(label, boolValue);
                }
                else if (Value is int intValue)
                {
                    EditorGUILayout.IntField(label, intValue);
                }
                else if (Value is float floatValue)
                {
                    EditorGUILayout.FloatField(label, floatValue);
                }
                else if (Value is Vector3 vectorValue)
                {
                    EditorGUILayout.Vector3Field(label, vectorValue);
                }
                else
                {
                    EditorGUILayout.LabelField(label, Value != null ? Value.ToString() : "null");
                }
            }
        }

        private void RebuildLayoutCache()
        {
            groupOrderList.Clear();
            groupedMemberDict.Clear();
            ungroupedMemberList.Clear();

            Type TargetType = target.GetType();
            const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            var TypeChain = new Stack<Type>();
            Type CurrentType = TargetType;
            while (CurrentType != null && CurrentType != typeof(MonoBehaviour))
            {
                TypeChain.Push(CurrentType);
                CurrentType = CurrentType.BaseType;
            }

            while (TypeChain.Count > 0)
            {
                Type InspectType = TypeChain.Pop();
                MemberInfo[] MemberList = InspectType.GetMembers(Flags);
                for (int i = 0; i < MemberList.Length; i++)
                {
                    MemberInfo Member = MemberList[i];
                    if (Member is FieldInfo Field)
                    {
                        if (!IsSerializedField(Field))
                        {
                            continue;
                        }

                        var Entry = new InspectorMemberEntry
                        {
                            PropertyName = Field.Name,
                            DisplayLabel = GetLabelText(Field),
                            IsReadOnly = Field.GetCustomAttribute<MmAttribute_ReadOnly>() != null,
                        };
                        AddEntry(Field.GetCustomAttribute<MmAttribute_BoxGroup>(), Entry);
                    }
                    else if (Member is PropertyInfo Property)
                    {
                        if (Property.GetCustomAttribute<MmAttribute_ShowInInspector>() == null || !Property.CanRead)
                        {
                            continue;
                        }

                        var Entry = new InspectorMemberEntry
                        {
                            ReflectedProperty = Property,
                            DisplayLabel = GetLabelText(Property),
                            IsReadOnly = Property.GetCustomAttribute<MmAttribute_ReadOnly>() != null || !Property.CanWrite,
                        };
                        AddEntry(Property.GetCustomAttribute<MmAttribute_BoxGroup>(), Entry);
                    }
                }
            }
        }

        private void AddEntry(MmAttribute_BoxGroup boxGroup, InspectorMemberEntry entry)
        {
            if (boxGroup == null || string.IsNullOrEmpty(boxGroup.GroupName))
            {
                ungroupedMemberList.Add(entry);
                return;
            }

            if (!groupedMemberDict.TryGetValue(boxGroup.GroupName, out List<InspectorMemberEntry> EntryList))
            {
                EntryList = new List<InspectorMemberEntry>();
                groupedMemberDict[boxGroup.GroupName] = EntryList;
                groupOrderList.Add(boxGroup.GroupName);
            }

            EntryList.Add(entry);
        }

        private static bool IsSerializedField(FieldInfo field)
        {
            if (field.IsStatic || field.IsInitOnly || field.GetCustomAttribute<NonSerializedAttribute>() != null)
            {
                return false;
            }

            if (field.GetCustomAttribute<HideInInspector>() != null)
            {
                return false;
            }

            return field.IsPublic || field.GetCustomAttribute<SerializeField>() != null;
        }

        private static string GetLabelText(MemberInfo member)
        {
            MmAttribute_LabelText LabelAttr = member.GetCustomAttribute<MmAttribute_LabelText>();
            return LabelAttr != null ? LabelAttr.Text : null;
        }
    }
}
