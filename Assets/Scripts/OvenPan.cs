using UnityEngine;

public class OvenPan : MonoBehaviour
{
    public Ingredient cheesePizzaPrefab;
    public Ingredient pepperoniPizzaPrefab;
    public Transform pizzaSpot;
    public GameObject panModel;
    public GameObject showDough;
    public GameObject showSauce;
    public GameObject showCheese;
    public GameObject showPepperoni;
    public GameObject showRawCheesePizza;
    public GameObject showRawPepperoniPizza;
    public Color bakedTint = new Color(0.7f, 0.55f, 0.4f);
    public float bakeTime = 5f;
    public bool needsPepperoni = false;

    bool hasDough = false;
    bool hasSauce = false;
    bool hasCheese = false;
    bool hasPepperoni = false;
    bool baking = false;
    float timer = 0f;
    bool panIsOut = false;
    Ingredient bakedPizza;

    void Start()
    {
        ClearPan();
    }

    void Update()
    {
        if (panIsOut && bakedPizza == null)
        {
            panIsOut = false;
            ShowModel(panModel);
            Debug.Log("Oven pan is back");
        }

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
        if (baking || panIsOut)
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
            TurnIntoPizza();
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

        bakedPizza = Instantiate(prefab, pizzaSpot.position, pizzaSpot.rotation);
        bakedPizza.GetComponent<Rigidbody>().isKinematic = true;
        Darken(bakedPizza);

        ClearPan();
        HideModel(panModel);
        panIsOut = true;
        Debug.Log("Pizza ready: " + bakedPizza.type);
    }

    void TurnIntoPizza()
    {
        HideModel(showDough);
        HideModel(showSauce);
        HideModel(showCheese);
        HideModel(showPepperoni);

        if (hasPepperoni)
        {
            ShowModel(showRawPepperoniPizza);
        }
        else
        {
            ShowModel(showRawCheesePizza);
        }
    }

    void Darken(Ingredient pizza)
    {
        Transform pizzaModel = pizza.transform.Find("PizzaModel");

        if (pizzaModel == null)
        {
            Debug.LogWarning("Name the pizza model inside the pizza prefab PizzaModel so it can get darker");
            return;
        }

        Renderer[] renderers = pizzaModel.GetComponentsInChildren<Renderer>();

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = renderers[i].material.color * bakedTint;
        }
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
        HideModel(showRawCheesePizza);
        HideModel(showRawPepperoniPizza);
    }
}
