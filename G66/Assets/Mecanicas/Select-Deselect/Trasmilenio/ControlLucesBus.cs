using UnityEngine;
using System.Collections;

public class ControlLucesBus : MonoBehaviour
{
    [Header("Padre de luces interiores")]
    public Transform padreLucesInterior;

    [Header("Padre de luces que quedan encendidas (puerta)")]
    public Transform padreLucesPuerta;

    private Light[] lucesInterior;
    private Light[] lucesPuerta;

    [Header("Configuración del efecto")]
    public int cantidadParpadeos = 5;
    public float tiempoEntreParpadeosMin = 0.05f;
    public float tiempoEntreParpadeosMax = 0.3f;
    public float duracionFade = 2f;

    private void Awake()
    {
        // Obtener todas las luces automáticamente
        if (padreLucesInterior != null)
            lucesInterior = padreLucesInterior.GetComponentsInChildren<Light>();

        if (padreLucesPuerta != null)
            lucesPuerta = padreLucesPuerta.GetComponentsInChildren<Light>();
    }

    public void ApagarLucesInterior()
    {
        StartCoroutine(EfectoApagado());
    }

    private IEnumerator EfectoApagado()
    {
        // 1. FLICKER
        for (int i = 0; i < cantidadParpadeos; i++)
        {
            foreach (var luz in lucesInterior)
                luz.enabled = !luz.enabled;

            yield return new WaitForSeconds(Random.Range(tiempoEntreParpadeosMin, tiempoEntreParpadeosMax));
        }

        // asegurar que estén encendidas para el fade
        foreach (var luz in lucesInterior)
            luz.enabled = true;

        yield return new WaitForSeconds(0.2f);

        // 2. FADE OUT
        float elapsed = 0f;
        float[] intensidadesIniciales = new float[lucesInterior.Length];
        for (int i = 0; i < lucesInterior.Length; i++)
            intensidadesIniciales[i] = lucesInterior[i].intensity;

        while (elapsed < duracionFade)
        {
            elapsed += Time.deltaTime;
            float t = 1 - (elapsed / duracionFade);

            for (int i = 0; i < lucesInterior.Length; i++)
                lucesInterior[i].intensity = intensidadesIniciales[i] * t;

            yield return null;
        }

        // 3. APAGADO FINAL
        foreach (var luz in lucesInterior)
            luz.enabled = false;

        foreach (var luz in lucesPuerta)
            luz.enabled = true;

        Debug.Log("Luces interiores apagadas");
    }
}
