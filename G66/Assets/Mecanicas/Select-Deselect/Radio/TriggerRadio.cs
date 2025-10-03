using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerRadio : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clipRadio;

    private bool audioActivado = false; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !audioActivado)
        {
            // Reproducir audio
            if (audioSource != null && clipRadio != null)
            {
                audioSource.clip = clipRadio;
                audioSource.loop = false;
                audioSource.Play();
                audioActivado = true;
                Debug.Log("Se activo audio radio");
            }
        }
    }
}
