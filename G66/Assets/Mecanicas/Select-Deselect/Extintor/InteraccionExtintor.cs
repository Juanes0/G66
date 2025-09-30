using UnityEngine;

public class InteraccionExtintor : MonoBehaviour, IInteractuable
{
    public ComicManager comicManager; // controlador de comics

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
            Debug.Log("Necesitas la llave para usar el extintor.");
        }
    }
}
