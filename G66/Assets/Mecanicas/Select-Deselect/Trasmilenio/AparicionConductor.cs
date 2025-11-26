using UnityEngine;
using System.Collections;

public class AparicionConductor : MonoBehaviour
{
    [Header("Objetos de evento")]
    public GameObject cuerpoConductor;
    public Animator animPuertasBus;
    [Header("UI Mision 1")]
    public MissionManager missionManager;
    public float delayMision;
    private float delayConductor = 0.2f;

    [Header("Paredes Limitadoras")]
    public GameObject BarreraInicial;

    [Header("TriggerMision")]
    public GameObject TriggerMision1;
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // cerrar puertas
            if (animPuertasBus != null)
            {
                animPuertasBus.SetTrigger("Cerrar");
                Debug.Log("Puertas cerrándose...");
            }


            // esperar antes de activar misión
            StartCoroutine(ActivarConductorConDelay());

            //Desactivar la barrera invisible del vagon 1 hacia vagon 2
            BarreraInicial.SetActive(false);

            // esperar antes de activar misión
            StartCoroutine(ActivarMisionConDelay());

            //DesactivarTrigger
            StartCoroutine(DesactivarTrigger());
        }
    }

    private IEnumerator ActivarConductorConDelay()
    {
        yield return new WaitForSeconds(delayConductor);
        // aparece el conductor
        cuerpoConductor.SetActive(true);
        Debug.Log("¡Aparece cuerpo conductor!");


    }

    private IEnumerator ActivarMisionConDelay()
    {
        yield return new WaitForSeconds(delayMision);
        // aparece el conductor
        
        missionManager.ActivarMision("Busca el martillo de emergencia");
    }

    private IEnumerator DesactivarTrigger()
    {
        yield return new WaitForSeconds(3);

        TriggerMision1.SetActive(false);
    }
}
