using Game.Utils;
using UnityEditor;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Отрисовщик атрибута <see cref="EnableIfAttribute"/>: делает неактивные поля и списки серыми,
    /// не изменяя их высоту и не нарушая разметку инспектора.
    /// </summary>
    [CustomPropertyDrawer(typeof(EnableIfAttribute))]
    public class EnableIfDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var enableIf = (EnableIfAttribute)attribute;
            bool isEnabled = EvaluateCondition(property, enableIf);

            EditorGUI.BeginDisabledGroup(!isEnabled);
            EditorGUI.PropertyField(position, property, label, true);
            EditorGUI.EndDisabledGroup();
        }

        private static bool EvaluateCondition(SerializedProperty targetProperty, EnableIfAttribute enableIf)
        {
            SerializedProperty conditionProp = FindSiblingProperty(targetProperty, enableIf.ConditionFieldName);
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

        private static SerializedProperty FindSiblingProperty(SerializedProperty property, string siblingName)
        {
            string path = property.propertyPath;

            int arrayIndex = path.IndexOf(".Array.data[");
            if (arrayIndex >= 0)
            {
                path = path.Substring(0, arrayIndex);
            }

            int lastDotIndex = path.LastIndexOf('.');
            string siblingPath = lastDotIndex >= 0
                ? $"{path.Substring(0, lastDotIndex + 1)}{siblingName}"
                : siblingName;

            return property.serializedObject.FindProperty(siblingPath);
        }
    }
}
