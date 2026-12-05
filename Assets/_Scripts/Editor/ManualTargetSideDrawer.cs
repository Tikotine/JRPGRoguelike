using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ManualTargetSide))]
public class ManualTargetSideDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (IsChosenByTargetMode(property))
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
        if (IsChosenByTargetMode(property))
        {
            return -EditorGUIUtility.standardVerticalSpacing;
        }

        return EditorGUIUtility.singleLineHeight;
    }

    //A target mode already chooses who gets hit. The manual side only applies to the card's manual effect.
    //Card other effects and enemy moves both sit on a property whose name contains "Effects".
    private static bool IsChosenByTargetMode(SerializedProperty property)
    {
        return property.propertyPath.Contains("Effects");
    }
}
