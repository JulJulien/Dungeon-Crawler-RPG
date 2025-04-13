using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewViewSettings", menuName = "Field of View/View Settings")]
public class FieldOfViewSettings : ScriptableObject
{
    [System.Serializable]
    public class ViewConfig
    {
        public float length;
        public float angle;
    }

    [Header("View Settings")]
    public ViewConfig shortView = new ViewConfig { length = 5f, angle = 45f };
    public ViewConfig standardView = new ViewConfig { length = 10f, angle = 90f };
    public ViewConfig longView = new ViewConfig { length = 15f, angle = 120f };
    public ViewConfig farView = new ViewConfig { length = 20f, angle = 180f };
    public ViewConfig fullCircleView = new ViewConfig { length = 20f, angle = 360f };
} 