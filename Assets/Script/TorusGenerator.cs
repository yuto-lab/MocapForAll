using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TorusGenerator : MonoBehaviour
{
    [Header("Torus Parameters")]
    public int segments = 32;       // ドーナツの外周の分割数
    public int sides = 24;          // チューブ断面の分割数
    public float radius = 1f;       // 外側の半径
    public float tubeRadius = 0.3f; // チューブ（内側）の半径

    void Start()
    {
        GetComponent<MeshFilter>().mesh = GenerateTorus();
    }

    Mesh GenerateTorus()
    {
        Mesh mesh = new Mesh();

        int vertCount = segments * sides;
        Vector3[] vertices = new Vector3[vertCount];
        Vector3[] normals = new Vector3[vertCount];
        Vector2[] uv = new Vector2[vertCount];
        int[] triangles = new int[vertCount * 6];

        for (int seg = 0; seg < segments; seg++)
        {
            float segTheta = 2 * Mathf.PI * seg / segments;
            Quaternion rotY = Quaternion.AngleAxis(Mathf.Rad2Deg * segTheta, Vector3.up);
            Vector3 center = rotY * Vector3.right * radius;

            for (int side = 0; side < sides; side++)
            {
                float sideTheta = 2 * Mathf.PI * side / sides;
                Vector3 normal = rotY * (Quaternion.AngleAxis(Mathf.Rad2Deg * sideTheta, Vector3.forward) * Vector3.up);
                int index = seg * sides + side;

                vertices[index] = center + normal * tubeRadius;
                normals[index] = (vertices[index] - center).normalized;
                uv[index] = new Vector2((float)seg / segments, (float)side / sides);

                int nextSeg = (seg + 1) % segments;
                int nextSide = (side + 1) % sides;

                int a = seg * sides + side;
                int b = nextSeg * sides + side;
                int c = nextSeg * sides + nextSide;
                int d = seg * sides + nextSide;

                int triIndex = (seg * sides + side) * 6;
                triangles[triIndex + 0] = a;
                triangles[triIndex + 1] = b;
                triangles[triIndex + 2] = c;
                triangles[triIndex + 3] = a;
                triangles[triIndex + 4] = c;
                triangles[triIndex + 5] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        return mesh;
    }
}