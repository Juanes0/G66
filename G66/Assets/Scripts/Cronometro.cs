using UnityEngine;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    public float tiempo = 60f; // segundos
    public Text textoUI;
    private bool activo = false;

    public System.Action OnTiempoAgotado;

    void Update()
    {
        if (!activo) return;

        tiempo -= Time.deltaTime;
        textoUI.text = Mathf.CeilToInt(tiempo).ToString();

        if (tiempo <= 0)
        {
            activo = false;
            FindObjectOfType<ComicManager>().MostrarFinalMalo();
        }
    }

    public void Iniciar()
    {
        activo = true;
    }

    public void Detener()
    {
        activo = false;
    }
}
