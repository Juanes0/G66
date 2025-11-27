using UnityEngine;
using FMODUnity; // ⬅️ Importar FMOD Unity

public class TorniqueteInteractivo : MonoBehaviour, IInteractuable
{
    public Animator animator;
    
    // ⬅️ Variable pública para asignar el evento de FMOD en el Inspector
    [Header("Audio (FMOD)")]
    public EventReference interactionSound; 

    public void Interactuar()
    {
        animator.SetTrigger("Girar");
        Debug.Log("Torniquete giró");

        // ⬅️ Reproducir el sonido al momento de interactuar
        if (!interactionSound.IsNull)
        {
            // Dispara el sonido una sola vez (One-Shot) en la posición del torniquete.
            RuntimeManager.PlayOneShot(interactionSound, transform.position);
        }
    }
}