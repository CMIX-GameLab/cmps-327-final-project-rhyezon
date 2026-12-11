

using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")] // Header for those pesky player references as always
    public Camera playerCamera; // Player camera.
    public CureGameManager gameManager; // Reference to the script tracking cure progress and win/loss.

    [Header("Interaction")] // Header for the fields that allow the player to interact with the significant objects
    public float interactionRange = 2.5f; // How far the camera can interact using E.

    private CureIngredient currentIngredient; // Ingredient currently being looked at.
    private CureStation currentStation; // Synthesis station currently being looked at.
    private LabDoor currentDoor; // Lab door currently being looked at.

    private string interactionPrompt = ""; // Prompt text while looking at an interactable object.

    // Check for objects the player can interact with.
    void Update()
    {
        if (gameManager == null || gameManager.gameWon || gameManager.gameLost) // If the game manager isn't working properly/doesn't exist, or if the game is over, return.
        {
            return;
        }

        FindInteractable(); // Refresh which object the player is currently looking at.

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact(); // Call the interaction function for the aimed-at object.
        }
    }

    void FindInteractable()
    {
        currentIngredient = null;
        currentStation = null; // Update or clear the synthesis station.
        currentDoor = null; // Update or clear doors.
        interactionPrompt = "";

        if (playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(  playerCamera.transform.position, playerCamera.transform.forward); // Creates a ray that starts at the camera and points forward.

        RaycastHit hit; // Stores info on what the raycast hits

        if (Physics.Raycast(ray, out hit, interactionRange, ~0, QueryTriggerInteraction.Ignore)) // Checks if a ray hits an object within the interaction range, ignoring trigger colliders.
        {
            currentIngredient = hit.collider.GetComponentInParent<CureIngredient>(); // Find the ingredient marker on the hit object or its parent.

            if (currentIngredient != null)
            {
                interactionPrompt = "Press E to collect " + currentIngredient.ingredientType; // Prompt changes depending on what ingredient the player is looking at.
                return;
            }

            currentStation = hit.collider.GetComponentInParent<CureStation>(); // Find the synthesis station marker on the hit object or its parent and updates the synthesis station. 

            if (currentStation != null)
            {
                interactionPrompt = "Press E to synthesize cure"; // Prompt for when the player is looking at the synthesis station.
                return;
            }

            currentDoor = hit.collider.GetComponentInParent<LabDoor>(); // Find the hinged-door script on the hit panel’s parent and updates the door(s).

            if (currentDoor != null) // Checks if the player is currently looking at a door they can interact with and displays the close or open prompt based on the state of the door.
            {
                interactionPrompt = currentDoor.isOpen ? "Press E to close door" : "Press E to open door";
            }
        }
    }

    // Handles interaction with ingredients, the doors and synthesis station.
    void Interact()
    {
        if (currentIngredient != null)
        {
            gameManager.CollectIngredient(currentIngredient.ingredientType);

            Destroy(currentIngredient.gameObject); // Annihilates the collected ingredient object from the current scene.
            currentIngredient = null;
            interactionPrompt = "";
        }
        else if (currentStation != null)
        {
            gameManager.TrySynthesize(); // Asks the manager to synthesize the cure or show what ingredients are missing.
        }
        else if (currentDoor != null)
        {
            currentDoor.ToggleDoor(); // Open or close the door that the player is looking at and interacting with.
        }
    }

    // Draw the crosshair and interaction prompt.
    void OnGUI()
    {
        if (gameManager == null || gameManager.gameWon || gameManager.gameLost) // Stops interaction prompts once the game is over.
        {
            return;
        }

        GUI.Label(new Rect(Screen.width / 2f - 5f, Screen.height / 2f - 10f, 20f, 20f), "+"); // Creates a rectangle at the center of the screen.

        if (interactionPrompt != "") // checks if there is an interaction message to display.
        {
            GUI.Box(new Rect(Screen.width / 2f - 170f, Screen.height / 2f + 35f, 340f, 35f), interactionPrompt); // If so, the interaction prompt is drawn below the crosshair in a box.
        }
    }
}


