using UnityEngine;
using FMODUnity; // ⬅️ Añadido

public class InteraccionExtintor : MonoBehaviour, IInteractuable
{
    public ComicManager comicManager; // controlador de comics

    [Header("Subtítulos")]
    public SubtitulosManager subtitulosManager;
    public string subtitulo = "Necesitas una llave para usarlo...";
    
    [Header("Audio (FMOD)")] // ⬅️ Nuevo
    public EventReference successSound; // Sonido de éxito/uso
    public EventReference failSound; // Sonido de fallo/denegado

    public void Interactuar()
    {
        InventarioManager inventario = FindObjectOfType<InventarioManager>();
        Cronometro cronometro = FindObjectOfType<Cronometro>();

        if (inventario != null && inventario.TieneObjeto("Llave"))
        {
            // final bueno
            if (cronometro != null) cronometro.Detener();
            comicManager.MostrarFinalBueno();
            Debug.Log("¡Final bueno! Escapaste con el extintor.");
            
            // 🔊 Play Success Sound
            if (!successSound.IsNull)
            {
                RuntimeManager.PlayOneShot(successSound, transform.position);
            }
        }
        else
        {
            if (subtitulosManager != null)
            {
                string[] lineas = { subtitulo };
                subtitulosManager.MostrarSubtitulos(lineas);
            }
            // 🔊 Play Fail Sound
            if (!failSound.IsNull)
            {
                RuntimeManager.PlayOneShot(failSound, transform.position);
            }
        }
    }
}
