using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MissionManager : MonoBehaviour
{
    public Text textoMision;

    private string misionActual;  
    public float fadeDuration = 2f; //Duración del fade para el ui text de mision

    public void ActivarMision(string descripcion)
    {
        misionActual = descripcion;
        textoMision.text = "Nueva misión: " + descripcion;
        textoMision.enabled = true;

        //StopAllCoroutines(); // detener fades previos
        StartCoroutine(FadeInText());

        Debug.Log("Misión activada: " + descripcion);
    }
    private IEnumerator FadeInText()
    {
        textoMision.enabled = true;
        Color color = textoMision.color;
        color.a = 0; // empezar transparente
        textoMision.color = color;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            textoMision.color = color;
            yield return null;
        }
    }

    public string GetMisionActual()
    {
        return misionActual;
    }
}
