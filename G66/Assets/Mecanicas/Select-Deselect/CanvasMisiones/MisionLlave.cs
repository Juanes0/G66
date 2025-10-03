using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MisionLlave : MonoBehaviour
{
    [Header("UI Mision")]
    public GameObject TriggerLlave;

    InventarioManager inventario = FindObjectOfType<InventarioManager>();
    private void Update()
    {
        if (inventario != null && inventario.TieneObjeto("Llave"))
        {
            // Mostrar triger 
            TriggerLlave.SetActive(true);
            Debug.Log("TriggerLlave activado");
        }
        else
        {
            TriggerLlave.SetActive(false);
        }

    }

}
