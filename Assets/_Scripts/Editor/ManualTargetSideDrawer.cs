using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ManualTargetSide))]
public class ManualTargetSideDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (IsUnderOtherEffects(property))
        {
            return;
        }

        EditorGUI.BeginProperty(position, label, property);
        ManualTargetSide side = (ManualTargetSide)property.enumValueIndex;
        ManualTargetSide selected = (ManualTargetSide)EditorGUI.EnumPopup(position, label, side);
        if (selected != side)
        {
            property.enumValueIndex = (int)selected;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (IsUnderOtherEffects(property))
        {
            return -EditorGUIUtility.standardVerticalSpacing;
        }

        return EditorGUIUtility.singleLineHeight;
    }

    //Other effects choose a target mode. The manual side only applies to the card's manual effect.
    private static bool IsUnderOtherEffects(SerializedProperty property)
    {
        return property.propertyPath.Contains("OtherEffects");
    }
}
