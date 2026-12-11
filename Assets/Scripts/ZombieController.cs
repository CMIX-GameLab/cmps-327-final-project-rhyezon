
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))] // Adds a NavMeshAgent to the game object this script is attached to if it doesn't have one
public class ZombieController : MonoBehaviour
{
    // This lists all the possible states the zombies could be in.
    public enum ZombieState
    {
        Wander,
        TrackSound,
        Investigate,
        Stunned
    }

    [Header("References")] // Header for the player references per usual.
    public Transform player; // Reference to the player Transform we'll use for distance checks.
    public PlayerController playerController; // Reference for the player schmovement.

    [Header("Schmovement")] // Header for the (Sch)movement.
    public float wanderSpeed = 1.5f; // Zombie navigation speed during wandering and investigation. **NOTE** Remember to match this to the animation speed to look more natural (in the inspector).
    public float chaseSpeed = 3.5f; // Zombie navigation speed when following some sound.
    public float wanderRadius = 8f; // Search radius for random wander points on the NavMesh.
    public float wanderPause = 2f; // Short delay used b/w attempts to pick wandering points.

    [Header("Hearing")] // Header for the fields surrounding the timings b/w the zombie hearing the player, losing the players sound, and searching nearby before returnign to wander.
    public float soundUpdateInterval = 0.4f; // Seconds between target position updates while hearing the player.
    public float lostSoundTime = 1.5f; // Time the zombie will keep tracking before investigating after losing sound.
    public float investigationTime = 4f; // Time spent waiting at the last-heard location.

    [Header("Sound Accuracy")] // Header for the fields influencing the accuracy of the zombies hearing
    public float farSoundError = 2f; // Maximum random target offset for sounds heard farther than three meters.
    public float mediumSoundError = 0.75f; // Maximum random target offset for sounds heard between one and three meters.

    [Header("Debug")] // Header to separate the debug field from the soun accuracy field.
    public ZombieState currentState = ZombieState.Wander; // Displays current zombie behavior.

    private NavMeshAgent agent; // This moves the zombie on the NavMesh.

    private Vector3 lastKnownPosition; // Stores the last location where the player was heard.
    private float soundTimer; // Time until the next sound update.
    private float lostSoundTimer; // Time before the zombie loses the sound.
    private float investigationTimer; // Time left to investigate.
    private float wanderTimer; // Time until the next wander point.
    private float stunTimer; // Time left stunned.

