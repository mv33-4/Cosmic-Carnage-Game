using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class FieldVisualizer : MonoBehaviour
{
    [Header("Manual Settings (Overridden if Parent found)")]
    public float radius = 5.0f;
    public Color fieldColor = new Color(0, 1, 0, 0.2f); // Transparent Green
    [Range(0, 1)]public float transparency = 1.0f;
    public int segments = 50;

    private Mesh mesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private HealingScript parentHealerScript;

    void Start()
    {
        fieldColor = new Color(0, 1, 0, transparency);

        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        // Use the Standard "Sprites/Default" shader for transparency support
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));

        // AUTO-SYNC: Try to find the Healer logic on the parent ship
        parentHealerScript = GetComponentInParent<HealingScript>();
    }

    void Update()
    {
        // If we found the parent script, sync the radius automatically
        if (parentHealerScript != null)
        {
            radius = parentHealerScript.healRadius;
        }

        UpdateField();
    }

    void UpdateField()
    {
        meshRenderer.material.color = fieldColor;
        // Ensure the visual is behind the ship (Negative Z relative to camera)
        // Or simpler: Set Order in Layer to -1
        meshRenderer.sortingOrder = -1;

        if (mesh == null) mesh = new Mesh();

        Vector3[] vertices = new Vector3[segments + 1];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero; // Center

        float angleStep = 360f / segments;
        for (int i = 0; i < segments; i++)
        {
            float angle = Mathf.Deg2Rad * (i * angleStep);
            vertices[i + 1] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);

            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = (i + 1) % segments + 1;
        }

        triangles[(segments - 1) * 3 + 2] = 1;

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        meshFilter.mesh = mesh;
    }
}