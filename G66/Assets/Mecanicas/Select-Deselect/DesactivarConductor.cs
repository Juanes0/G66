using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesactivarConductor : MonoBehaviour
{
    [Header("Objeto Conductor")]
    public GameObject cuerpoConductor;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            cuerpoConductor.SetActive(false);
            Debug.Log("Cuerpo conductor puertas vagon 1 desactivado");
        }
    }

}
