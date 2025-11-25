using UnityEngine;
using FMODUnity; // ⬅️ Añadido
using FMOD.Studio; // ⬅️ Añadido

public class InteraccionCelular : MonoBehaviour, IInteractuable
{
    // [Header("Audio")]
    // public AudioSource audioSource; // ⬅️ ELIMINADO
    // public AudioClip clipTimbre;     // ⬅️ ELIMINADO
    // public AudioClip clipLlamada;    // ⬅️ ELIMINADO

    [Header("Audio (FMOD)")] // ⬅️ Nuevo
    public EventReference phoneEvent; // El único evento FMOD que contiene Timbre y Llamada
    private EventInstance phoneInstance; // Instancia FMOD

    [Header("Configuración de distancia")]
    public Transform player;
    public float distanciaActivacion = 10f;
    public float distanciaMaximaVolumen = 5f;

    private bool estaTimbreando = false;
    private bool llamadaContestada = false;
    private bool llamadaPausada = false;
    
    // Nombre del Parámetro que crearás en FMOD Studio: 0.0=Timbre, 1.0=Llamada
    private const string STATE_PARAM = "CallState"; 

    void Start()
    {
        // Inicializar FMOD Event Instance
        if (!phoneEvent.IsNull)
        {
            phoneInstance = RuntimeManager.CreateInstance(phoneEvent);
            phoneInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
            phoneInstance.start(); // Iniciar la instancia
            phoneInstance.setPaused(true); // Pausar hasta que el jugador se acerque
        }
    }

    void Update()
    {
        if (!phoneInstance.isValid()) return;

        float distancia = Vector3.Distance(player.position, transform.position);

        // --- LÓGICA DESPUÉS DE CONTESTAR ---
        if (llamadaContestada)
        {
            // Control de volumen por distancia
            float volumen = Mathf.Clamp01(1 - ((distancia - distanciaMaximaVolumen) / (distanciaActivacion - distanciaMaximaVolumen)));
            phoneInstance.setVolume(volumen);

            if (distancia > distanciaActivacion && !llamadaPausada)
            {
                // Pausar el audio si se aleja demasiado
                phoneInstance.setPaused(true);
                llamadaPausada = true;
                Debug.Log("Llamada pausada");
            }
            else if (distancia <= distanciaActivacion && llamadaPausada)
            {
                // Reanudar el audio al volver al rango
                phoneInstance.setPaused(false);
                llamadaPausada = false;
                Debug.Log("Llamada reanudada");
            }
            
            // Asegurar que FMOD está en el estado de Llamada (1.0)
            phoneInstance.setParameterByName(STATE_PARAM, 1.0f);

            return;
        }

        // --- LÓGICA ANTES DE CONTESTAR ---
        if (distancia < distanciaActivacion)
        {
            if (!estaTimbreando)
            {
                // Empieza a sonar el timbre: Cambiar a estado Timbre (0.0)
                phoneInstance.setParameterByName(STATE_PARAM, 0.0f);
                phoneInstance.setPaused(false);
                estaTimbreando = true;
            }
            // Control de volumen mientras timbra (al máximo)
            phoneInstance.setVolume(1f);
        }
        else if (distancia >= distanciaActivacion && estaTimbreando)
        {
            // Se detiene el timbre si el jugador se aleja
            phoneInstance.setPaused(true);
            estaTimbreando = false;
        }
    }

    public void Interactuar()
    {
        if (estaTimbreando && !llamadaContestada)
        {
            // Contestar la llamada: Cambiar a estado Llamada (1.0)
            phoneInstance.setParameterByName(STATE_PARAM, 1.0f);

            llamadaContestada = true;
            llamadaPausada = false;

            Debug.Log("Llamada contestada.");
        }
    }
    
    void OnDestroy()
    {
        // Limpieza de la instancia FMOD
        if (phoneInstance.isValid())
        {
            phoneInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            phoneInstance.release();
        }
    }
}