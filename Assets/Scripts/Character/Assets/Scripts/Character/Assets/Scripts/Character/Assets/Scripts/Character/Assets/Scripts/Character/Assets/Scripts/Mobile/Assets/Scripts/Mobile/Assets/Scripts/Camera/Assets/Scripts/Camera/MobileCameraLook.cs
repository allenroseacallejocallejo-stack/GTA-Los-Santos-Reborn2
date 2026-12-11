
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileCameraLook : MonoBehaviour,
    IDragHandler, IPointerDownHandler
{
    public Transform cameraPivot;
    public float sensitivity = 0.15f;

    private Vector2 lastPosition;
    private bool dragging;

    public void OnPointerDown(PointerEventData eventData)
    {
        lastPosition = eventData.position;
        dragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!dragging || cameraPivot == null)
            return;

        Vector2 delta = eventData.position - lastPosition;
        lastPosition = eventData.position;

        cameraPivot.Rotate(
            Vector3.up,
            delta.x * sensitivity,
            Space.World
        );

        cameraPivot.Rotate(
            Vector3.right,
            -delta.y * sensitivity,
            Space.Self
        );
    }
}
