using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BusAnimatorFollower : MonoBehaviour
{
    [Header("Bus Animator")]
    public Animator busAnimator;   // Arrastra aquí el Animator del bus

    [Header("Detección dentro del bus")]
    public string busTag = "Bus";
    private bool insideBus = false;

    // Para suavizar movimiento opcional
    [Header("Suavizado del movimiento")]
    public bool smoothFollow = true;
    public float smoothFactor = 10f;

    private Vector3 smoothVelocity;

    void Update()
    {
        if (insideBus && busAnimator != null)
        {
            // Se obtiene el movimiento del bus en ESTE frame
            Vector3 busDelta = busAnimator.deltaPosition;

            if (smoothFollow)
            {
                // Movimiento suavizado → más natural
                Vector3 targetMove = busDelta;
                transform.position += Vector3.SmoothDamp(Vector3.zero, targetMove, ref smoothVelocity, 1f / smoothFactor);
            }
            else
            {
                // Movimiento directo → sigue 100% exacto al bus
                transform.position += busDelta;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(busTag))
        {
            insideBus = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(busTag))
        {
            insideBus = false;
            smoothVelocity = Vector3.zero;
        }
    }
}
