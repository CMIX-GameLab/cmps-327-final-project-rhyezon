

using UnityEngine;
using UnityEngine.SceneManagement;

public class CureGameManager : MonoBehaviour
{
    [Header("Ingredient Progress")] // Header for the ingredients.
    public bool hasHerbSample; // Tracks whether the herb sample was collected.
    public bool hasStabilizer; // Tracks whether the stabilizer was collected.
    public bool hasCatalyst; // Tracks whether the catalyst was collected.

    [Header("Game State")] // Header for the game state fields
    public bool gameWon; // True after successful cure synthesis.
    public bool gameLost; // True after a zombie catches the player.

    [Header("References")] // Header for the player based references
    public PlayerController playerController; // Player movement
    public PlayerStun playerStun; // Reference to the player stun script, it gets disabled when game ends.
    public PlayerInteraction playerInteraction; // Reference to player interaction, also disabled when the game ends.

    private string message = ""; // Temporary feedback text displayed on the HUD.
    private float messageTimer; // Remaining seconds before temporary feedback disappears.

    // This method counts the collected ingredients.
    public int IngredientCount // Calculated number of unique ingredients currently collected.
    {
        get // Checks if all the ingredient counters have been incremented and when requested, returns the answer
        {
            int count = 0;

            if (hasHerbSample)
            {
                count++; // Count the herb if it was collected.
            }
            if (hasStabilizer)
            {
                count++; // Count the stabilizer if it was collected.
            }
            if (hasCatalyst)
            {
                count++; // Count the catalyst if it was collected.
            }

            return count;
        }
    }

    // Checks whether all three ingredients have been collected.
    public bool HasAllIngredients // True only when the three unique ingredient flags are set.
    {
        get // Checks all three ingredient collection statuses and when requested, returns the answer.
        {
            return hasHerbSample && hasStabilizer && hasCatalyst;
        }
    }

    // Counts down the time for the temp HUD messages.
    void Update()
    {
        if (messageTimer > 0f) // subtracts deltaTime from the timer every update until the timer reaches 0.
        {
            messageTimer -= Time.deltaTime;
        }
    }

    // Record a collected item and update the objective message.
    public void CollectIngredient(CureIngredient.IngredientType type)
    {
        if (gameWon || gameLost) // Check to see if the game is over.
        {
            return;
        }

        switch (type) // Checks what ingredient type the player collected.
        {
            case CureIngredient.IngredientType.HerbSample: // If the collected ingredient is the herb, execute this block of code
                if (hasHerbSample)
                {
                    return;
                }
                hasHerbSample = true;
                ShowMessage("Herb Sample collected!");
                break;

            case CureIngredient.IngredientType.Stabilizer: // If the collected ingredient is the stabilizer, execute this block of code
                if (hasStabilizer) 
                { 
                    return;
                }
                hasStabilizer = true;
                ShowMessage("Stabilizer collected!");
                break;

            case CureIngredient.IngredientType.Catalyst: // If the collected ingredient is the catalyst, execute this block of code
                if (hasCatalyst)
                {
                    return;
                }
                hasCatalyst = true;
                ShowMessage("Catalyst collected!");
                break;
        }

        //Debug.Log("Ingredients collected: " + IngredientCount + "/3"); // Prints a progress message to the Console for testing.

        if (HasAllIngredients)
        {
            ShowMessage("All ingredients found! Mix at the synthesis station!"); // Once all the ingredients are collected, prompts the player to go synthesize the ingredients.
        }
    }

    // Check the ingredients and finish the game if the player attempts to synthesize with all the ingredients.
    public void TrySynthesize()
    {
        if (gameWon || gameLost) // Check if the game is already over.
        {
            return;
        }

        if (!HasAllIngredients) // If the player is missing any ingredients.
        {
            ShowMessage("Missing ingredients! Collected: " + IngredientCount + "/3");
            return;
        }

        gameWon = true; // Change win state to true.
        EndGame(); // Disables controls and camera movement, game is over.

        //Debug.Log("Cure synthesized! Player wins!");
    }