    // Set up navigation and check the required refs.
    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); // Gets the NavMeshAgent.

        if (player == null || playerController == null) // Make sure the player references are assigned.
        {
            //Debug.LogError("Zombie is missing player references!", this);
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh) // Skip movement if the zombie is not on the NavMesh.
        {
            enabled = false;
            return;
        }

        agent.speed = wanderSpeed; // Use the wandering speed.
        agent.stoppingDistance = 0.4f;

        wanderTimer = 0f;
    }

    // Update the current behavior state based on whether sound is heard.
    void Update()
    {
        if (!agent.isOnNavMesh) // Skip movement if the zombie is not on the NavMesh.
        {
            return;
        }

        if (currentState == ZombieState.Stunned) // Handles the stun before other behavior states.
        {
            UpdateStun(); // Update stun timer.
            return;
        }

        bool heardPlayer = CanHearPlayer(); // Calls the CanHearPlayer method to check whether the player can be heard and stores that in heardPlayer.

        if (heardPlayer) // Only track sound when it's heard.
        {
            if (currentState != ZombieState.TrackSound) // Switch to tracking if not already chasing.
            {
                currentState = ZombieState.TrackSound; // Start tracking the player's sound.
                agent.isStopped = false; // Allow the zombie to move.
                agent.speed = chaseSpeed; // Use chasing speed.
                agent.stoppingDistance = 0.8f;
                soundTimer = 0f; // Update the sound position immediately.
            }

            lostSoundTimer = lostSoundTime; // Keep tracking while sound is still being heard.
        }

        switch (currentState) // Switch statement to update the current state the zombie is in
        {
            case ZombieState.Wander:
                Wander(); // Handle wandering.
                break;

            case ZombieState.TrackSound:
                TrackSound(heardPlayer); // Handle sound tracking.
                break;

            case ZombieState.Investigate:
                Investigate();
                break;
        }
    }

    // Check if the player is moving within hearing range.
    bool CanHearPlayer()
    {
        float radius = playerController.CurrentNoiseRadius; // Gets the player's current noise radius.

        if (radius <= 0f)
        {
            return false;
        }

        Vector3 difference = player.position - transform.position; // Find the distance and direction to the player.
        difference.y = 0f; // Ignore the height difference.

        return difference.magnitude <= radius;
    }

    // Move to random points with a short pause between them.
    void Wander()
    {
        agent.speed = wanderSpeed; // Use wandering speed.
        agent.stoppingDistance = 0.4f;

        if (agent.pathPending) // Wait for the navigation path to finish calculating.
        {
            return;
        }

        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance)
        {
            wanderTimer -= Time.deltaTime; // Count down before selecting another random point.

            if (wanderTimer <= 0f) // Find another wander point.
            {
                ChooseWanderPosition(); // Choose a new reachable random point.
                wanderTimer = wanderPause;
            }
        }
    }

    // Find a random point on the NavMesh that the zombie can actually reach.
    void ChooseWanderPosition()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomPosition = transform.position + Random.insideUnitSphere * wanderRadius;

            NavMeshHit hit; // Container to store info for where the point is.

            if (NavMesh.SamplePosition(randomPosition, out hit, 2f, NavMesh.AllAreas)) // Searches for the nearest point on the NavMesh within 2 units of randomPosition and runs the block if a point is hit
            {
                NavMeshPath path = new NavMeshPath(); // Create a path object to test whether a destination can be reached.

                if (agent.CalculatePath(hit.position, path) && path.status == NavMeshPathStatus.PathComplete) // Accept only a full, reachable path.
                {
                    agent.SetDestination(hit.position); // Move to said point.

                    return;
                }
            }
        }

        wanderTimer = 0.5f;
    }

    // Follow sounds until the player can no longer be heard.
    void TrackSound(bool heardPlayer)
    {
        if (heardPlayer) // Only track sound when it is heard.
        {
            soundTimer -= Time.deltaTime; // Count down until the next sound updayte.

            if (soundTimer <= 0f) // Update the last heard pos when the timer expires.
            {
                UpdateSoundPosition(); // Set a new estimated NavMesh destination based on noise accuracy.
                soundTimer = soundUpdateInterval; // Update the sound pos immediately.
            }
        }
        else
        {
            lostSoundTimer -= Time.deltaTime; // Count down how long the zombie keeps tracking after no longer hearing sound.

            if (lostSoundTimer <= 0f) // Investigate if the sound is lost too long.
            {
                StartInvestigating(); // Change to investigating to last heard noise location.
            }
        }
    }

    // Estimate where the player is based on sound distance.
    void UpdateSoundPosition()
    {
        Vector3 difference = player.position - transform.position; // Find the distance and direction to the player.
        difference.y = 0f; // Ignore the height difference.

        float distance = difference.magnitude; // Measures the distance to the player.
        float error = 0f; // Defaults to an exact sound location.

        if (distance > 3f)
        {
            error = farSoundError; // Use a less accurate position for further away sounds.
        }
        else if (distance > 1f)
        {
            error = mediumSoundError; // Use a smaller error for closer sounds.
        }

        Vector2 offset = Random.insideUnitCircle * error; // Add randomness to the estimated sound location.

        Vector3 estimatedPosition = player.position + new Vector3(offset.x, 0f, offset.y); // Converts the 2D hearing offset to a 3D pos and adds it to the players position to create an estimated location near the player instead of giving away the players EXACT location.

        NavMeshHit hit; // Container for the NavMesh hit result.

        if (NavMesh.SamplePosition(estimatedPosition, out hit, 2f, NavMesh.AllAreas)) // Searches near the sound pos instead of a random wander point, if a valid pos is found, save it and have the zombie navigate there.
        {
            lastKnownPosition = hit.position; // Remembers the estimated position of the last target heard.
            agent.SetDestination(lastKnownPosition); // Move towards the last heard pos.
        }
    }

    // Go to the last sound pos after losing the player.
    void StartInvestigating()
    {
        currentState = ZombieState.Investigate; // Start investigating.
        investigationTimer = investigationTime; // Start or reset the investigate countdown.

        agent.speed = wanderSpeed; // Use wandering speed.
        agent.stoppingDistance = 0.4f;
        agent.isStopped = false; // Allow the zombie to move.

        agent.SetDestination(lastKnownPosition); // Move toward the last heard pos.
    }

    // Wait at the last heard pos, then resume wandering.
    void Investigate()
    {
        // Travel to the last estimated sound pos.
        if (agent.pathPending) // Wait for the nav path to finish calculation.
        {
            return;
        }

        if (agent.hasPath && agent.remainingDistance > agent.stoppingDistance) // Checking if the NavMeshAgent has a path and if the zombie is still father away than the allowed stopping distance.
        {
            return;
        }

        // Once there, wait briefly before wandering again.
        investigationTimer -= Time.deltaTime; // Count down the wait at the last sound pos.

        if (investigationTimer <= 0f) // Return to wandering when investigation ends.
        {
            currentState = ZombieState.Wander; // Return to the wandering state.
            agent.ResetPath(); // Clear the current nav path.
            wanderTimer = 0f;
        }
    }

    // Stops movement for the requested stun duration.
    public void Stun(float duration)
    {
        if (!agent.isOnNavMesh) // Skip movement if the zombie is not on the NavMesh.
        {
            return;
        }

        currentState = ZombieState.Stunned; // Enter the stunned state.
        stunTimer = duration; // Stores how many seconds the stun should last.

        agent.isStopped = true; // Stop the zombie from moving since it's y'know...stunned.
        agent.ResetPath(); // Clear the current nav path.
    }


    // Count down the stun and return to wandering state.
    void UpdateStun()
    {
        stunTimer -= Time.deltaTime; // Subtract elapsed frame time from the stun time.

        if (stunTimer <= 0f) // Let the zombie move again when stun ends.
        {
            agent.isStopped = false; // Allow the zombie to move.

            currentState = ZombieState.Wander; // Return to wandering state.

            agent.speed = wanderSpeed; // Use the wandering speed.
            agent.stoppingDistance = 0.4f;

            agent.ResetPath(); // Clear the current nav path.
            wanderTimer = 0f;
        }
    }
}


