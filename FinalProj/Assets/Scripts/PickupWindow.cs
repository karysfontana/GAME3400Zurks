using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using TMPro;

public class PickupWindow : MonoBehaviour
{
    public BurgerAssembly burgerAssembly;
    public GameObject car;
    public GameObject employee;
    public Transform carPickupPoint;
    public TMP_Text pickupPrompt;
    public TMP_Text pickupResponse; 

    private bool delivered = false;
    private bool finished = false;

    void Start()
    {
        pickupPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (finished == true)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (delivered == false)
        {
            if (burgerAssembly.burgerCompleted == true)
            {
                pickupPrompt.text = "Press G to Deliver Burger";
                pickupPrompt.gameObject.SetActive(true);

                if (Keyboard.current.gKey.wasPressedThisFrame)
                {
                    DeliverBurger();
                }
            }
        }
        else
        {
            pickupPrompt.text = "Press E to Receive Burger";
            pickupPrompt.gameObject.SetActive(true);

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                ReceiveBurger();
            }
        }
    }

    void DeliverBurger()
    {
        delivered = true;

        burgerAssembly.pickup.pickupPrompt.gameObject.SetActive(false);

        car.transform.position = carPickupPoint.position;
        car.transform.rotation = carPickupPoint.rotation;


        employee.SetActive(false);
        car.SetActive(true);
        // SceneManager.LoadScene("SceneAssembly");
        pickupPrompt.text = "Press E to Receive Burger";
    }

    void ReceiveBurger()
    {
        finished = true;
        pickupResponse.text = "I think that guy was high or something... this is SO not what I ordered.";

        pickupPrompt.gameObject.SetActive(false);
        pickupResponse.gameObject.SetActive(true);

        CarDriving driving = car.GetComponent<CarDriving>();

        driving.StartExit();
    }
}