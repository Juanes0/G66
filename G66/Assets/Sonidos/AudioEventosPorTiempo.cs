using UnityEngine;

public class AudioEventosPorTiempo : MonoBehaviour
{
    [Header("Referencia al cronómetro")]
    public Cronometro cronometro;

    [System.Serializable]
    public class EventoAudio
    {
        public string nombreEvento;
        public float tiempoActivacion; // segundos restantes
        public AudioSource[] fuentes;  // los AudioSources que se activarán
        [Tooltip("Reproducir en loop una vez activado")]
        public bool enLoop = true;
        [Tooltip("Evita que el evento se repita")]
        [HideInInspector] public bool activado = false;
    }

    [Header("Eventos de audio por tiempo")]
    public EventoAudio[] eventos;

    void Update()
    {
        if (cronometro == null || cronometro.tiempoRestante <= 0)
            return;

        foreach (var e in eventos)
        {
            if (!e.activado && cronometro.tiempoRestante <= e.tiempoActivacion)
            {
                ActivarEvento(e);
                e.activado = true;
            }
        }
    }

    void ActivarEvento(EventoAudio evento)
    {
        foreach (var fuente in evento.fuentes)
        {
            if (fuente != null && !fuente.isPlaying)
            {
                fuente.loop = evento.enLoop;
                fuente.Play();
                Debug.Log($"🎧 Evento '{evento.nombreEvento}' activado con {evento.fuentes.Length} fuentes.");
            }
        }
    }
}

