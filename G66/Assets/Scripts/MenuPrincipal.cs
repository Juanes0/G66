using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelMenu;          // Panel principal
    public GameObject panelConfiguracion; // Panel de configuración

    public void Jugar()
    {
        SceneManager.LoadScene("Juego"); // Nombre exacto de tu escena del juego
    }

    public void Configuracion()
    {
        panelMenu.SetActive(false);
        panelConfiguracion.SetActive(true);
    }

    public void VolverAlMenu()
    {
        panelMenu.SetActive(true);
        panelConfiguracion.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego (solo funciona en build).");
    }
}

