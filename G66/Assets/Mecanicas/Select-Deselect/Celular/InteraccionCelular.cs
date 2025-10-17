using UnityEngine;

public class InteraccionCelular : MonoBehaviour, IInteractuable
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clipTimbre;
    public AudioClip clipLlamada;

    [Header("Configuración de distancia")]
    public Transform player;
    public float distanciaActivacion = 10f;
    public float distanciaMaximaVolumen = 5f;

    private bool estaTimbreando = false;
    private bool llamadaContestada = false;
    private bool llamadaPausada = false;

    void Update()
    {
        float distancia = Vector3.Distance(player.position, transform.position);

        // --- LÓGICA DESPUÉS DE CONTESTAR ---
        if (llamadaContestada)
        {
            // Control de volumen por distancia
            float volumen = Mathf.Clamp01(1 - ((distancia - distanciaMaximaVolumen) / (distanciaActivacion - distanciaMaximaVolumen)));
            audioSource.volume = volumen;

            if (distancia > distanciaActivacion && !llamadaPausada)
            {
                // Pausar el audio si se aleja demasiado
                audioSource.Pause();
                llamadaPausada = true;
                Debug.Log("Llamada pausada");
            }
            else if (distancia <= distanciaActivacion && llamadaPausada)
            {
                // Reanudar el audio al volver al rango
                audioSource.UnPause();
                llamadaPausada = false;
                Debug.Log("Llamada reanudada");
            }

            return;
        }

        // --- LÓGICA ANTES DE CONTESTAR ---
        if (distancia < distanciaActivacion && !estaTimbreando)
        {
            // Empieza a sonar el timbre
            audioSource.clip = clipTimbre;
            audioSource.loop = true;
            audioSource.volume = 1f;
            audioSource.Play();
            estaTimbreando = true;
        }
        else if (distancia >= distanciaActivacion && estaTimbreando)
        {
            // Se detiene el timbre si el jugador se aleja
            audioSource.Stop();
            estaTimbreando = false;
        }
    }

    public void Interactuar()
    {
        if (estaTimbreando && !llamadaContestada)
        {
            // Contestar la llamada
            audioSource.Stop();
            audioSource.clip = clipLlamada;
            audioSource.loop = true;
            audioSource.volume = 1f;
            audioSource.Play();

            llamadaContestada = true;
            llamadaPausada = false;

            Debug.Log("Llamada contestada.");
        }
    }
}
