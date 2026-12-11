
using UnityEngine;

public class CheckpointSystem : MonoBehaviour
{
    public Transform player;
    private Vector3 checkpointPosition;

    private void Start()
    {
        if (player != null)
            checkpointPosition = player.position;
    }

    public void SetCheckpoint()
    {
        if (player == null) return;

        checkpointPosition = player.position;
        Debug.Log("Checkpoint saved!");
    }

    public void ReturnToCheckpoint()
    {
        if (player == null) return;

        player.position = checkpointPosition;
        Debug.Log("Returned to checkpoint!");
    }
}
