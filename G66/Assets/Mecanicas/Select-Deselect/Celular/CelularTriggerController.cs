using UnityEngine;

// ESTE SCRIPT VA EN LA ZONA TRIGGER
public class CelularTriggerController : MonoBehaviour
{
    // Arrastra el objeto Celular (Mesh) aquí en el Inspector
    public InteraccionCelular celularScript; 
    public string playerTag = "Player";
    
    // Al entrar al Box Collider
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (celularScript != null)
                celularScript.ActivarTimbre();
        }
    }

    // Al salir del Box Collider
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            if (celularScript != null)
                celularScript.DesactivarTimbre();
        }
    }
}