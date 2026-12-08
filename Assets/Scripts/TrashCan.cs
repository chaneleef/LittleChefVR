using UnityEngine;

public class TrashCan : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        Ingredient ingredient = other.GetComponentInParent<Ingredient>();

        if (ingredient != null && !ingredient.IsHeld)
        {
            Debug.Log("Trashed " + ingredient.type);
            Destroy(ingredient.gameObject);
        }
    }
}
