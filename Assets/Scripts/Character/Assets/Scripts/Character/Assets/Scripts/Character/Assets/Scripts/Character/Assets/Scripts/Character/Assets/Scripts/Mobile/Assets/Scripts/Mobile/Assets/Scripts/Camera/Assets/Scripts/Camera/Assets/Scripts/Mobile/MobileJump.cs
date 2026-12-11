
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobileJump : MonoBehaviour
{
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool jumpRequested;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (controller.isGrounded)
        {
            if (velocity.y < 0)
                velocity.y = -2f;

            if (jumpRequested)
            {
                velocity.y = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }
        }

        jumpRequested = false;
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    public void Jump()
    {
        jumpRequested = true;
    }
}
