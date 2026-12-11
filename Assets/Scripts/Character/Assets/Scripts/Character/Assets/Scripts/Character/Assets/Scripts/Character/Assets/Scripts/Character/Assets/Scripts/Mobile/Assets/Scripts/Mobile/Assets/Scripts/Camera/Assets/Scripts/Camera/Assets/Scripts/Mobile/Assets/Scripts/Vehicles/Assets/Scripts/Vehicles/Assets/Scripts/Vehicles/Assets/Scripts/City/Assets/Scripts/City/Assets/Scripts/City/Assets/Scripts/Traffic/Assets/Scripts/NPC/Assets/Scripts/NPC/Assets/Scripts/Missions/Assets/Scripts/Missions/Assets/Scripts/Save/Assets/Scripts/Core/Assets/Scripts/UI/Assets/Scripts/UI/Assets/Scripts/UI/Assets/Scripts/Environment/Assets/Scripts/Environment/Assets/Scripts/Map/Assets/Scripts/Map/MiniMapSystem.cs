
using UnityEngine;

public class MiniMapSystem : MonoBehaviour
{
    [Header("Minimap Settings")]
    public Transform player;
    public Camera miniMapCamera;

    public float cameraHeight = 50f;
    public bool rotateWithPlayer = true;

    void LateUpdate()
    {
        if (player == null || miniMapCamera == null)
            return;

        Vector3 targetPosition = new Vector3(
            player.position.x,
            player.position.y + cameraHeight,
            player.position.z
        );

        miniMapCamera.transform.position = targetPosition;

        if (rotateWithPlayer)
        {
            miniMapCamera.transform.rotation =
                Quaternion.Euler(
                    90f,
                    player.eulerAngles.y,
                    0f
                );
        }
        else
        {
            miniMapCamera.transform.rotation =
                Quaternion.Euler(90f, 0f, 0f);
        }
    }
}
