using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Customer.EvaluationRequirement))]
public class EvaluationRequirementDrawer : PropertyDrawer
{
    private const float Spacing = 2f;

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 3f +
               Spacing * 2f;
    }

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty part =
            property.FindPropertyRelative("CheckablePart");

        SerializedProperty checkType =
            property.FindPropertyRelative("CheckType");

        SerializedProperty itemId =
            property.FindPropertyRelative("NeededPartID");

        SerializedProperty color =
            property.FindPropertyRelative("NeededColor");

        float lineHeight = EditorGUIUtility.singleLineHeight;

        Rect row = new Rect(
            position.x,
            position.y,
            position.width,
            lineHeight);

        EditorGUI.PropertyField(
            row,
            part,
            new GUIContent("Part"));

        row.y += lineHeight + Spacing;

        EditorGUI.PropertyField(
            row,
            checkType,
            new GUIContent("Check Type"));

        row.y += lineHeight + Spacing;

        if (checkType.enumValueIndex ==
            (int)Customer.RequirementType.ItemId)
        {
            EditorGUI.PropertyField(
                row,
                itemId,
                new GUIContent("Required Item ID"));
        }
        else
        {
            EditorGUI.PropertyField(
                row,
                color,
                new GUIContent("Required Color"));
        }

        EditorGUI.EndProperty();
    }
}