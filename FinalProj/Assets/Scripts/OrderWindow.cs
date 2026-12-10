using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class OrderWindow : MonoBehaviour
{
    public CarDriving carDriving;
    public GameObject car;
    public GameObject employee;
    public TMP_Text orderPrompt;

    private bool ordered = false;

    void Start()
    {
        orderPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (ordered == true)
        {
            return;
        }

        if (carDriving.arrived == true)
        {
            orderPrompt.gameObject.SetActive(true);

            if (Keyboard.current != null)
            {
                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Order();
                }
            }
        }
    }

    void Order()
    {
        ordered = true;

        orderPrompt.gameObject.SetActive(false);

        car.SetActive(false);

        employee.SetActive(true);

        Debug.Log("Order completed!");
    }
}
