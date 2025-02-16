using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Overworld_States_and_Variables : MonoBehaviour
{
    public bool NeedlesIsFriendly;

    void Awake()
    {
        NeedlesIsFriendly = false;
        DontDestroyOnLoad(this.gameObject);
    }
}
