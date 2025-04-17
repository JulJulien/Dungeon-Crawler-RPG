using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(OverworldBehavior))]
public class OverworldBehaviorEditor : Editor
{
    private OverworldState selectedState;
    private bool showStateDeclarations = false;

    public override void OnInspectorGUI()
    {
        // Get the target script
        OverworldBehavior behavior = (OverworldBehavior)target;

        // Add State Controls at the top
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("State Controls", EditorStyles.boldLabel);
        selectedState = (OverworldState)EditorGUILayout.EnumPopup("Select State", selectedState);
        
        if (GUILayout.Button("Apply State Change"))
        {
            behavior.SetOverworldState(selectedState);
        }

        // Add a separator
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        EditorGUILayout.Space();

        // Create collapsible section for state declarations
        showStateDeclarations = EditorGUILayout.Foldout(showStateDeclarations, "State Declarations", true);
        if (showStateDeclarations)
        {
            EditorGUI.indentLevel++;
            SerializedProperty controlledProp = serializedObject.FindProperty("CONTROLLED");
            SerializedProperty followProp = serializedObject.FindProperty("FOLLOW");
            SerializedProperty patrolProp = serializedObject.FindProperty("PATROL");
            SerializedProperty idleProp = serializedObject.FindProperty("IDLE");
            SerializedProperty idleHostileProp = serializedObject.FindProperty("IDLEHOSTILE");
            SerializedProperty hostileChaseProp = serializedObject.FindProperty("HOSTILECHASE");
            SerializedProperty dialogueProp = serializedObject.FindProperty("DIALOGUE");
            SerializedProperty deadProp = serializedObject.FindProperty("DEAD");

            EditorGUILayout.PropertyField(controlledProp);
            EditorGUILayout.PropertyField(followProp);
            EditorGUILayout.PropertyField(patrolProp);
            EditorGUILayout.PropertyField(idleProp);
            EditorGUILayout.PropertyField(idleHostileProp);
            EditorGUILayout.PropertyField(hostileChaseProp);
            EditorGUILayout.PropertyField(dialogueProp);
            EditorGUILayout.PropertyField(deadProp);
            EditorGUI.indentLevel--;
        }

        // Draw the rest of the default inspector
        DrawDefaultInspector();
    }
} 