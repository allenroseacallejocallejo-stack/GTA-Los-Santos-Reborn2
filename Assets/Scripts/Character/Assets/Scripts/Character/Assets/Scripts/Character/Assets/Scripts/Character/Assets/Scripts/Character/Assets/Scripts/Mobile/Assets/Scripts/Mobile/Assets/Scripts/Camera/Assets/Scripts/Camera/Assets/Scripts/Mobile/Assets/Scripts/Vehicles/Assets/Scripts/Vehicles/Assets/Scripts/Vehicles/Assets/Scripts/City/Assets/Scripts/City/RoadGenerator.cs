
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    public int blocksX = 8;
    public int blocksZ = 8;

    public float blockSize = 40f;
    public float roadWidth = 12f;
    public float roadThickness = 0.2f;

    public Material roadMaterial;

    void Start()
    {
        GenerateRoads();
    }

    public void GenerateRoads()
    {
        float spacing = blockSize + roadWidth;

        // Roads running along the X direction
        for (int z = 0; z <= blocksZ; z++)
        {
            CreateRoad(
                new Vector3(
                    (blocksX - 1) * spacing / 2f,
                    0f,
                    z * spacing - roadWidth / 2f
                ),
                new Vector3(
                    blocksX * spacing,
                    roadThickness,
                    roadWidth
                )
            );
        }

        // Roads running along the Z direction
        for (int x = 0; x <= blocksX; x++)
        {
            CreateRoad(
                new Vector3(
                    x * spacing - roadWidth / 2f,
                    0f,
                    (blocksZ - 1) * spacing / 2f
                ),
                new Vector3(
                    roadWidth,
                    roadThickness,
                    blocksZ * spacing
                )
            );
        }
    }

    void CreateRoad(Vector3 position, Vector3 scale)
    {
        GameObject road = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        road.name = "City Road";
        road.transform.SetParent(transform);
        road.transform.position = position;
        road.transform.localScale = scale;

        if (roadMaterial != null)
        {
            road.GetComponent<Renderer>().material =
                roadMaterial;
        }
    }
}
