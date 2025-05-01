using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FieldOfView : MonoBehaviour
{
    #region Declarations
    public OverworldBehavior overworldBehavior;

    [Header("FOV Enums")]
    public ViewAngle viewAngleEnum = ViewAngle.Standard;
    public ViewLength viewLengthEnum = ViewLength.Standard;
    public ChaseViewAngle chaseViewAngleEnum = ChaseViewAngle.Standard;
    public ChaseViewLength chaseViewLengthEnum = ChaseViewLength.Standard;

    [Header("FOV Values")]
    [ReadOnly] public int rayCount = 100;
    [ReadOnly] public float viewRadius = 5f;
    [ReadOnly] public float viewAngle = 90f;
    [ReadOnly] public float chaseViewRadius = 10f;
    [ReadOnly] public float chaseViewAngle = 90f;

    public LayerMask obstacleMask;
    private Vector3 lastMoveDirection = Vector3.right;
    private Vector3 lastPosition;
    private Mesh mesh;
    private Vector3 origin;
    private float startingAngle;

    public enum ViewAngle {Narrow, Standard, Wide, HalfCircle, FullCircle}
    public enum ViewLength {Short, Standard, Long, Far}
    public enum ChaseViewAngle {Narrow, Standard, Wide, HalfCircle, FullCircle}
    public enum ChaseViewLength {Short, Standard, Long, Far}
    #endregion
    
    public void Patrol_SetFOVValues(ViewAngle viewAngleEnum, ViewLength viewLengthEnum)
    {
        switch (viewAngleEnum)
        {
            case ViewAngle.Narrow:
                viewAngle = 45f;
                break;
            case ViewAngle.Standard:
                viewAngle = 90f;
                break;
            case ViewAngle.Wide:
                viewAngle = 120f;
                break;
            case ViewAngle.HalfCircle:
                viewAngle = 180f;
                break;
            case ViewAngle.FullCircle:
                viewAngle = 360f;
                break;
        }   
        switch (viewLengthEnum) 
        {
            case ViewLength.Short:
                viewRadius = 5f;
                break;
            case ViewLength.Standard:
                viewRadius = 10f;
                break;
            case ViewLength.Long:
                viewRadius = 15f;
                break;
            case ViewLength.Far:
                viewRadius = 20f;
                break;
        }       
    }       

    public void Chase_SetFOVValues(ChaseViewAngle chaseViewAngleEnum, ChaseViewLength chaseViewLengthEnum)
    {
        switch (chaseViewAngleEnum)
        {
            case ChaseViewAngle.Narrow:
                viewAngle = 45f;
                break;
            case ChaseViewAngle.Standard:
                viewAngle = 90f;
                break;
            case ChaseViewAngle.Wide:
                viewAngle = 120f;
                break;  
            case ChaseViewAngle.HalfCircle:
                viewAngle = 180f;
                break;
            case ChaseViewAngle.FullCircle:
                viewAngle = 360f;
                break;
        }
        switch (chaseViewLengthEnum)
        {
            case ChaseViewLength.Short:
                viewRadius = 5f;
                break;
            case ChaseViewLength.Standard:
                viewRadius = 10f;
                break;
            case ChaseViewLength.Long:
                viewRadius = 15f;
                break;
            case ChaseViewLength.Far:
                viewRadius = 20f;
                break;
        }
    }
    

    void Start()
    {
        overworldBehavior = GetComponentInParent<OverworldBehavior>();
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        var meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        
        // Set sorting layer and order
        meshRenderer.sortingLayerName = "Above";
        meshRenderer.sortingOrder = 10;

        lastPosition = transform.position; // Initialize last position
        
        // Initialize FOV based on the current state
        if (overworldBehavior != null)
        {
            if (overworldBehavior.currentState == OverworldState.PATROL)
            {
                Patrol_SetFOVValues(viewAngleEnum, viewLengthEnum);
                overworldBehavior.FOV_Active = true;
                meshRenderer.material.color = new Color(1, 1, 1, 0.02f); // Very transparent white for patrol
            }
            else if (overworldBehavior.currentState == OverworldState.HOSTILECHASE)
            {
                Chase_SetFOVValues(chaseViewAngleEnum, chaseViewLengthEnum);
                overworldBehavior.FOV_Active = true;
                meshRenderer.material.color = new Color(1, 0, 0, 0.1f); // Slightly red for hostile chase
            }
            else
            {
                overworldBehavior.FOV_Active = false;
            }
        }
    }

    public bool SeesPlayer()
    {
        string[] tagsToCheck = { "Player", "PartyMember" };
        Collider2D[] targetsInViewRadius = Physics2D.OverlapCircleAll(transform.position, viewRadius);

        foreach (Collider2D target in targetsInViewRadius)
        {
            foreach (string tag in tagsToCheck)
            {
                if (target.CompareTag(tag))
                {
                    Vector3 directionToTarget = (target.transform.position - transform.position).normalized;
                    float angleToTarget = Vector3.Angle(lastMoveDirection, directionToTarget);

                    if (angleToTarget < viewAngle / 2f)
                    {
                        float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);
                        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, obstacleMask);

                        if (hit.collider == null || hit.collider.gameObject == target.gameObject)
                        {
                            Debug.Log(gameObject.name + " sees " + tag);
                            return true;
                        }
                    }
                }
            }
        }

        Debug.Log(gameObject.name + " does not see any valid tags");
        return false;
    }


    void Update()
    {
        if (overworldBehavior.FOV_Active)
        {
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

    public void UpdateFOVColor(OverworldState state)
    {
        var meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            switch (state)
            {
                case OverworldState.PATROL:
                    meshRenderer.material.color = new Color(1, 1, 1, 0.02f); // Very transparent white
                    break;
                case OverworldState.HOSTILECHASE:
                    meshRenderer.material.color = new Color(1, 0, 0, 0.1f); // Slightly red
                    break;
                default:
                    meshRenderer.material.color = new Color(1, 1, 1, 0f); // Fully transparent
                    break;
            }
        }
    }
}