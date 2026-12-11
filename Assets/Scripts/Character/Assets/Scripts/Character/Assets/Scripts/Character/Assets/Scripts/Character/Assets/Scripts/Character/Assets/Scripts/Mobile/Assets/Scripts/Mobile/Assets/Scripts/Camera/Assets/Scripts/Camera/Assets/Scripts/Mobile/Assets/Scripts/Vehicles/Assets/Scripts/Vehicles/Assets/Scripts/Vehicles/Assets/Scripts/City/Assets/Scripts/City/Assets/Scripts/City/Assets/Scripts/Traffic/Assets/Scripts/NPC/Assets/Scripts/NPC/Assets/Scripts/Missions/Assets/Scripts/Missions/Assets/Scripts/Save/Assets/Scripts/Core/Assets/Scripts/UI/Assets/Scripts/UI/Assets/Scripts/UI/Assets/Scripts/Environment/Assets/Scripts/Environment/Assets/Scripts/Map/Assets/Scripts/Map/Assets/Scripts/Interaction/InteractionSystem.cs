
using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    public void TryInteract()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("Player camera is missing!");
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionDistance))
        {
            hit.collider.gameObject.SendMessage(
                "Interact",
                SendMessageOptions.DontRequireReceiver
            );

            Debug.Log("Interaction checked: " + hit.collider.name);
        }
    }
}
