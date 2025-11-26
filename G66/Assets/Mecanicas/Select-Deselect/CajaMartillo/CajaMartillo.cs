using UnityEngine;
using System.Collections;

public class CajaMartillo : MonoBehaviour, IInteractuable
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clipCajaVacia;

    [Header("Subtítulos")]
    public SubtitulosManager subtitulosManager;
    public string subtitulo = "La caja está vacía...";

    [Header("Misiones")]
    public MissionManager missionManager;
    public string nuevaMision = "Busca la llave en el vagón 1";
    public float delayNuevaMision = 0.5f; // ⏳ tiempo de espera antes de actualizar misión

    [Header("Trigger CajaMartillo")]
    public GameObject TriggerCajaMartillo;



    private bool usada = false;

    public void Interactuar()
    {
        if (usada) return;
        usada = true;

        // Reproducir audio
        if (audioSource != null && clipCajaVacia != null)
        {
            audioSource.clip = clipCajaVacia;
            audioSource.loop = false;
            audioSource.Play();
        }

        // Mostrar subtítulo
        if (subtitulosManager != null)
        {
            string[] lineas = { subtitulo };
            subtitulosManager.MostrarSubtitulos(lineas);
            TriggerCajaMartillo.SetActive(true);
        }

        // Delay entre los subtitulos para mostrar la nueva mision 
        StartCoroutine(EsperarYActualizarMision());
        //Comenzar Contador
        FindObjectOfType<Cronometro>().Iniciar();
        TriggerCajaMartillo.SetActive(true);

    }

    private IEnumerator EsperarYActualizarMision()
    {
        yield return new WaitForSeconds(delayNuevaMision);

        if (missionManager != null)
        {
            missionManager.ActivarMision(nuevaMision);
        }
    }
}
