using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView : MonoBehaviour
{
    public OverworldBehavior overworldBehavior;
    [Header("View Settings")]
    public float viewRadius = 5f;
    [Range(0, 360)]
    public float viewAngle = 90f;
    public int rayCount = 100;
    public LayerMask obstacleMask;

    private Vector3 lastMoveDirection = Vector3.right;
    private Vector3 lastPosition;

    private Mesh mesh;
    private Vector3 origin;
    private float startingAngle;


    void Start()
    {
        overworldBehavior = GetComponentInParent<OverworldBehavior>();
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        var meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.material.color = new Color(1, 0, 0, 0.3f); // semi-transparent red

        // Set sorting layer and order
        meshRenderer.sortingLayerName = "Above";
        meshRenderer.sortingOrder = 10;

        lastPosition = transform.position; // Initialize last position
        overworldBehavior.FOV_Active = false;
    }

    void LateUpdate()
    {
        if (overworldBehavior.FOV_Active){
            Vector3 currentPosition = transform.position;
            Vector3 moveDirection = currentPosition - lastPosition;

            if (moveDirection.magnitude > 0.01f)
            {
                lastMoveDirection = moveDirection.normalized;
            }

            origin = currentPosition;
            startingAngle = GetAngleFromVector(lastMoveDirection) - viewAngle / 2f;
            DrawFieldOfView();

            lastPosition = currentPosition;
        }
    }

    void DrawFieldOfView()
    {
        float angle = startingAngle;
        float angleIncrease = viewAngle / rayCount;

        List<Vector3> vertices = new List<Vector3> { Vector3.zero };
        List<int> triangles = new List<int>();

        for (int i = 0; i <= rayCount; i++)
        {
            Vector3 dir = GetVectorFromAngle(angle);
            Vector3 vertex;

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, viewRadius, obstacleMask);
            if (hit)
                vertex = transform.InverseTransformPoint(hit.point);
            else
                vertex = transform.InverseTransformPoint(origin + dir * viewRadius);

            vertices.Add(vertex);

            if (i > 0)
            {
                triangles.Add(0);
                triangles.Add(i);
                triangles.Add(i + 1);
            }

            angle += angleIncrease;
        }

        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
    }

    public Vector3 GetVectorFromAngle(float angle)
    {
        float rad = angle * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    public float GetAngleFromVector(Vector3 dir)
    {
        dir.Normalize();
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360;
        return angle;
    }
}