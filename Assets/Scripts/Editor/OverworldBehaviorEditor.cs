using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(OverworldBehavior))]
public class OverworldBehaviorEditor : Editor
{
    private OverworldState selectedState;
    private bool showStateDeclarations = false;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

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

        EditorGUILayout.Space();

        // Draw the rest of the properties excluding the state declarations
        SerializedProperty prop = serializedObject.GetIterator();
        bool enterChildren = true;
        while (prop.NextVisible(enterChildren))
        {
            enterChildren = false;
            // Skip the state declaration properties
            if (prop.name == "CONTROLLED" || prop.name == "FOLLOW" || 
                prop.name == "PATROL" || prop.name == "IDLE" || 
                prop.name == "IDLEHOSTILE" || prop.name == "HOSTILECHASE" || 
                prop.name == "DEAD")
            {
                continue;
            }
            EditorGUILayout.PropertyField(prop);
        }

        serializedObject.ApplyModifiedProperties();
    }
} 