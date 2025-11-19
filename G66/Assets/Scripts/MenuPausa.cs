using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject botonPausa;
    [SerializeField] private GameObject menuPausa;
    [SerializeField] private GameObject panelConfiguracion;

    private bool juegoPausado = false;

    void Start()
    {
        // Si venimos desde el menú principal en modo configuración
        if (PlayerPrefs.GetInt("AbrirConfigDesdeMenu") == 1)
        {
            AbrirPanelConfigDesdeElMenu();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausa();
            }
        }
    }

    public void Pausa()
    {
        Time.timeScale = 0f;
        botonPausa.SetActive(false);
        menuPausa.SetActive(true);
        panelConfiguracion.SetActive(false);
        juegoPausado = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reanudar()
    {
        StartCoroutine(ReanudarConRetraso());
    }

    private IEnumerator ReanudarConRetraso()
    {
        yield return null;

        Time.timeScale = 1f;
        botonPausa.SetActive(true);
        menuPausa.SetActive(false);
        panelConfiguracion.SetActive(false);
        juegoPausado = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void AbrirConfiguracion()
    {
        menuPausa.SetActive(false);
        panelConfiguracion.SetActive(true);
        Debug.Log("Abriendo panel de configuración");
    }

    public void CerrarConfiguracion()
    {
        panelConfiguracion.SetActive(false);
        menuPausa.SetActive(true);
        Debug.Log("Volviendo al menú de pausa");
    }

    private void AbrirPanelConfigDesdeElMenu()
    {
        Time.timeScale = 0f;

        botonPausa.SetActive(false);
        menuPausa.SetActive(false);
        panelConfiguracion.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        juegoPausado = true;
    }
}

