using UnityEngine;
using UnityEngine.UI;

public class InteraccionRecoger : MonoBehaviour, IInteractuable
{
    [Header("UI de recogida")]
    public GameObject panelObjeto;


    public void Interactuar()
    {
        gameObject.SetActive(false);

        if (panelObjeto != null)
        {
            panelObjeto.SetActive(true);
            FindObjectOfType<InventarioManager>().RecogerObjeto("Llave");

        }



        Debug.Log($"Objeto {name} recogido y mostrado en UI.");
    }
}
