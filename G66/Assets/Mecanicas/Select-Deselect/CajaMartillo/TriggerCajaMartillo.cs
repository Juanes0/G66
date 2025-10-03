using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCajaMartillo : MonoBehaviour
{

    public GameObject Llave;
    public ControlLucesBus controlLuces;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Llave.SetActive(true);

            controlLuces.ApagarLucesInterior();
            Debug.Log("Luces interiores apagadas, solo quedan las de la puerta");

            //Comenzar Contador
            FindObjectOfType<Cronometro>().Iniciar();

        }
    }
}
