using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelConfiguracion;

    public void Jugar()
    {
        PlayerPrefs.SetInt("AbrirConfigDesdeMenu", 0);
        SceneManager.LoadScene("ComInicio");
    }

    public void Configuracion()
    {
        PlayerPrefs.SetInt("AbrirConfigDesdeMenu", 1);
        SceneManager.LoadScene("Juego");
    }

    public void VolverAlMenu()
    {
        panelMenu.SetActive(true);
        panelConfiguracion.SetActive(false);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir del juego (solo en build).");
    }
}
