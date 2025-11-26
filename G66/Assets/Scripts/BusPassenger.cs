using UnityEngine;

public class BusPassenger : MonoBehaviour
{
    public Animator busAnimator;
    public string animationTrigger = "Arrancar";
    public float animationDuration = 5f; // ajusta al tiempo real de tu animación

    private CharacterController playerCC;
    private Transform player;
    private bool playerOnBus = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            playerCC = other.GetComponent<CharacterController>();

            // 1. Hacemos hijo al jugador del bus
            player.SetParent(transform);

            // 2. Desactivar CharacterController para permitir movimiento con animación
            if (playerCC != null)
                playerCC.enabled = false;

            playerOnBus = true;

            // 3. Iniciar animación del bus
            if (busAnimator != null)
                busAnimator.SetTrigger(animationTrigger);

            // 4. Terminar secuencia después del tiempo de animación
            StartCoroutine(FinalizarViaje());
        }
    }

    private System.Collections.IEnumerator FinalizarViaje()
    {
        yield return new WaitForSeconds(animationDuration);

        if (playerOnBus && player != null)
        {
            // 5. Quitar del padre
            player.SetParent(null);

            // 6. Reactivar CharacterController
            if (playerCC != null)
                playerCC.enabled = true;

            playerOnBus = false;
        }
    }
}
