using UnityEngine;

public class InteraccionCelular : MonoBehaviour, IInteractuable
{
    public AudioSource audioSource;
    public AudioClip clipTimbre;
    public AudioClip clipLlamada;
    public Transform player;
    public float distanciaActivacion = 10f;

    private bool estaTimbreando = false;
    private bool llamadaContestada = false;

    void Update()
    {
        if (llamadaContestada) return;

        float distancia = Vector3.Distance(player.position, transform.position);

        if (distancia < distanciaActivacion && !estaTimbreando)
        {
            // Empieza a sonar el timbre
            audioSource.clip = clipTimbre;
            audioSource.loop = true;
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
            // Contesta la llamada
            audioSource.Stop();
            audioSource.clip = clipLlamada;
            audioSource.loop = false;
            audioSource.Play();

            llamadaContestada = true;

            Debug.Log("📞 Llamada contestada.");
        }
    }
}
