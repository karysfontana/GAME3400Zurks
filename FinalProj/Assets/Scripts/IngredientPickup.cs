
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class IngredientPickup : MonoBehaviour
{
    public Transform holdPoint;
    public TMP_Text pickupPrompt;
    public float pickupDistance = 1.5f;

    public GameObject heldIngredient;

    private Quaternion originalRotation;
    private Vector3 centerOffset;

    private IngredientPutDown putDown;

    void Start()
    {
        putDown = GetComponent<IngredientPutDown>();
    }

    void Update()
    {
        bool pressedE = Keyboard.current != null &&
                        Keyboard.current.eKey.wasPressedThisFrame;

        // Holding an ingredient
        if (heldIngredient != null)
        {
            pickupPrompt.text =
                "Press E to Put Down " + heldIngredient.name;

            pickupPrompt.gameObject.SetActive(true);

            if (pressedE)
            {
                putDown.PutDown();
            }

            return;
        }

        // Find a nearby ingredient
        Rigidbody ingredient = FindIngredient();

        if (ingredient != null)
        {
            pickupPrompt.text =
                "Press E to Pick Up " + ingredient.name;

            pickupPrompt.gameObject.SetActive(true);

            if (pressedE)
            {
                PickUp(ingredient);
            }
        }
        else
        {
            pickupPrompt.gameObject.SetActive(false);
        }
    }

    Rigidbody FindIngredient()
    {
        Vector3 bottom = transform.position + Vector3.down;
        Vector3 top = transform.position + Vector3.up;

        Collider[] colliders = Physics.OverlapCapsule(
            bottom,
            top,
            pickupDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        Rigidbody nearestIngredient = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider col in colliders)
        {
            Rigidbody rb = col.attachedRigidbody;

            if (rb != null && rb.CompareTag("Ingredient"))
            {
                Vector3 playerPosition = transform.position;
                Vector3 itemPosition = col.bounds.center;

                playerPosition.y = 0;
                itemPosition.y = 0;

                float distance = Vector3.Distance(
                    playerPosition,
                    itemPosition
                );

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIngredient = rb;
                }
            }
        }

        return nearestIngredient;
    }

    void PickUp(Rigidbody rb)
    {
        heldIngredient = rb.gameObject;

        originalRotation = heldIngredient.transform.rotation;

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;

        heldIngredient.transform.SetParent(null, true);

        Bounds bounds = GetModelBounds(heldIngredient);

        centerOffset = heldIngredient.transform
            .InverseTransformPoint(bounds.center);

        pickupPrompt.gameObject.SetActive(false);

        Debug.Log("Picked up: " + heldIngredient.name);
    }

    void LateUpdate()
    {
        if (heldIngredient != null)
        {
            Transform item = heldIngredient.transform;

            item.rotation = originalRotation;

            item.position += holdPoint.position -
                             item.TransformPoint(centerOffset);
        }
    }

    Bounds GetModelBounds(GameObject obj)
    {
        Renderer[] renderers =
            obj.GetComponentsInChildren<Renderer>();

        Bounds bounds = new Bounds(
            obj.transform.position,
            Vector3.zero
        );

        bool foundRenderer = false;

        foreach (Renderer renderer in renderers)
        {
            if (!renderer.enabled)
            {
                continue;
            }

            if (!foundRenderer)
            {
                bounds = renderer.bounds;
                foundRenderer = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        return bounds;
    }
}

