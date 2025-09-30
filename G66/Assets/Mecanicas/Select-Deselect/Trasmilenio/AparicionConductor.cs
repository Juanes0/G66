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

    [Header("Paredes Limitadoras")]
    public GameObject BarreraInicial;
    

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // aparece el conductor
            cuerpoConductor.SetActive(true);
            Debug.Log("¡Apareció el conductor muerto!");

            // cerrar puertas
            if (animPuertasBus != null)
            {
                animPuertasBus.SetTrigger("Cerrar");
                Debug.Log("Puertas cerrándose...");
            }

            //Desactivar la barrera invisible del vagon 1 hacia vagon 2
            BarreraInicial.SetActive(false);

            // esperar antes de activar misión
            StartCoroutine(ActivarMisionConDelay());
        }
    }

    private IEnumerator ActivarMisionConDelay()
    {
        yield return new WaitForSeconds(delayMision);
        missionManager.ActivarMision("Busca el martillo de emergencia");
    }
}
