
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // Requires NavMeshAgent whenever this script is attached.

public class ZombieDoorOpener : MonoBehaviour
{

    [Header("Door Detection")] // Gives a nicle lil heading for the inspector fields to go under
    public float detectionDistance = 1.5f; // Distance in for the front-facing door detection ray.
    public float rayHeight = 1f; // Adjustable height size in case I want baby zombies or something

    private NavMeshAgent agent; // NavMeshAgent that moves the zombie
    private ZombieController zombieController; // Reference to this zombie’s behavior controller.

    // Unity calls Start once
    void Start()
    {

        agent = GetComponent<NavMeshAgent>(); // Get the NavMeshAgent attached to this zombie root.

        zombieController = GetComponent<ZombieController>(); // Get the zombie behavior on this same GameObject.
    }

    // Unity Updates every frame
    void Update()
    {

        if (!agent.isOnNavMesh || agent.isStopped) // Only run the block if this condition is true.
        {
            return; // Exit this method early; do not continue!
        }


        if (zombieController != null && zombieController.currentState == ZombieController.ZombieState.Stunned) // Only run the block if this condition is true.
        {
            return; // Exit this method early; do not continue!
        }

        if (agent.desiredVelocity.sqrMagnitude < 0.01f) // Only run the block if this condition is true.
        {
            return; // Exit this method early; do not continue!
        }


        Vector3 direction = agent.desiredVelocity.normalized; // Stores a vector for the current direction of the zombie

        Vector3 origin = transform.position + // Stores a vector representing the start of the raycast

            Vector3.up * rayHeight; // Adjusts the height of the ray based on zombie height

        RaycastHit hit; // Container for info about the raycast hit.


        if (Physics.Raycast(origin, direction, out hit, detectionDistance, ~0, QueryTriggerInteraction.Ignore)) // Controls whether raycasts count triggers.
        {
            LabDoor door = hit.collider.GetComponentInParent<LabDoor>(); // Find the hinged-door script on the hit doors’s parent and stores it in the door variable


            if (door != null)
            {
                door.OpenForZombie(transform); // Tells the door to open and passes the zombies Transform so its position can be tracked.
            }
        }
    }
}

