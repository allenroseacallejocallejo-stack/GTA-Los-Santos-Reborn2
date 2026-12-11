
using UnityEngine;

public class StreetEnvironment : MonoBehaviour
{
    public int blocksX = 8;
    public int blocksZ = 8;
    public float blockSize = 40f;
    public float roadWidth = 12f;

    public Material sidewalkMaterial;
    public Material lampMaterial;

    void Start()
    {
        GenerateEnvironment();
    }

    public void GenerateEnvironment()
    {
        float spacing = blockSize + roadWidth;

        for (int x = 0; x < blocksX; x++)
        {
            for (int z = 0; z < blocksZ; z++)
            {
                Vector3 center = new Vector3(
                    x * spacing,
                    0f,
                    z * spacing
                );

                CreateSidewalks(center);
                CreateStreetLight(center + new Vector3(0f, 0f, 18f));
            }
        }
    }

    void CreateSidewalks(Vector3 center)
    {
        CreateCube(
            "North Sidewalk",
            center + new Vector3(0f, 0.15f, blockSize / 2f + 2f),
            new Vector3(blockSize, 0.3f, 3f),
            sidewalkMaterial
        );

        CreateCube(
            "South Sidewalk",
            center + new Vector3(0f, 0.15f, -blockSize / 2f - 2f),
            new Vector3(blockSize, 0.3f, 3f),
            sidewalkMaterial
        );
    }

    void CreateStreetLight(Vector3 position)
    {
        GameObject pole = CreateCube(
            "Street Light Pole",
            position + Vector3.up * 3f,
            new Vector3(0.25f, 6f, 0.25f),
            lampMaterial
        );

        CreateCube(
            "Street Light Arm",
            position + new Vector3(0.8f, 5.8f, 0f),
            new Vector3(1.8f, 0.15f, 0.15f),
            lampMaterial
        );

        GameObject bulb = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        bulb.name = "Street Light Bulb";
        bulb.transform.position =
            position + new Vector3(1.5f, 5.6f, 0f);
        bulb.transform.localScale = Vector3.one * 0.4f;

        Light pointLight = bulb.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.range = 12f;
        pointLight.intensity = 2f;

        Destroy(bulb.GetComponent<Collider>());
    }

    GameObject CreateCube(
        string objectName,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        cube.name = objectName;
        cube.transform.SetParent(transform);
        cube.transform.position = position;
        cube.transform.localScale = scale;

        if (material != null)
            cube.GetComponent<Renderer>().material = material;

        return cube;
    }
}
