
using UnityEngine;

public class IngredientPutDown : MonoBehaviour
{
    private IngredientPickup pickup;

    void Start()
    {
        pickup = GetComponent<IngredientPickup>();
    }

    public void PutDown()
    {
        if (pickup.heldIngredient == null)
        {
            return;
        }

        GameObject ingredient = pickup.heldIngredient;

        Rigidbody rb = ingredient.GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.detectCollisions = true;

        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousSpeculative;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        pickup.heldIngredient = null;

        pickup.pickupPrompt.gameObject.SetActive(false);

        Debug.Log("Put down: " + ingredient.name);
    }
}
