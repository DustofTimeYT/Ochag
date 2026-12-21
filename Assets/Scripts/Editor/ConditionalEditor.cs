using System;
using System.Reflection;
using Game.Utils;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public class ConditionalMonoBehaviourEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI() => ConditionalInspectorUtility.DrawInspector(serializedObject, target);
    }

    [CustomEditor(typeof(ScriptableObject), true)]
    [CanEditMultipleObjects]
    public class ConditionalScriptableObjectEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI() => ConditionalInspectorUtility.DrawInspector(serializedObject, target);
    }

    internal static class ConditionalInspectorUtility
    {
        private const BindingFlags DeclaredFieldFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static void DrawInspector(SerializedObject serializedObj, UnityEngine.Object target)
        {
            serializedObj.Update();

            SerializedProperty iterator = serializedObj.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.propertyPath == "m_Script")
                {
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.PropertyField(iterator, true);
                    EditorGUI.EndDisabledGroup();
                    continue;
                }

                EnableIfAttribute enableIf = FindEnableIfAttribute(target.GetType(), iterator.name);
                bool isEnabled = enableIf == null || EvaluateCondition(serializedObj, enableIf);

                if (!isEnabled && iterator.isArray && iterator.propertyType == SerializedPropertyType.Generic)
                {
                    DrawDisabledArray(iterator);
                }
                else
                {
                    EditorGUI.BeginDisabledGroup(!isEnabled);
                    EditorGUILayout.PropertyField(iterator, true);
                    EditorGUI.EndDisabledGroup();
                }
            }

            serializedObj.ApplyModifiedProperties();
        }

        private static void DrawDisabledArray(SerializedProperty arrayProp)
        {
            EditorGUI.BeginDisabledGroup(true);

            arrayProp.isExpanded = EditorGUILayout.Foldout(
                arrayProp.isExpanded,
                $"{arrayProp.displayName} ({arrayProp.arraySize})",
                true);

            if (arrayProp.isExpanded)
            {
                EditorGUI.indentLevel++;
                for (int i = 0; i < arrayProp.arraySize; i++)
                {
                    EditorGUILayout.PropertyField(arrayProp.GetArrayElementAtIndex(i), true);
                }
                EditorGUI.indentLevel--;
            }

            EditorGUI.EndDisabledGroup();
            EditorGUILayout.Space(EditorGUIUtility.singleLineHeight);
        }


        private static EnableIfAttribute FindEnableIfAttribute(Type type, string fieldName)
        {
            while (type != null && type != typeof(object))
            {
                FieldInfo field = type.GetField(fieldName, DeclaredFieldFlags);
                if (field != null)
                    return field.GetCustomAttribute<EnableIfAttribute>(true);

                if (type.IsGenericType)
                {
                    FieldInfo genericField = type.GetGenericTypeDefinition().GetField(fieldName, DeclaredFieldFlags);
                    if (genericField != null)
                        return genericField.GetCustomAttribute<EnableIfAttribute>(true);
                }

                type = type.BaseType;
            }

            return null;
        }

        private static bool EvaluateCondition(SerializedObject serializedObj, EnableIfAttribute enableIf)
        {
            SerializedProperty conditionProp = serializedObj.FindProperty(enableIf.ConditionFieldName);
            if (conditionProp == null)
                return true;

            int actualValue = conditionProp.propertyType switch
            {
                SerializedPropertyType.Boolean => conditionProp.boolValue ? 1 : 0,
                SerializedPropertyType.Enum => conditionProp.enumValueIndex,
                SerializedPropertyType.Integer => conditionProp.intValue,
                _ => 1
            };

            if (enableIf.ExpectedValues == null)
                return true;

            for (int i = 0; i < enableIf.ExpectedValues.Length; i++)
            {
                if (enableIf.ExpectedValues[i] == actualValue)
                    return true;
            }

            return false;
        }
    }
}
