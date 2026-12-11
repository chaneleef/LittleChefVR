using UnityEngine;

public enum IngredientType { Dough, Tomato, Meat, Cheese, CheesePizza, PepperoniPizza }
public enum IngredientState { Raw, Chopped, Cooked, Rolled }

[RequireComponent(typeof(Rigidbody))]
public class Ingredient : MonoBehaviour
{
    public IngredientType type;
    public IngredientState state = IngredientState.Raw;
    public GameObject modelRaw;
    public GameObject modelChopped;
    public GameObject modelRolled;
    public Color cookedTint = new Color(0.7f, 0.6f, 0.5f);
    public float deleteBelowY = -2f;

    public bool IsHeld { get; private set; }

    public event System.Action<Ingredient> PickedUp;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (modelRaw == null)     modelRaw = transform.Find("Model_Raw")?.gameObject;
        if (modelChopped == null) modelChopped = transform.Find("Model_Chopped")?.gameObject;
        if (modelRolled == null)  modelRolled = transform.Find("Model_Rolled")?.gameObject;

        UpdateLooks();
    }

    void Update()
    {
        if (transform.position.y < deleteBelowY)
            Destroy(gameObject);
    }

    public bool NeedsCooking => type == IngredientType.Dough || type == IngredientType.Meat;

    public bool IsPizza => type == IngredientType.CheesePizza || type == IngredientType.PepperoniPizza;

    public bool IsFinished => IsPizza || (NeedsCooking ? state == IngredientState.Cooked
                                                     : state == IngredientState.Chopped);

    [ContextMenu("Test: Chop")]
    public void Chop()
    {
        if (state != IngredientState.Raw) return;
        state = IngredientState.Chopped;
        UpdateLooks();
    }

    [ContextMenu("Test: Roll")]
    public void Roll()
    {
        if (state != IngredientState.Raw) return;
        if (type != IngredientType.Dough) return;
        state = IngredientState.Rolled;
        UpdateLooks();
    }

    [ContextMenu("Test: Cook")]
    public void Cook()
    {
        if (state != IngredientState.Chopped) return;
        if (!NeedsCooking) return;
        state = IngredientState.Cooked;

        if (modelChopped != null)
            foreach (var r in modelChopped.GetComponentsInChildren<Renderer>())
                r.material.color *= cookedTint;
    }

    void UpdateLooks()
    {
        bool raw = state == IngredientState.Raw;
        bool rolled = state == IngredientState.Rolled;
        bool chopped = state == IngredientState.Chopped || state == IngredientState.Cooked;

        if (modelRaw != null)     modelRaw.SetActive(raw);
        if (modelChopped != null) modelChopped.SetActive(chopped);
        if (modelRolled != null)  modelRolled.SetActive(rolled);
    }

    public void Grab(Transform hand, Vector3 holdOffset)
    {
        IsHeld = true;
        rb.isKinematic = true;
        transform.SetParent(hand, true);
        transform.localPosition = holdOffset;
        PickedUp?.Invoke(this);
    }

    public void Release()
    {
        IsHeld = false;
        transform.SetParent(null, true);
        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
    }

    [ContextMenu("Test: Pick Up")]
    void TestPickUp()
    {
        PickedUp?.Invoke(this);
        transform.position += Vector3.up * 0.5f;
        rb.isKinematic = false;
    }

    public void PlaceAt(Transform spot)
    {
        rb.isKinematic = true;
        transform.SetParent(spot, true);
        transform.localPosition = Vector3.zero;
    }
}
