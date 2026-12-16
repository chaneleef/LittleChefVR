using UnityEngine;

public class Plate : MonoBehaviour
{
    public GameObject showPasta;
    public GameObject showSauce;
    public GameObject showMeatballs;

    public bool hasPasta = false;
    public bool hasSauce = false;
    public bool hasMeatballs = false;
    public bool allowSauce = true;
    public bool allowMeat = true;

    void Start()
    {
        ClearPlate();
    }

    void OnTriggerStay(Collider other)
    {
        Ingredient ingredient = other.GetComponentInParent<Ingredient>();

        if (ingredient == null || ingredient.IsHeld || !ingredient.IsFinished)
        {
            return;
        }

        if (ingredient.type == IngredientType.Dough && !hasPasta)
        {
            hasPasta = true;
            showPasta.SetActive(true);
        }
        else if (ingredient.type == IngredientType.Tomato && !hasSauce && allowSauce)
        {
            hasSauce = true;
            showSauce.SetActive(true);
        }
        else if (ingredient.type == IngredientType.Meat && !hasMeatballs && allowMeat)
        {
            hasMeatballs = true;
            showMeatballs.SetActive(true);
        }
        else
        {
            return;
        }

        Debug.Log("Added " + ingredient.type + " to the plate");
        Destroy(ingredient.gameObject);
    }

    [ContextMenu("Test: Clear Plate")]
    public void ClearPlate()
    {
        hasPasta = false;
        hasSauce = false;
        hasMeatballs = false;

        showPasta.SetActive(false);
        showSauce.SetActive(false);
        showMeatballs.SetActive(false);
    }
}
