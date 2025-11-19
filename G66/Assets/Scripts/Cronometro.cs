using UnityEngine;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    [Header("Configuración del tiempo")]
    public float tiempoInicial = 60f;
    [HideInInspector] public float tiempoRestante;

    [Header("UI")]
    public Text textoUI;

    private bool activo = false;

    void Start()
    {
        tiempoRestante = tiempoInicial;
        if (textoUI != null)
            textoUI.enabled = false; // 🔹 Oculta el texto al inicio
    }

    void Update()
    {
        if (!activo) return;

        tiempoRestante -= Time.deltaTime;
        if (textoUI != null)
        {
            textoUI.enabled = true; // 🔹 Lo muestra solo al activarse
            textoUI.text = Mathf.CeilToInt(Mathf.Max(tiempoRestante, 0)).ToString();
        }

        if (tiempoRestante <= 0f)
        {
            activo = false;
            tiempoRestante = 0f;

            ComicManager comicManager = FindObjectOfType<ComicManager>();
            if (comicManager != null)
                comicManager.MostrarFinalMalo();
        }
    }

    public void Iniciar()
    {
        tiempoRestante = tiempoInicial;
        activo = true;
        if (textoUI != null)
            textoUI.enabled = true; // 🔹 se muestra al iniciar
    }

    public void Detener()
    {
        activo = false;
    }
}