    // End the game when the player gets caught by a zombie.
    public void LoseGame()
    {
        if (gameWon || gameLost) // If the player already won or lost, then they already won or lost, no need to make them lose if a zombie touches them afterwards.
        {
            return;
        }

        gameLost = true; // Change the win state to false.
        EndGame(); // Disables controls and camera movement, game is over.

        //Debug.Log("The player was infected!"); // Log the failure event for troubleshooting.
    }

    // Disable player controls and unlock the cursor.
    void EndGame()
    {
        if (playerController != null)
        {
            playerController.enabled = false; // Disables the playerController.
        }

        if (playerStun != null)
        {
            playerStun.enabled = false; // Truns off the ability to use the stun.
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false; // Stops the player from being able to interact with things, such as the synthesizer since the player will already be looking at it when they win.
        }

        Cursor.lockState = CursorLockMode.None; // Unlock the mouse for the menu.
        Cursor.visible = true; // Reveals the mouse cursor to you *magically*
    }

    // Reload the current scene to restart.
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Display a temporary message on screen.
    public void ShowMessage(string newMessage)
    {
        message = newMessage;
        messageTimer = 3f;
    }

    // Draw the objective HUD and end-game screen.
    void OnGUI()
    {
        if (gameWon || gameLost) // Check if the game is already over.
        {
            float width = 440f;
            float height = 210f;

            Rect windowRect = new Rect((Screen.width - width) / 2f, (Screen.height - height) / 2f, width, height); // Places a rectangle window in the center of the screen, allows this to be adjustable depening on the monitor being used.

            GUI.Box(windowRect, ""); // Draws the GUI element.

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label); // Draws the GUI element.
            titleStyle.fontSize = 28;
            titleStyle.fontStyle = FontStyle.Bold; // Make the title text bold.
            titleStyle.alignment = TextAnchor.MiddleCenter;

            GUIStyle textStyle = new GUIStyle(GUI.skin.label); // Draws the GUI element.
            textStyle.fontSize = 17;
            textStyle.alignment = TextAnchor.MiddleCenter; // Aligns the text in the center.

            string title = gameWon ? "CURE SYNTHESIZED!" : "YOU WERE INFECTED!"; // If the gameWon bool is true, then display cure synthesized, else display the player was infected

            string description = gameWon ? "You have saved the infected!" : "The zombies have caught you."; // If the gameWon bool is true, display the zombies have been saved, otherwise, the player was caught

            GUI.Label(new Rect(windowRect.x, windowRect.y + 20f, width, 50f), title, titleStyle); // Uses a rectangle to position and displays text in that rectangle

            GUI.Label(new Rect(windowRect.x, windowRect.y + 80f, width, 40f), description, textStyle); // Uses a rectangle to position and displays text in that rectangle

            if (GUI.Button(new Rect(windowRect.x + 140f, windowRect.y + 145f, 160f, 40f), "Restart")) // Draws the Restart button and returns true once the player clicks on it
            {
                RestartGame(); // Restart the game
            }

            return;
        }

        GUI.Box(new Rect(10, 10, 260, 115), ""); // Draw the GUI element.

        GUI.Label(new Rect(20, 15, 240, 25), // Draw the GUI element for the ingredients.
            "CURE INGREDIENTS: " + IngredientCount + "/3");

        GUI.Label(new Rect(20, 40, 240, 20), // Draw the GUI element for the herb.
            (hasHerbSample ? "[X] " : "[ ] ") + "Herb Sample");

        GUI.Label(new Rect(20, 60, 240, 20), // Draw the GUI element for the stabilizer.
            (hasStabilizer ? "[X] " : "[ ] ") + "Stabilizer");

        GUI.Label(new Rect(20, 80, 240, 20), // Draw the GUI element for the catalyst.
            (hasCatalyst ? "[X] " : "[ ] ") + "Catalyst");

        if (messageTimer > 0f) //
        {
            GUI.Box(new Rect(Screen.width / 2f - 230f, Screen.height - 100f, 460f, 45f), message); // Temporarily displays message near the bottom of the screen.
        }
    }
}


