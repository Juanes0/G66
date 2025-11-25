using System.Collections;
using UnityEngine;
using FMODUnity; // ⬅️ Añadido para FMOD

public class InteraccionLlave : MonoBehaviour, IInteractuable
{
    [Header("UI Mision 3")]
    public MissionManager missionManager;
    public string nuevaMision = "Encuentra el extintor...";
    public float delayNuevaMision = 1f;

    [Header("UI de recogida")]
    public GameObject panelObjeto;
    
    [Header("Audio (FMOD)")] // ⬅️ Nuevo campo para el sonido
    public EventReference pickupSound; // Sonido de recogida (Ej: un "tinkle" o "clink")

    public void Interactuar()
    {
        // 🔊 Disparar sonido de recogida (One-Shot)
        if (!pickupSound.IsNull)
        {
            RuntimeManager.PlayOneShot(pickupSound, transform.position);
        }

        if (panelObjeto != null)
        {
            panelObjeto.SetActive(true);
            FindObjectOfType<InventarioManager>().RecogerObjeto("Llave");
        }

        // Delay para mostrar el UI Mision 3 y desactivar la llave
        StartCoroutine(EsperarYActualizarMision());
    }

    private IEnumerator EsperarYActualizarMision()
    {
        yield return new WaitForSeconds(delayNuevaMision);

        if (missionManager != null)
        {
            missionManager.ActivarMision(nuevaMision);
        }

        // El objeto de la llave se desactiva después de ser recogido
        gameObject.SetActive(false);
    }
}