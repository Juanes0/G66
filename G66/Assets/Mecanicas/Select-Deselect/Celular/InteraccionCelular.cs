using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class InteraccionCelular : MonoBehaviour, IInteractuable
{
    [Header("Audio (FMOD)")]
    public EventReference phoneEvent; 
    private EventInstance phoneInstance;

    [Header("Configuración de FMOD")]
    [Tooltip("Velocidad a la que el audio se distorsiona por segundo (ej: 0.05 para 20 segundos).")]
    public float distortionRate = 0.05f; 
    
    // Banderas de estado
    private bool estaTimbreando = false;
    private bool llamadaContestada = false;
    
    // Parámetros FMOD (deben coincidir con FMOD Studio)
    private const string STATE_PARAM = "CallState";          // 0.0=Timbre, 1.0=Llamada
    private const string DISTORTION_PARAM = "DistortionLevel"; // 0.0=Limpio, 1.0=Máxima Distorsión
    private float currentDistortion = 0f; // Rastrea el nivel de distorsión

    private bool playerInZone = false; // El jugador está en la zona de trigger
    
    void Start()
    {
        // Inicializar FMOD Event Instance
        if (!phoneEvent.IsNull)
        {
            phoneInstance = RuntimeManager.CreateInstance(phoneEvent);
            // Asignar posición 3D (el sonido proviene del celular)
            phoneInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
            phoneInstance.start(); 
            phoneInstance.setPaused(true); // Inicialmente en pausa
        }
    }

    void Update()
    {
        // Solo ejecutar lógica si la instancia es válida, la llamada fue contestada y el jugador está en la zona
        if (!phoneInstance.isValid() || !llamadaContestada || !playerInZone) 
            return;

        // --- LÓGICA DE DISTORSIÓN (SOLO DESPUÉS DE CONTESTAR Y DENTRO DEL TRIGGER) ---

        // 1. Distorsión progresiva: aumentar gradualmente el parámetro
        currentDistortion = Mathf.Clamp01(currentDistortion + distortionRate * Time.deltaTime);
        phoneInstance.setParameterByName(DISTORTION_PARAM, currentDistortion);
        
        // 2. Asegurar que FMOD está en el estado de Llamada (1.0)
        phoneInstance.setParameterByName(STATE_PARAM, 1.0f);
    }
    
    // --- MÉTODOS PÚBLICOS LLAMADOS POR EL TRIGGER CONTROLLER ---
    
    // Se llama cuando el jugador ENTRA en el Box Collider (Trigger)
    public void ActivarTimbre()
    {
        playerInZone = true;
        
        // Solo si no se ha contestado la llamada
        if (!llamadaContestada && !estaTimbreando)
        {
            // Entra al Box Collider: Activar el Timbre
            phoneInstance.setParameterByName(STATE_PARAM, 0.0f);
            phoneInstance.setPaused(false);
            estaTimbreando = true;
            Debug.Log("Celular: Timbre encendido (Jugador en zona).");
        }
    }

    // Se llama cuando el jugador SALE del Box Collider (Trigger)
    public void DesactivarTimbre()
    {
        playerInZone = false;
        
        // Pausar el sonido (ya sea timbre o llamada)
        if (estaTimbreando || llamadaContestada)
        {
            phoneInstance.setPaused(true);
            Debug.Log("Celular: Audio pausado (Jugador salió de zona).");
        }
        
        // Reiniciar el timbre a falso, la llamada contestada se mantiene en true.
        estaTimbreando = false; 
    }


    // --- LÓGICA DE INTERACCIÓN (Botón 'E') ---

    public void Interactuar()
    {
        // Solo puedes interactuar si estás en la zona Y está sonando el timbre
        if (playerInZone && estaTimbreando && !llamadaContestada)
        {
            // Contestar la llamada: Cambiar a estado Llamada (1.0)
            phoneInstance.setParameterByName(STATE_PARAM, 1.0f);

            llamadaContestada = true;
            estaTimbreando = false; // Deja de timbrar, ahora está en llamada

            // El Update() comenzará a distorsionar en el siguiente frame.
            Debug.Log("Llamada contestada. ¡Distorsión activada!");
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