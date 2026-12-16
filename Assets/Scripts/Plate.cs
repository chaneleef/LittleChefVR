using UnityEngine;

public class Plate : MonoBehaviour
{
    public GameObject showPasta;
    public GameObject showSauce;
    public GameObject showMeatballs;
    public GameObject showCheesePizza;
    public GameObject showPepperoniPizza;

    public bool hasPasta = false;
    public bool hasSauce = false;
    public bool hasMeatballs = false;
    public bool hasCheesePizza = false;
    public bool hasPepperoniPizza = false;

    public bool allowPasta = true;
    public bool allowSauce = true;
    public bool allowMeat = true;
    public bool allowCheesePizza = true;
    public bool allowPepperoniPizza = true;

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

        if (ingredient.type == IngredientType.Dough && !hasPasta && allowPasta)
        {
            hasPasta = true;
            SetShown(showPasta, true);
        }
        else if (ingredient.type == IngredientType.Tomato && !hasSauce && allowSauce)
        {
            hasSauce = true;
            SetShown(showSauce, true);
        }
        else if (ingredient.type == IngredientType.Meat && !hasMeatballs && allowMeat)
        {
            hasMeatballs = true;
            SetShown(showMeatballs, true);
        }
        else if (ingredient.type == IngredientType.CheesePizza && !hasCheesePizza && allowCheesePizza)
        {
            hasCheesePizza = true;
            SetShown(showCheesePizza, true);
        }
        else if (ingredient.type == IngredientType.PepperoniPizza && !hasPepperoniPizza && allowPepperoniPizza)
        {
            hasPepperoniPizza = true;
            SetShown(showPepperoniPizza, true);
        }
        else
        {
            return;
        }

        Debug.Log("Added " + ingredient.type + " to the plate");
        Destroy(ingredient.gameObject);
    }

    void SetShown(GameObject model, bool shown)
    {
        if (model != null)
        {
            model.SetActive(shown);
        }
    }

    [ContextMenu("Test: Clear Plate")]
    public void ClearPlate()
    {
        hasPasta = false;
        hasSauce = false;
        hasMeatballs = false;
        hasCheesePizza = false;
        hasPepperoniPizza = false;

        SetShown(showPasta, false);
        SetShown(showSauce, false);
        SetShown(showMeatballs, false);
        SetShown(showCheesePizza, false);
        SetShown(showPepperoniPizza, false);
    }
}
