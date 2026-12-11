
using UnityEngine;

[RequireComponent(typeof(CharacterController))] // Adds a CharacterController if there isn't one already to the game object this script is attached to.
public class PlayerController : MonoBehaviour
{
    [Header("Movement")] // Header for movement fields.
    public float walkSpeed = 3.5f; // Normal player movement speed.
    public float runSpeed = 6f; // Player speed while Shift is being held.
    public float crouchSpeed = 1.5f; // Player speed while crouched.
    public float gravity = -9.81f; // Downward acceleration applied to the character. "Gravity" By Holding Absence remains a banger.

    [Header("Mouse Look")] // Header for camera sensitivity adjustments.
    public Transform playerCamera; // Self explanatory field.
    public float mouseSensitivity = 2f; // How strongly mouse movement changes the camera angle.

    [Header("Crouching")] // Header for fields to adjust how crouching feels.
    public float standingHeight = 1.8f; // CharacterController height when upright.
    public float crouchingHeight = 1f; // CharacterController height when crouched.
    public float standingCameraHeight = 1.6f; // Camera height while standing.
    public float crouchingCameraHeight = 0.8f; // Camera height while crouched.

    [Header("Noise Radii")] // Header for fields to make adjustments to the sound detection radii.
    public float crouchNoise = 1f; // Maximum hearing radius while crouch-moving.
    public float walkNoise = 3f; // Maximum hearing radius while walking.
    public float runNoise = 5f; // Maximum hearing radius while running.

    public float CurrentNoiseRadius { get; private set; } // How far away zombies can hear the player.

    private CharacterController controller; // Player movement component.
    private float verticalVelocity; // Current falling speed.
    private float cameraRotation; // Up/down camera angle rotation.
    private bool isCrouching; // Bool variable for holding whether the player is crouching or not.

    // Sets up the character controller and locks the mouse.
    void Start()
    {
        controller = GetComponent<CharacterController>(); // Gets the CharacterController.

        Cursor.lockState = CursorLockMode.Locked; // Locks the mouse to the game.
        Cursor.visible = false; // Hides the mouse cursor.
    }

    // Handle the player camera and movement each frame.
    void Update()
    {
        HandleMouseLook(); // Update camera and player rotation based on mouse movement.
        HandleMovement(); // Apply movement, gravity, crouch heights, and sound radius.
    }

    // Rotate the player and camera using mouse input.
    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity; // Checks horizontal mouse input.
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity; // Checks vertical mouse input.

        transform.Rotate(Vector3.up * mouseX);

        cameraRotation -= mouseY; // Move the camera up or down.
        cameraRotation = Mathf.Clamp(cameraRotation, -85f, 85f); // Limits how far up or down the player can look.

        playerCamera.localRotation = Quaternion.Euler(cameraRotation, 0f, 0f); // Creates rotation using only the X axis angles.
    }

    // Move, crouch, apply gravity, and set the noise radius.
    void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal"); // Read left/right movement.
        float vertical = Input.GetAxis("Vertical"); // Read forward/back movement.

        Vector3 direction = transform.right * horizontal + transform.forward * vertical; // Points to the right of the player and forward, multiple those by hori and vert input values so we get the direction the player is facing.

        direction = Vector3.ClampMagnitude(direction, 1f); // Prevents moving faster when you're just moving at a diagonal. Your techs won't work here speedrunner.

        isCrouching = Input.GetKey(KeyCode.LeftControl); // Switches bool value depending on whether ctrl is being pressed or not.

        bool isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching; // As long as the player isn't crouching, isRunning will be true if the player is holding shift.

        float speed = walkSpeed;

        if (isCrouching)
        {
            speed = crouchSpeed;
        }
        else if (isRunning)
        {
            speed = runSpeed;
        }

        controller.height = isCrouching ? crouchingHeight : standingHeight; // If the player is crouching, the controller will use crouchingHeight, otherwise just standing.
        controller.center = new Vector3(0f, controller.height / 2f, 0f); // Sets the center of the capsule collision area to half its height, and keeps the bottom of that capsule at the players feet.

        Vector3 cameraPosition = playerCamera.localPosition; // Localposition gives the camera's pos relativie to the parent object. Storing in a variable to change the height by itself.
        cameraPosition.y = isCrouching ? crouchingCameraHeight : standingCameraHeight; // If the player is crouching, the camera will use crouchingHeight, otherwise just standing.
        playerCamera.localPosition = cameraPosition; // Assign the updated pos back to actually move the camera.

        if (controller.isGrounded && verticalVelocity < 0f)  // Checks whether the CharacterController touched the ground during that last movement and if the player is moving downward.
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime; // Multiply gravity bt deltaTime to update falling speed. **NOTE** This may need to be adjusted when I implement jump and the player jumps off an object.

        Vector3 movement = direction * speed; // Calculates horizontal movement using movement speed.
        movement.y = verticalVelocity; // Adds vertical velocity so that gravity is included in the final movement calculations. **NOTE** Also may need to be adjusted for jumping

        controller.Move(movement * Time.deltaTime); // Player movement based on movement speed * time passed since the last frame.

        CurrentNoiseRadius = 0f; // Defaults to silent when the player is not moving.

        if (direction.sqrMagnitude > 0.01f && controller.isGrounded) // Checks if the player is moving and also on the ground before noise is made.
        {
            if (isCrouching)
            {
                CurrentNoiseRadius = crouchNoise; // Enacts the one-meter noise radius while crouch-moving.
            }
            else if (isRunning)
            {
                CurrentNoiseRadius = runNoise; // Enacts the five-meter noise radius while running.
            }
            else
            {
                CurrentNoiseRadius = walkNoise; // Enacts the three-meter noise radius while walking.
            }
        }
    }
}

