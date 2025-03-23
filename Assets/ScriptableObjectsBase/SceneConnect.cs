using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scene Connectors SO")]
public class SceneConnect : ScriptableObject
{
    // To use this scriptable object, you need to simply create one in the inspector and drag that single instance into 2 SceneChanger scripts.
    // Those 2 SceneChanger scripts will then be connected to eachother.
    // Last, you need to put the target scene name in both of the SceneChanger scripts.
    public static SceneConnect ActivateConnection {get; set;}
}
