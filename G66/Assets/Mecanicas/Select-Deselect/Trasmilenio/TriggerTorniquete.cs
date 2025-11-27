using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerTorniquete : MonoBehaviour
{
    // Variables de Animación ya existentes
    [Header("Animators")]
    public Animator Torniquete1;
    public Animator Torniquete2;
    public Animator Torniquete3;

    private bool activado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Animación del bus llegando
            Torniquete1.SetTrigger("Cerrar");
            Torniquete2.SetTrigger("Cerrar");
            Torniquete3.SetTrigger("Cerrar");
        }
    }
}


