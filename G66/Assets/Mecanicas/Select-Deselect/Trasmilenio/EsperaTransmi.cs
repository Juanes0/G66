using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EsperaTransmi : MonoBehaviour
{
    public Animator animBus;        // Animator del bus (para animación de llegada)
    public Animator animPuertasBus; // Animator de las puertas del bus
    public Animator animPuertasEst; // Animator de las puertas de la estación
    public Animator animPuertasEst1; // Animator de las puertas de la estación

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

        // 2. Abrir puertas bus + estación
        animPuertasEst.SetTrigger("Abrir");
        animPuertasEst1.SetTrigger("Abrir");

        yield return new WaitForSeconds(1f);

        animPuertasBus.SetTrigger("Abrir");


        
    }
}

