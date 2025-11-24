using UnityEngine;
using FMODUnity; // ¡No olvides esto!

public class InteractableObject : MonoBehaviour
{
    [Header("Configuración FMOD")]
    // Aquí arrastras tu evento desde el inspector
    public EventReference interactionSound;

    [Header("Lógica de Interacción")]
    private bool isPlayerClose = false;

    void Update()
    {
        // Si el jugador está cerca Y presiona la tecla E
        if (isPlayerClose && Input.GetKeyDown(KeyCode.E))
        {
            PlaySound();
            DoInteraction(); // Aquí iría tu lógica de juego (abrir puerta, etc.)
        }
    }

    void PlaySound()
    {
        // ESTA ES LA LÍNEA MÁGICA:
        // RuntimeManager.PlayOneShot(evento, posición);
        if (!interactionSound.IsNull)
        {
            RuntimeManager.PlayOneShot(interactionSound, transform.position);
        }
    }

    void DoInteraction()
    {
        Debug.Log("¡Interactuaste con el objeto!");
        // Aquí pones tu código: Destroy(gameObject), OpenDoor(), etc.
    }

    // ---------------------------------------------------
    // Detectar si el jugador entra en el área
    // ---------------------------------------------------
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Asegúrate que tu jugador tenga el Tag "Player"
        {
            isPlayerClose = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
        }
    }
}