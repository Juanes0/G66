using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity; // ⬅️ Añadir FMOD Unity

public class EsperaTransmi : MonoBehaviour
{
    // Variables de Audio (FMOD)
    [Header("Audio")]
    public EventReference stationDoorSound; // Sonido de puertas de estación
    public EventReference busDoorSound;     // Sonido de puertas de bus

    // Variables de Animación ya existentes
    [Header("Animators")]
    public Animator animBus;        
    public Animator animPuertasBus; 
    public Animator animPuertasEst; 
    public Animator animPuertasEst1; 

    private bool activado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!activado && other.CompareTag("Player"))
        {
            activado = true;
            StartCoroutine(FlujoLlegadaBus());
        }
    }

    private System.Collections.IEnumerator FlujoLlegadaBus()
    {
        // 1. Animación del bus llegando
        animBus.SetTrigger("Llegar");

        // Espera de tiempo que dura la animación para dar paso a la otra animacion
        yield return new WaitForSeconds(1.5f);

        // -------------------------------------------------------------------
        // 2. Abrir puertas bus + estación
        // 🔊 Disparar sonido de puertas de ESTACIÓN justo antes de la animación
        // -------------------------------------------------------------------
        if (!stationDoorSound.IsNull)
        {
            // Usamos la posición del objeto actual (la estación) para el sonido 3D
            RuntimeManager.PlayOneShot(stationDoorSound, transform.position);
        }

        animPuertasEst.SetTrigger("Abrir");
        animPuertasEst1.SetTrigger("Abrir");

        yield return new WaitForSeconds(1f);

        // -------------------------------------------------------------------
        // 3. Abrir puertas de bus
        // 🔊 Disparar sonido de puertas de BUS justo antes de la animación
        // -------------------------------------------------------------------
        if (!busDoorSound.IsNull)
        {
            // Usamos la posición del objeto que controla la animación de la puerta del bus 
            // para una mejor espacialización 3D.
            RuntimeManager.PlayOneShot(busDoorSound, animPuertasBus.transform.position);
        }
        
        animPuertasBus.SetTrigger("Abrir");
    }
}
