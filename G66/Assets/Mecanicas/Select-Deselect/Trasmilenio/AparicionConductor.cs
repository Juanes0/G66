using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AparicionConductor : MonoBehaviour
{
    [Header("Objetos de evento")]
    public GameObject cuerpoConductor;
    public Animator animPuertasBus;

    [Header("Animación Estación")]
    public Animator animEstacion;

    [Header("Objeto Estación")]
    public GameObject estacion;

    [Header("UI Mision 1")]
    public MissionManager missionManager;
    public float delayMision;
    private float delayConductor = 0.2f;

    [Header("Paredes Limitadoras")]
    public GameObject BarreraInicial;

    [Header("TriggerMision")]
    public GameObject TriggerMision1;

    [Header("Paneles que se moverán")]
    public List<MovimientoTextura> panelesMovimiento;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // cerrar puertas
            if (animPuertasBus != null)
                animPuertasBus.SetTrigger("Cerrar");

            // Activar conductor
            StartCoroutine(ActivarConductorConDelay());

            // Animar estación alejándose
            StartCoroutine(ActivarAnimacionEstacion());

            // Activar paneles en movimiento
            ActivarMovimientoPaneles();

            // Desactivar barrera invisible
            BarreraInicial.SetActive(false);

            // Activar misión
            StartCoroutine(ActivarMisionConDelay());

            // Quitar trigger
            StartCoroutine(DesactivarTrigger());

            // Ocultar estación después
            StartCoroutine(DesactivarEstacion());
        }
    }

    private IEnumerator ActivarConductorConDelay()
    {
        yield return new WaitForSeconds(delayConductor);
        cuerpoConductor.SetActive(true);
    }

    private IEnumerator ActivarAnimacionEstacion()
    {
        yield return new WaitForSeconds(1);

        if (animEstacion != null)
            animEstacion.SetTrigger("Mover");
    }

    private IEnumerator DesactivarEstacion()
    {
        yield return new WaitForSeconds(3);
        estacion.SetActive(false);
    }

    private IEnumerator ActivarMisionConDelay()
    {
        yield return new WaitForSeconds(delayMision);
        missionManager.ActivarMision("Busca el martillo de emergencia");
    }

    private IEnumerator DesactivarTrigger()
    {
        yield return new WaitForSeconds(3);
        TriggerMision1.SetActive(false);
    }

    // 🔥 NUEVA FUNCIÓN PARA ACTIVAR LOS PANELES
    private void ActivarMovimientoPaneles()
    {
        foreach (var panel in panelesMovimiento)
        {
            if (panel != null)
                panel.enabled = true;
        }
    }
}
