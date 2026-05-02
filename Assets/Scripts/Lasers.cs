using UnityEngine;

public class Lasers : MonoBehaviour
{
    [Header("Configuración de Reinicio")]
    public Transform puntoDeSpawn;

    private AudioSource miSonido; // Variable para el audio

    void Start()
    {
        // Buscamos el AudioSource en este objeto al iniciar
        miSonido = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Jugador detectado: " + other.name);

            // 1. REPRODUCIR SONIDO
            if (miSonido != null)
            {
                miSonido.Play();
            }

            // 2. REINICIAR POSICIÓN
            CharacterController controller = other.GetComponent<CharacterController>();

            if (controller != null && puntoDeSpawn != null)
            {
                controller.enabled = false;

                other.transform.position = puntoDeSpawn.position;
                other.transform.rotation = puntoDeSpawn.rotation;

                controller.enabled = true;

                Debug.Log("Jugador enviado al punto de reinicio");
            }
        }
    }
}