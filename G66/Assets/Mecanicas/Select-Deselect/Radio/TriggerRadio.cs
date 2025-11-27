using UnityEngine;
using FMODUnity; // Necesario para EventReference
using FMOD.Studio; // Necesario para EventInstance y STOP_MODE

public class TriggerRadio : MonoBehaviour
{
    [Header("Audio (FMOD)")]
    public EventReference radioLoopEvent; // El evento FMOD para el loop de la radio
    private EventInstance radioInstance; // La instancia de FMOD que controlaremos

    [Header("Configuración de distancia")]
    public Transform player;
    public float distanciaActivacion = 10f;
    public float distanciaMaximaVolumen = 3f;

    private bool estaReproduciendo = false;

    void Start()
    {
        // Inicializar la instancia FMOD
        if (!radioLoopEvent.IsNull)
        {
            radioInstance = RuntimeManager.CreateInstance(radioLoopEvent);
            // Asignar posición 3D
            radioInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
        }
    }

    void Update()
    {
        // Verificar si la instancia y el jugador son válidos
        if (player == null || !radioInstance.isValid())
            return;

        float distancia = Vector3.Distance(player.position, transform.position);

        // Calcular volumen según la distancia (Mantenemos la lógica de atenuación personalizada)
        // El volumen va de 1.0 (cerca) a 0.0 (en distanciaActivacion)
        float volumen = Mathf.Clamp01(1 - ((distancia - distanciaMaximaVolumen) / (distanciaActivacion - distanciaMaximaVolumen)));
        
        // Aplicar volumen personalizado
        radioInstance.setVolume(volumen);

        // Dentro del rango de activación
        if (distancia < distanciaActivacion)
        {
            if (!estaReproduciendo)
            {
                // Iniciar/Reanudar el sonido FMOD
                radioInstance.start(); 
                estaReproduciendo = true;
                Debug.Log("Radio encendida");
            }
        }
        else // Fuera del rango de activación
        {
            if (estaReproduciendo)
            {
                // Detener el sonido FMOD. 
                // ESPECIFICACIÓN: Usamos FMOD.Studio.STOP_MODE para evitar la ambigüedad (CS0104).
                radioInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE); 
                estaReproduciendo = false;
                Debug.Log("Radio apagada");
            }
        }
    }
    
    void OnDestroy()
    {
        // Limpieza de la instancia FMOD al destruir el objeto
        if (radioInstance.isValid())
        {
            radioInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            radioInstance.release();
        }
    }
}