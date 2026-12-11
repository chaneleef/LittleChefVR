using UnityEngine;

public class CuttingBoard : MonoBehaviour
{
    public Transform chopSpot;
    public int chopsNeeded = 3;
    public int rollsNeeded = 3;

    Ingredient current;
    int chops = 0;
    int rolls = 0;

    void Update()
    {
        if (current != null && current.IsHeld)
        {
            current = null;
            chops = 0;
            rolls = 0;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (current != null)
        {
            return;
        }

        Ingredient ingredient = other.GetComponentInParent<Ingredient>();

        if (ingredient == null || ingredient.IsHeld || ingredient.state != IngredientState.Raw)
        {
            return;
        }

        current = ingredient;
        chops = 0;
        rolls = 0;
        current.PlaceAt(chopSpot);
    }

    public bool HasRawIngredient()
    {
        return current != null && current.state == IngredientState.Raw;
    }

    [ContextMenu("Test: Chop Once")]
    public void AddChop()
    {
        if (!HasRawIngredient())
        {
            return;
        }

        chops = chops + 1;
        Debug.Log("Chop " + chops + " / " + chopsNeeded);

        if (chops >= chopsNeeded)
        {
            current.Chop();
        }
    }

    public bool HasRawDough()
    {
        return HasRawIngredient() && current.type == IngredientType.Dough;
    }

    [ContextMenu("Test: Roll Once")]
    public void AddRoll()
    {
        if (!HasRawDough())
        {
            return;
        }

        rolls = rolls + 1;
        Debug.Log("Roll " + rolls + " / " + rollsNeeded);

        if (rolls >= rollsNeeded)
        {
            current.Roll();
        }
    }
}
