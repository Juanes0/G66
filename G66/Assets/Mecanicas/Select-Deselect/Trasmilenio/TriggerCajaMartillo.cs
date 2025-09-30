using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCajaMartillo : MonoBehaviour
{

    public GameObject CajitaPrueba;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CajitaPrueba.SetActive(true);

            //Comenzar Contador
            FindObjectOfType<Cronometro>().Iniciar();

        }
    }
}
