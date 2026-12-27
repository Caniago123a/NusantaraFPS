using System;
using UnityEngine;

// Lightweight placeholder environment for the first greybox map.
// Replace primitive geometry with original/licensed art during production.
public class PrototypeVillageBuilder : MonoBehaviour
{
    [SerializeField] private int seed = 2406;
    [SerializeField, Min(0)] private int treeCount = 24;
    [SerializeField, Min(0)] private int coverCount = 14;

    private void Start() { Build(); }

    [ContextMenu("Build Prototype Village")]
    public void Build()
    {
        ClearGeneratedGeometry();
        // A local generator avoids changing Unity's global Random state.
        System.Random random = new System.Random(seed);

        CreatePrimitive("Ground", PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f),
            new Vector3(70f, 1f, 70f), new Color(0.32f, 0.42f, 0.24f));
        CreatePrimitive("Main dirt road", PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f),
            new Vector3(8f, 0.08f, 70f), new Color(0.48f, 0.37f, 0.24f));
        CreatePrimitive("Cross road", PrimitiveType.Cube, new Vector3(0f, 0.04f, 0f),
            new Vector3(70f, 0.08f, 7f), new Color(0.48f, 0.37f, 0.24f));

        for (int i = 0; i < 8; i++)
        {
            float z = -27f + i * 7.5f;
            CreateHouse(new Vector3(i % 2 == 0 ? -13f : 13f, 0f, z), i);
        }

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 p = new Vector3(Range(random, -32f, 32f), 0f, Range(random, -32f, 32f));
            if (Mathf.Abs(p.x) < 7f || Mathf.Abs(p.z) < 5f) continue;
            CreatePrimitive("Tree trunk", PrimitiveType.Cylinder,
                p + Vector3.up * 1.3f, new Vector3(0.45f, 1.3f, 0.45f), new Color(0.3f, 0.19f, 0.1f));
            CreatePrimitive("Tree canopy", PrimitiveType.Sphere,
                p + Vector3.up * 3.2f, new Vector3(3f, 3.4f, 3f), new Color(0.12f, 0.34f, 0.16f));
        }

        for (int i = 0; i < coverCount; i++)
        {
            Vector3 p = new Vector3(Range(random, -27f, 27f), 0.8f, Range(random, -27f, 27f));
            if (Mathf.Abs(p.x) < 6f || Mathf.Abs(p.z) < 5f) continue;
            CreatePrimitive("Low cover", PrimitiveType.Cube, p,
                new Vector3(Range(random, 1.5f, 3.5f), 1.6f, 1.2f), new Color(0.36f, 0.31f, 0.23f));
        }

        CreatePrimitive("Objective outpost", PrimitiveType.Cube, new Vector3(0f, 1.5f, 25f),
            new Vector3(9f, 3f, 6f), new Color(0.28f, 0.3f, 0.27f));
    }

    private void ClearGeneratedGeometry()
    {
        // This component owns its children; repeated builds must not duplicate geometry.
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }
    }

    private static float Range(System.Random random, float minInclusive, float maxInclusive)
    {
        return minInclusive + (float)random.NextDouble() * (maxInclusive - minInclusive);
    }

    private void CreateHouse(Vector3 position, int index)
    {
        Color wall = index % 2 == 0 ? new Color(0.72f, 0.62f, 0.43f) : new Color(0.62f, 0.55f, 0.42f);
        CreatePrimitive("Village house", PrimitiveType.Cube, position + Vector3.up,
            new Vector3(7f, 2f, 6f), wall);
        CreatePrimitive("Roof", PrimitiveType.Cube, position + Vector3.up * 2.35f,
            new Vector3(7.8f, 0.55f, 6.8f), new Color(0.28f, 0.16f, 0.1f));
    }

    private GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.SetParent(transform);
        item.transform.position = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
        return item;
    }
}
