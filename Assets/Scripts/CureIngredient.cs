
using UnityEngine;

public class CureIngredient : MonoBehaviour
{
    // This will track (leaving room for any additions I may want to make later) the ingredient types.
    public enum IngredientType
    {
        HerbSample,
        Stabilizer,
        Catalyst
    }

    [Header("Ingredient")] // Creates a header section in the inspector for the ingredient.
    public IngredientType ingredientType; // Allows me to select which type of ingredient the object that this script is attached to is.
}

