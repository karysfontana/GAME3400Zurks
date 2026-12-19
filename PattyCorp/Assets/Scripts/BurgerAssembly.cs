using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BurgerAssembly : MonoBehaviour
{
    public IngredientPickup pickup;
    public Transform placementPoint;

    public float assemblyDistance = 2f;
    public float cheeseOverlap = 0.04f;
    public bool burgerCompleted = false;

    private float stackHeight = 0f;

    private List<GameObject> burgerStack = new List<GameObject>();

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
        if (pickup.gameObject.activeInHierarchy == false)
        {
            return;
        }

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

        if (burgerStack.Count == recipe.Length)
        {
            return;
        }

        GameObject ingredient = pickup.heldIngredient;

        string nextIngredient = recipe[burgerStack.Count];

        if (ingredient.name != nextIngredient)
        {
            Debug.Log("You need: " + nextIngredient);
            return;
        }

        Bounds bounds = GetBounds(ingredient);

        if (ingredient.name == "MeltedCheese")
        {
            stackHeight = stackHeight - cheeseOverlap;
        }

        Vector3 target = placementPoint.position;

        target.y = target.y + stackHeight;

        Vector3 bottom = new Vector3(
            bounds.center.x,
            bounds.min.y,
            bounds.center.z
        );

        ingredient.transform.position =
            ingredient.transform.position + target - bottom;

        Rigidbody rb = ingredient.GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.detectCollisions = false;

        burgerStack.Add(ingredient);

        stackHeight = stackHeight + bounds.size.y;

        pickup.heldIngredient = null;

        pickup.pickupPrompt.gameObject.SetActive(false);

        Debug.Log("Added: " + ingredient.name);

        if (burgerStack.Count == recipe.Length)
        {
            burgerCompleted = true;
            Debug.Log("Burger Completed!");
        }
    }

    Bounds GetBounds(GameObject ingredient)
    {
        Renderer[] renderers =
            ingredient.GetComponentsInChildren<Renderer>();

        Bounds bounds = new Bounds(
            ingredient.transform.position,
            Vector3.zero
        );

        bool found = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].enabled)
            {
                if (found == false)
                {
                    bounds = renderers[i].bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }
        }

        return bounds;
    }

    void LateUpdate()
    {
        if (pickup.gameObject.activeInHierarchy == false)
        {
            return;
        }

        if (burgerCompleted == true)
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

        if (pickup.heldIngredient == null)
        {
            return;
        }

        string nextIngredient = recipe[burgerStack.Count];

        if (pickup.heldIngredient.name == nextIngredient)
        {
            pickup.pickupPrompt.text =
                "Press F to Add " + nextIngredient +
                "\nPress E to Put Down";
        }
        else
        {
            pickup.pickupPrompt.text =
                "You need: " + nextIngredient +
                "\nPress E to Put Down";
        }

        pickup.pickupPrompt.gameObject.SetActive(true);
    }
}
