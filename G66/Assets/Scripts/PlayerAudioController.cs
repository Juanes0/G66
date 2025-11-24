using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class PlayerAudioController : MonoBehaviour
{
    [Header("FMOD Events")]
    // Arrastra aquí tus eventos desde el buscador de FMOD en el Inspector
    public EventReference breathingEvent;
    public EventReference footstepsEvent;

    // Instancias privadas
    private EventInstance breathingInstance;
    private EventInstance footstepsInstance;

    // Variable para suavizar el cambio de valores
    private float currentAudioSpeed = 0f; 
    private string speedParam = "Speed"; // Asegúrate de que en FMOD se llame igual

    void Start()
    {
        // 1. Inicializamos la respiración (suena siempre)
        breathingInstance = RuntimeManager.CreateInstance(breathingEvent);
        breathingInstance.start();

        // 2. Inicializamos los pasos (pero controlaremos su volumen/sonido con el parámetro)
        footstepsInstance = RuntimeManager.CreateInstance(footstepsEvent);
        footstepsInstance.start();
    }

    public void UpdateMovement(bool isMoving, bool isRunning)
    {
        // ---------------------------------------------------------
        // CALCULO DEL OBJETIVO (TARGET)
        // ---------------------------------------------------------
        // Definimos qué valor queremos enviar a FMOD según el estado:
        // 0.0 = Quieto
        // 0.5 = Caminando
        // 1.0 = Corriendo
        float targetSpeed = 0f;

        if (isMoving)
        {
            targetSpeed = isRunning ? 1.0f : 0.5f;
        }

        // ---------------------------------------------------------
        // SUAVIZADO (LERP)
        // ---------------------------------------------------------
        // Esto hace que el valor no salte de 0 a 1, sino que suba fluidamente.
        // Time.deltaTime * 5f define qué tan rápido cambia la respiración.
        currentAudioSpeed = Mathf.Lerp(currentAudioSpeed, targetSpeed, Time.deltaTime * 5f);

        // ---------------------------------------------------------
        // ENVIAR A FMOD
        // ---------------------------------------------------------
        // Actualizamos el parámetro "Speed" en ambos eventos
        breathingInstance.setParameterByName(speedParam, currentAudioSpeed);
        footstepsInstance.setParameterByName(speedParam, currentAudioSpeed);

        // Actualizar posición 3D (importante para el Spatializer)
        breathingInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
        footstepsInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
    }

    void OnDestroy()
    {
        // Limpieza obligatoria al cerrar o cambiar escena
        breathingInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        breathingInstance.release();
        
        footstepsInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        footstepsInstance.release();
    }
}