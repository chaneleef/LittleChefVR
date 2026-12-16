using UnityEngine;

public class OvenPan : MonoBehaviour
{
    public Ingredient cheesePizzaPrefab;
    public Ingredient pepperoniPizzaPrefab;
    public Transform pizzaSpot;
    public GameObject showDough;
    public GameObject showSauce;
    public GameObject showCheese;
    public GameObject showPepperoni;
    public float bakeTime = 5f;
    public bool needsPepperoni = false;

    bool hasDough = false;
    bool hasSauce = false;
    bool hasCheese = false;
    bool hasPepperoni = false;
    bool baking = false;
    float timer = 0f;

    void Start()
    {
        ClearPan();
    }

    void Update()
    {
        if (!baking)
        {
            return;
        }

        timer = timer + Time.deltaTime;

        if (timer >= bakeTime)
        {
            FinishBaking();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (baking)
        {
            return;
        }

        Ingredient ingredient = other.GetComponentInParent<Ingredient>();

        if (ingredient == null || ingredient.IsHeld)
        {
            return;
        }

        if (ingredient.type == IngredientType.Dough && ingredient.state == IngredientState.Rolled && !hasDough)
        {
            hasDough = true;
            ShowModel(showDough);
        }
        else if (ingredient.type == IngredientType.Tomato && ingredient.state == IngredientState.Chopped && !hasSauce)
        {
            hasSauce = true;
            ShowModel(showSauce);
        }
        else if (ingredient.type == IngredientType.Cheese && ingredient.state == IngredientState.Chopped && !hasCheese)
        {
            hasCheese = true;
            ShowModel(showCheese);
        }
        else if (ingredient.type == IngredientType.Meat && ingredient.state != IngredientState.Raw && needsPepperoni && !hasPepperoni)
        {
            hasPepperoni = true;
            ShowModel(showPepperoni);
        }
        else
        {
            return;
        }

        Debug.Log("Added " + ingredient.type + " to the oven pan");
        Destroy(ingredient.gameObject);

        bool readyToBake = hasDough && hasSauce && hasCheese;

        if (needsPepperoni && !hasPepperoni)
        {
            readyToBake = false;
        }

        if (readyToBake)
        {
            baking = true;
            timer = 0f;
            Debug.Log("Baking pizza");
        }
    }

    void FinishBaking()
    {
        baking = false;

        Ingredient prefab = cheesePizzaPrefab;
        if (hasPepperoni)
        {
            prefab = pepperoniPizzaPrefab;
        }

        Ingredient pizza = Instantiate(prefab, pizzaSpot.position, pizzaSpot.rotation);
        pizza.GetComponent<Rigidbody>().isKinematic = true;

        ClearPan();
        Debug.Log("Pizza ready: " + pizza.type);
    }

    void ShowModel(GameObject model)
    {
        if (model != null)
        {
            model.SetActive(true);
        }
    }

    void HideModel(GameObject model)
    {
        if (model != null)
        {
            model.SetActive(false);
        }
    }

    [ContextMenu("Test: Clear Pan")]
    public void ClearPan()
    {
        hasDough = false;
        hasSauce = false;
        hasCheese = false;
        hasPepperoni = false;

        HideModel(showDough);
        HideModel(showSauce);
        HideModel(showCheese);
        HideModel(showPepperoni);
    }
}
