
using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    [Header("City Settings")]
    public int blocksX = 8;
    public int blocksZ = 8;
    public float blockSize = 40f;
    public float roadWidth = 12f;

    [Header("Building Settings")]
    public int buildingsPerBlock = 4;
    public float minHeight = 8f;
    public float maxHeight = 35f;

    [Header("Materials")]
    public Material roadMaterial;
    public Material buildingMaterial;

    void Start()
    {
        GenerateCity();
    }

    public void GenerateCity()
    {
        for (int x = 0; x < blocksX; x++)
        {
            for (int z = 0; z < blocksZ; z++)
            {
                Vector3 center = new Vector3(
                    x * (blockSize + roadWidth),
                    0f,
                    z * (blockSize + roadWidth)
                );

                CreateBlock(center, x, z);
            }
        }
    }

    void CreateBlock(Vector3 center, int x, int z)
    {
        GameObject block = new GameObject(
            "City Block " + x + "-" + z
        );

        block.transform.position = center;
        block.transform.parent = transform;

        for (int i = 0; i < buildingsPerBlock; i++)
        {
            float px = Random.Range(
                -blockSize / 2f + 5f,
                blockSize / 2f - 5f
            );

            float pz = Random.Range(
                -blockSize / 2f + 5f,
                blockSize / 2f - 5f
            );

            float height = Random.Range(minHeight, maxHeight);

            GameObject building = GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

            building.name = "Building";
            building.transform.parent = block.transform;
            building.transform.localPosition =
                new Vector3(px, height / 2f, pz);

            building.transform.localScale =
                new Vector3(8f, height, 8f);

            if (buildingMaterial != null)
                building.GetComponent<Renderer>().material =
                    buildingMaterial;
        }
    }
}
