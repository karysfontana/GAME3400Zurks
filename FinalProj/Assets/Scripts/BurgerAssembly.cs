using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BurgerAssembly : MonoBehaviour
{
    public IngredientPickup pickup;
    public Transform placementPoint;

    public float assemblyDistance = 2f;
    public float cheeseOverlap = 0.04f;

    private float stackHeight = 0f;

    private List<GameObject> burgerStack =
        new List<GameObject>();

    private string[] recipe =
    {
        "BottomBun",
        "Patty",
        "MeltedCheese",
        "Tomato",
        "TopBun"
    };

    void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            Assemble();
        }
    }

    void Assemble()
    {
        if (pickup.heldIngredient == null)
        {
            return;
        }

        float distance = Vector3.Distance(
            pickup.transform.position,
            placementPoint.position
        );

        if (distance > assemblyDistance)
        {
            return;
        }

        if (burgerStack.Count >= recipe.Length)
        {
            Debug.Log("Burger is already completed!");
            return;
        }

        GameObject ingredient = pickup.heldIngredient;

        string nextIngredient = recipe[burgerStack.Count];

        if (ingredient.name != nextIngredient)
        {
            Debug.Log("You need: " + nextIngredient);
            return;
        }

        Renderer[] renderers =
            ingredient.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            if (renderer.enabled)
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        Vector3 target = placementPoint.position;

        target.y += stackHeight;

        if (ingredient.name == "MeltedCheese")
        {
        target.y -= cheeseOverlap;
        }

        Vector3 bottomCenter = new Vector3(
            bounds.center.x,
            bounds.min.y,
            bounds.center.z
        );

        ingredient.transform.position +=
            target - bottomCenter;

        Rigidbody rb = ingredient.GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;

        burgerStack.Add(ingredient);

        stackHeight += bounds.size.y;

        if (ingredient.name == "MeltedCheese")
        {
        stackHeight -= cheeseOverlap;
        }

        pickup.heldIngredient = null;

        pickup.pickupPrompt.gameObject.SetActive(false);

        Debug.Log("Added: " + ingredient.name);

        if (burgerStack.Count == recipe.Length)
        {
            Debug.Log("Burger Completed!");
        }
    }
}
