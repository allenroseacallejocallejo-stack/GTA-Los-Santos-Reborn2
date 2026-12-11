
using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    public GameObject characterPrefab;
    public Transform spawnPoint;

    void Start()
    {
        if (characterPrefab == null)
        {
            Debug.LogError("Character prefab is missing!");
            return;
        }

        Vector3 position = spawnPoint != null
            ? spawnPoint.position
            : Vector3.zero;

        Quaternion rotation = spawnPoint != null
            ? spawnPoint.rotation
            : Quaternion.identity;

        GameObject player = Instantiate(
            characterPrefab,
            position,
            rotation
        );

        player.name = "Allen Gab Thirdy";
    }
}
