
using UnityEngine;

public class PlayerStun : MonoBehaviour
{
    [Header("References")] // Header for the field containing the camera being used.
    public Camera playerCamera; // Player camera field, adjustable in case there are more players in the future.

    [Header("Stun Settings")] // Header for the fields that control the stun attributes.
    public float stunRange = 2f; // Max range of the player’s stun raycast.
    public float stunDuration = 3f; // Number of seconds the zombie stays stunned
    public float stunCooldown = 5f; // Min seconds between successful stuns.

    private float cooldownTimer; // Time remaining until another stun can be used.

    // Handles the stun cooldown and left-click input.
    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime; // Reduce stun cooldown by the elapsed frame time.
        }

        if (Input.GetMouseButtonDown(0) && cooldownTimer <= 0f) // Upon left click, Zap'em
        {
            TryStun(); // Try to Zap'em.
        }
    }

    // Raycast ahead to stun a nearby zombie.
    void TryStun()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward); // Create a raycast beginning at the camera and pointing forward.

        RaycastHit hit; // Variable to store info from what the raycast hits

        if (Physics.Raycast(ray, out hit, stunRange, ~0, QueryTriggerInteraction.Collide))
        {
            ZombieController zombie = hit.collider.GetComponentInParent<ZombieController>(); // Find the zombie controller on the ray-hit collider’s parent and store it

            if (zombie != null) // Checks if the raycast hit a zombie and if so, attempts to stun it.
            {
                zombie.Stun(stunDuration);
                cooldownTimer = stunCooldown;
            }
        }
    }
}

