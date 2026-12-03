using UnityEngine;

public class CookingStation : MonoBehaviour
{
    public IngredientType acceptsType = IngredientType.Dough;
    public GameObject emptyModel;
    public GameObject fullModel;
    public Transform cookSpot;
    public float cookTime = 3f;

    Ingredient current;
    bool cooking = false;
    float timer = 0f;

    void Start()
    {
        ShowFull(false);
    }

    void Update()
    {
        if (cooking)
        {
            timer = timer + Time.deltaTime;

            if (timer >= cookTime)
            {
                FinishCooking();
            }
        }
        else if (current != null && current.IsHeld)
        {
            current = null;
            ShowFull(false);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (current != null)
        {
            return;
        }

        Ingredient ingredient = other.GetComponentInParent<Ingredient>();

        if (ingredient == null || ingredient.IsHeld)
        {
            return;
        }

        if (ingredient.type != acceptsType || ingredient.state != IngredientState.Chopped)
        {
            return;
        }

        StartCooking(ingredient);
    }

    void StartCooking(Ingredient ingredient)
    {
        current = ingredient;
        current.PlaceAt(cookSpot);
        current.gameObject.SetActive(false);
        ShowFull(true);
        cooking = true;
        timer = 0f;
        Debug.Log(name + " started cooking " + current.type);
    }

    void FinishCooking()
    {
        cooking = false;
        current.gameObject.SetActive(true);
        current.Cook();
        Debug.Log(name + " finished cooking " + current.type);
    }

    void ShowFull(bool full)
    {
        if (emptyModel != null)
        {
            emptyModel.SetActive(!full);
        }

        if (fullModel != null)
        {
            fullModel.SetActive(full);
        }
    }
}
