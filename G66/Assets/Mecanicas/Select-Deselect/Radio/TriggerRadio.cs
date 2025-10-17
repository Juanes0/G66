using UnityEngine;

public class TriggerRadio : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Configuración de distancia")]
    public Transform player;
    public float distanciaActivacion = 10f;
    public float distanciaMaximaVolumen = 3f;

    private bool estaReproduciendo = false;

    void Update()
    {
        if (player == null || audioSource == null)
            return;

        float distancia = Vector3.Distance(player.position, transform.position);

        // Calcular volumen según la distancia
        float volumen = Mathf.Clamp01(1 - ((distancia - distanciaMaximaVolumen) / (distanciaActivacion - distanciaMaximaVolumen)));
        audioSource.volume = volumen;

        // Dentro del rango
        if (distancia < distanciaActivacion)
        {
            if (!estaReproduciendo)
            {
                audioSource.loop = true;
                audioSource.Play();
                estaReproduciendo = true;
                Debug.Log("Radio encendida");
            }
        }
        else
        {
            if (estaReproduciendo)
            {
                audioSource.Stop();
                estaReproduciendo = false;
                Debug.Log("Radio apagada");
            }
        }
    }
}
