using UnityEngine;
using UnityEngine.UI;
using FMODUnity; // ⬅️ Añadido

public class InteraccionPeriodico : MonoBehaviour, IInteractuable
{
    [Header("UI")]
    public GameObject panelPeriodico; // Panel del Canvas
    public GameObject player;         // Referencia al objeto Jugador

    [Header("Audio (FMOD)")] // ⬅️ Nuevo
    public EventReference openSound; // Sonido de abrir periódico (Ej: "papel")
    public EventReference closeSound; // Sonido de cerrar periódico
    
    private bool abierto = false;

    
    public void Interactuar()
    {
        Debug.Log("Interacción detectada con periódico");
        if (!abierto)
            AbrirPeriodico();
    }

    private void AbrirPeriodico()
    {
        abierto = true;
        panelPeriodico.SetActive(true);

        // Bloquear movimiento y cámara del jugador
        FPSController fps = player.GetComponent<FPSController>();
        if (fps != null)
            fps.enabled = false;

        Cursor.lockState = CursorLockMode.None; // Mostrar cursor
        Cursor.visible = true;

        // Buscar el botón dentro del panel y asignar la acción de cerrar
        Button boton = panelPeriodico.GetComponentInChildren<Button>();
        if (boton != null)
        {
            boton.onClick.RemoveAllListeners();
            boton.onClick.AddListener(CerrarPeriodico);
        }
        
        // 🔊 Disparar sonido de apertura
        if (!openSound.IsNull)
        {
            RuntimeManager.PlayOneShot(openSound, transform.position);
        }
    }

    private void CerrarPeriodico()
    {
        abierto = false;
        panelPeriodico.SetActive(false);

        // Volver a habilitar movimiento del jugador
        FPSController fps = player.GetComponent<FPSController>();
        if (fps != null)
            fps.enabled = true;

        Cursor.lockState = CursorLockMode.Locked; // Ocultar cursor
        Cursor.visible = false;
        
        // 🔊 Disparar sonido de cierre
        if (!closeSound.IsNull)
        {
            RuntimeManager.PlayOneShot(closeSound, transform.position);
        }
    }
}