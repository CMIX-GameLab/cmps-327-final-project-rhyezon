

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // Makes sure the zombie has a NavMeshAgent component and adds it if not.
public class ZombieAnimation : MonoBehaviour
{
    [Header("References")] // Header for the animator refs fields.
    public Animator zombieAnimator; // Animator on the child zombie model, for visuals only.
    public ZombieController zombieController; // Holds the Zombies behavior reference.

    [Header("Movement")] // Header for movement adjustments fields so that the animation to speed adjustments can look smooth like butter.
    public float movementThreshold = 0.1f; // Minimum NavMeshAgent speed treated as real movement.

    private NavMeshAgent agent; // Used to move the zombie on the NavMesh.
    private bool wasStunned; // Whether zombie was stunned on the previous frame, so trigger fires one time.

    // Get the NavMeshAgent used to move this zombie.
    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); // Get the NavMeshAgent.
    }

    // Set movement animations from the current speed and behavior state.
    void Update()
    {
        if (zombieAnimator == null || zombieController == null)
        {
            return;
        }

        bool isStunned = zombieController.currentState == // Check whether the zombie is stunned.
            ZombieController.ZombieState.Stunned;

        bool isMoving = agent.velocity.magnitude > movementThreshold // Check whether the zombie is moving.
            && !isStunned;

        bool isChasing = zombieController.currentState == // Check if the zombie is chasing a sound.
            ZombieController.ZombieState.TrackSound
            && isMoving;

        if (isStunned && !wasStunned) // Only play the stun animation once.
        {
            zombieAnimator.SetTrigger("Stun"); // Trigger the falling-back animation once when the stun begins.
        }

        zombieAnimator.SetBool("IsMoving", isMoving); // Send the actual movement condition to the Animator.
        zombieAnimator.SetBool("IsChasing", isChasing); // Select the chasing animation when tracking and moving.

        wasStunned = isStunned; // Remember the last stun state.
    }
}

