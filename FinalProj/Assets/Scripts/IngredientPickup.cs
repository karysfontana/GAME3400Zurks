using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class IngredientPickup : MonoBehaviour
{
    public Camera playerCamera;
    public Transform holdPoint;
    public TMP_Text pickupPrompt;

    public float pickupDistance = 5f;

    private GameObject heldIngredient;

    void Update()
    {
        pickupPrompt.gameObject.SetActive(false);

        if (heldIngredient != null)
        {
            return;
        }

        Rigidbody ingredient = FindIngredient();

        if (ingredient != null)
        {
            pickupPrompt.gameObject.SetActive(true);

            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                PickUp(ingredient);
            }
        }
    }

    Rigidbody FindIngredient()
    {
        RaycastHit[] hits = Physics.RaycastAll(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            pickupDistance
        );

        System.Array.Sort(hits,
            (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            // Ignore the player's own colliders
            if (hit.collider.transform.IsChildOf(transform))
            {
                continue;
            }

            Rigidbody rb = hit.collider.attachedRigidbody;

            if (rb != null && rb.CompareTag("Ingredient"))
            {
                return rb;
            }

            return null;
        }

        return null;
    }

    void PickUp(Rigidbody rb)
    {
        heldIngredient = rb.gameObject;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;

        heldIngredient.transform.SetParent(holdPoint);

        heldIngredient.transform.localPosition = Vector3.zero;
        heldIngredient.transform.localRotation = Quaternion.identity;

        pickupPrompt.gameObject.SetActive(false);

        Debug.Log("Picked up: " + heldIngredient.name);
    }
}