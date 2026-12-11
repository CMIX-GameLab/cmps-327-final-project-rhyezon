

using UnityEngine;

public class LabDoor : MonoBehaviour
{
    [Header("Door Movement")] // Header for the fields controlling what type of movement will happen when the door is interacted with.
    public float openAngle = 90f; // Y rotation from closed to opened position.
    public float openSpeed = 180f; // Door rotation speed, degrees/s.

    [Header("Automatic Closing")] // Header to control the open/close states of the doors when a zombie walks up to one
    public float closeDelay = 2f; // Seconds before automatically closing after zombie leaves.
    public float clearDistance = 2f; // Distance the zombie must be away from the door for it to close.

    [Header("Door State")] // Header for fields controlling 
    public bool isOpen = false; // Whether the door is currently targeted to open.

    private Quaternion closedRotation; // Local hinge rotation remembered at startup.
    private Quaternion openRotation; // Local hinge rotation in regards to openAngle.

    private Transform lastZombie; // Zombie that most recently triggered an automatic opening, this ensures the door won't close on another zombie moving behind another. Not that it matters, they just phase through anyways, but y'know.
    private float closeTimer; // Remaining time before an auto-opened door closes.
    private bool autoClose; // Variable for if the door is under zombie auto-closing mode.

    // Save the closed and open hinge rotations.
    void Start()
    {
        closedRotation = transform.localRotation; // Stores the door starting rotation so that it knows what pos to close back to.
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f); // Work with rotation relative to the parent, so the door uses the pivot for the hinge.
    }

    // Rotate the door and manage automatic closing.
    void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation; // Calculate the orientation used by this object.

        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, openSpeed * Time.deltaTime); // Makes a smooth rotation to the open/close angle.

        if (autoClose && isOpen) // Checks if the door is open and if it is supposed to close on its own or not.
        {
            if (lastZombie != null && Vector3.Distance(transform.position, lastZombie.position) < clearDistance) // Measures how far apart the two positions are.
            {
                closeTimer = closeDelay; // Restart the auto close timer.
            }
            else
            {
                closeTimer -= Time.deltaTime; // Count down until the door is closed.

                if (closeTimer <= 0f)
                {
                    isOpen = false; // Make the door to close.
                    autoClose = false; // Disable auto closing.
                    lastZombie = null; // Trash the previously tracked zombie.
                }
            }
        }
    }

    // Toggles the door when the player interacts.
    public void ToggleDoor()
    {
        isOpen = !isOpen; // Switch between open and closed.
        autoClose = false; // Disable auto closing.
        lastZombie = null; // Voids the previously tracked zombie.
    }

    // Open the door and keep it open while the zombie is nearby.
    public void OpenForZombie(Transform zombie)
    {
        isOpen = true; // Make the door open.
        autoClose = true; // Enable auto closing.

        lastZombie = zombie; // Remembers which zombie opened the door.
        closeTimer = closeDelay; // Restart the auto close timer.
    }
}
