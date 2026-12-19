using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CustomerPickup : MonoBehaviour
{
    public CarDriving carDriving;
    public TMP_Text pickupPrompt;
    public TMP_Text pickupResponse; 


    private bool pickedUp = false;

    void Start()
    {
        pickupResponse.text = "I think that guy was high or something... this is SO not what I ordered.";
        pickupPrompt.text = "Press E to Pick Up Burger";
        pickupResponse.gameObject.SetActive(false);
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
            pickupResponse.gameObject.SetActive(true);
            carDriving.StartExit();
            pickupPrompt.gameObject.SetActive(false);
        }
    }
}