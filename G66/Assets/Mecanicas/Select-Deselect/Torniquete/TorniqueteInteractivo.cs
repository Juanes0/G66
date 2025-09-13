using UnityEngine;

public class TorniqueteInteractivo : MonoBehaviour, IInteractuable
{
    public Animator animator;

    public void Interactuar()
    {
        animator.SetTrigger("Girar");
        Debug.Log("Torniquete giró");
    }
}
