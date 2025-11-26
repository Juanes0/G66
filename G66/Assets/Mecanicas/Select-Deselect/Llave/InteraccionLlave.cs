using System.Collections;
using UnityEngine;

public class InteraccionLlave : MonoBehaviour, IInteractuable
{
    [Header("UI Mision 3")]
    public MissionManager missionManager;
    public string nuevaMision = "Encuentra el extintor...";
    public float delayNuevaMision = 0.5f;

    [Header("UI de recogida")]
    public GameObject panelObjeto;


    public void Interactuar()
    {
        

        if (panelObjeto != null)
        {
            panelObjeto.SetActive(true);
            FindObjectOfType<InventarioManager>().RecogerObjeto("Llave");

        }

        if (missionManager != null)
        {
            missionManager.ActivarMision(nuevaMision);
        }


        gameObject.SetActive(false);


    }

    private IEnumerator EsperarYActualizarMision()
    {
        yield return new WaitForSeconds(delayNuevaMision);

        

        
    }
}
