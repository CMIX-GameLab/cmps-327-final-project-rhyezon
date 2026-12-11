
using UnityEngine;

public class ZombieCatch : MonoBehaviour
{
    [Header("References")] // Header for fields holding player/zombie refs.
    public Transform player; // Reference to the player used for distance checks (Player Transform).
    public ZombieController zombieController; // Zombie behavior reference.
    public CureGameManager gameManager; // Reference to the script tracking cure progress and win/loss.

    [Header("Catch Settings")] // Header for fields adjusting the feel of how the zombie catches the player.
    public float catchDistance = 0.9f; // Horizontal distance at which the zombie catches the player.
    public float maximumHeightDifference = 1.5f; // Maximum vertical separation allowed for a catch. I haven't implementing jumping yet, but standing on a tall cabinet shouldn't let a zombie catch you.

    // Check whether a nearby zombie catches the player.
    void Update()
    {
        if (player == null || zombieController == null ||
            gameManager == null)
        {
            return;
        }

        if (gameManager.gameWon || gameManager.gameLost)
        {
            return;
        }

        if (zombieController.currentState ==
            ZombieController.ZombieState.Stunned)
        {
            return;
        }

        Vector3 difference = player.position - transform.position; // Find the distance and direction to the player.

        if (Mathf.Abs(difference.y) > maximumHeightDifference)
        {
            return;
        }

        difference.y = 0f; // Ignore the height difference.

        if (difference.magnitude <= catchDistance) // Infect the player if the zombie is close enough.
        {
            gameManager.LoseGame(); // Notify the game manager that this zombie caught the player. The player is dead. The player is gone. RIP the player.
        }
    }
}
