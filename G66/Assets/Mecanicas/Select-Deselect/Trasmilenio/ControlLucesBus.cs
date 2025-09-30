using UnityEngine;
using System.Collections;

public class ControlLucesBus : MonoBehaviour
{
    [Header("Luces interiores que se apagan")]
    public Light[] lucesInterior;

    [Header("Luces que quedan encendidas")]
    public Light[] lucesPuerta;

    [Header("Configuración del efecto")]
    public int cantidadParpadeos = 5; // cuántas veces parpadean
    public float tiempoEntreParpadeosMin = 0.05f;
    public float tiempoEntreParpadeosMax = 0.3f;
    public float duracionFade = 2f; // tiempo en segundos del fade

    public void ApagarLucesInterior()
    {
        StartCoroutine(EfectoApagado());
    }

    private IEnumerator EfectoApagado()
    {
        // 1. FLICKER (parpadeo aleatorio)
        for (int i = 0; i < cantidadParpadeos; i++)
        {
            foreach (var luz in lucesInterior)
                luz.enabled = !luz.enabled;

            yield return new WaitForSeconds(Random.Range(tiempoEntreParpadeosMin, tiempoEntreParpadeosMax));
        }

        // aseguramos que queden encendidas para el fade
        foreach (var luz in lucesInterior)
            luz.enabled = true;

        yield return new WaitForSeconds(0.2f);

        // 2. FADE OUT (bajada gradual de intensidad)
        float elapsed = 0f;
        float[] intensidadesIniciales = new float[lucesInterior.Length];
        for (int i = 0; i < lucesInterior.Length; i++)
            intensidadesIniciales[i] = lucesInterior[i].intensity;

        while (elapsed < duracionFade)
        {
            elapsed += Time.deltaTime;
            float t = 1 - (elapsed / duracionFade); // de 1 a 0

            for (int i = 0; i < lucesInterior.Length; i++)
                lucesInterior[i].intensity = intensidadesIniciales[i] * t;

            yield return null;
        }

        // 3. APAGAR luces interiores y encender las de la puerta
        foreach (var luz in lucesInterior)
            luz.enabled = false;

        foreach (var luz in lucesPuerta)
            luz.enabled = true;

        Debug.Log("Luces interiores apagadas");
    }
}
