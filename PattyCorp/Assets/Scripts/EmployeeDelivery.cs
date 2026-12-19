using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class EmployeeDelivery : MonoBehaviour
{
    public BurgerAssembly burgerAssembly;
    public TMP_Text deliveryPrompt;

    void Start()
    {
        deliveryPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (burgerAssembly.burgerCompleted == false)
        {
            return;
        }

        deliveryPrompt.gameObject.SetActive(true);

        if (Keyboard.current != null)
        {
            if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene("CustomerPOV2");
            }
        }
    }
}