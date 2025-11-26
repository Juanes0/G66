using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCabinaLuces : MonoBehaviour
{
    public ControlLucesBus controlLuces;
    public GameObject triggerConductor;
    public GameObject triggerLucesVagon1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            controlLuces.ApagarLucesInterior();
            Debug.Log("Luces interiores apagadas, solo quedan las de la puerta");

            triggerConductor.SetActive(true);
            Debug.Log("Trigger conductor activado");
            triggerLucesVagon1.SetActive(false);
            
        }
    }
}
