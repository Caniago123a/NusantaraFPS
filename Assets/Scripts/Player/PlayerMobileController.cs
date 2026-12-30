using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMobileController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.1f;

    [Header("Look")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float lookSensitivity = 0.12f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float verticalVelocity;
    private float pitch;
    private bool jumpRequested;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;
    }

    private void Update()
    {
        // A CharacterController can be disabled temporarily while its player
        // object is being spawned, reset, or switched. Never call Move then.
        if (controller == null ||
            !controller.enabled ||
            !controller.gameObject.activeInHierarchy)
        {
            return;
        }

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (jumpRequested && controller.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        jumpRequested = false;
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        move = Vector3.ClampMagnitude(move, 1f);
        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if (cameraPivot != null)
        {
            pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        transform.Rotate(Vector3.up, lookInput.x * lookSensitivity, Space.World);
        lookInput = Vector2.zero;
    }

    public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);
    public void SetLookInput(Vector2 delta) => lookInput = delta;
    public void RequestJump() => jumpRequested = true;
}
