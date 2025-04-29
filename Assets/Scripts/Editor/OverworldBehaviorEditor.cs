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
        
        // Get the current state from the serialized object
        SerializedProperty currentStateProp = serializedObject.FindProperty("currentState");
        EditorGUILayout.PropertyField(currentStateProp, new GUIContent("Current State"));
        
        if (GUILayout.Button("Apply State Change"))
        {
            // Apply the state change and mark the object as dirty
            behavior.SetOverworldState(behavior.currentState);
            EditorUtility.SetDirty(behavior);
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
            SerializedProperty deadProp = serializedObject.FindProperty("DEAD");

            EditorGUILayout.PropertyField(controlledProp);
            EditorGUILayout.PropertyField(followProp);
            EditorGUILayout.PropertyField(patrolProp);
            EditorGUILayout.PropertyField(idleProp);
            EditorGUILayout.PropertyField(idleHostileProp);
            EditorGUILayout.PropertyField(hostileChaseProp);
            EditorGUILayout.PropertyField(deadProp);
            EditorGUI.indentLevel--;
        }

        // Apply any changes made to the serialized object
        serializedObject.ApplyModifiedProperties();

        // Draw the rest of the default inspector
        DrawDefaultInspector();
    }
} 