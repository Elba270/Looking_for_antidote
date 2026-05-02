using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public GameObject pressE_UI;   // Imagen "Presiona E"
    public GameObject message_UI;  // Mensaje en pantalla

    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ShowMessage();
        }
    }

    void ShowMessage()
    {
        message_UI.SetActive(true);
        Invoke("HideMessage", 3f); // se oculta en 3 segundos
    }

    void HideMessage()
    {
        message_UI.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            pressE_UI.SetActive(true); // mostrar "Presiona E"
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            pressE_UI.SetActive(false);
            message_UI.SetActive(false);
        }
    }
}