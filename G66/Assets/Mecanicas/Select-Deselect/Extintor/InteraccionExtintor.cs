using UnityEngine;

public class InteraccionExtintor : MonoBehaviour, IInteractuable
{
    public ComicManager comicManager; // controlador de comics

    [Header("Subtítulos")]
    public SubtitulosManager subtitulosManager;
    public string subtitulo = "Necesitas una llave para usarlo...";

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
        }
        else
        {
            if (subtitulosManager != null)
            {
                string[] lineas = { subtitulo };
                subtitulosManager.MostrarSubtitulos(lineas);
            }
        }
    }
}
