using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CustomerPickup : MonoBehaviour
{
    public CarDriving carDriving;
    public TMP_Text pickupPrompt;

    private bool pickedUp = false;

    void Start()
    {
        pickupPrompt.text = "Press E to Pick Up Burger";
        pickupPrompt.gameObject.SetActive(true);
    }

    void Update()
    {
        if (pickedUp || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            pickedUp = true;
            pickupPrompt.gameObject.SetActive(false);
            carDriving.StartExit();
        }
    }
}