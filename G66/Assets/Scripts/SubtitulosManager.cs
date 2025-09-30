using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SubtitulosManager : MonoBehaviour
{
    public Text textoSubtitulos;   // UI Text en el Canvas
    public float tiempoEntreLineas = 1f; // duración por línea (segundos)

    private Coroutine subtitulosActivos;

    // Muestra una lista de frases, una por una
    public void MostrarSubtitulos(string[] lineas)
    {   
        // Cancelar si ya había un subtítulo activo
        if (subtitulosActivos != null)
            StopCoroutine(subtitulosActivos);

        subtitulosActivos = StartCoroutine(MostrarSecuencia(lineas));
    }

    private IEnumerator MostrarSecuencia(string[] lineas)
    {
        foreach (string linea in lineas)
        {
            textoSubtitulos.text = linea;
            yield return new WaitForSeconds(tiempoEntreLineas);
        }
        textoSubtitulos.text = ""; // limpiar al final
    }

    // Método para limpiar manualmente
    public void Clear()
    {
        if (subtitulosActivos != null)
        {
            StopCoroutine(subtitulosActivos);
            subtitulosActivos = null;
        }
        textoSubtitulos.text = "";
    }
}
