
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string interactionMessage = "You interacted with this object!";

    public void Interact()
    {
        Debug.Log(interactionMessage);
    }
}
