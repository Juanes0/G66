using UnityEngine;
using UnityEngine.UI;
using FMODUnity; // ⬅️ Añadido

public class InteraccionRecoger : MonoBehaviour, IInteractuable
{
    [Header("UI de recogida")]
    public GameObject panelObjeto;
    
    [Header("Audio (FMOD)")] // ⬅️ Nuevo
    public EventReference pickupSound; // Sonido de recogida

    public void Interactuar()
    {
        // 🔊 Disparar sonido de recogida (antes de desactivar el objeto)
        if (!pickupSound.IsNull)
        {
            RuntimeManager.PlayOneShot(pickupSound, transform.position);
        }
        
        gameObject.SetActive(false);

        if (panelObjeto != null)
        {
            panelObjeto.SetActive(true);
        }

        Debug.Log($"Objeto {name} recogido y mostrado en UI.");
    }
}