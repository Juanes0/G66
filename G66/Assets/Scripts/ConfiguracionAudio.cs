using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ConfiguracionAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider sliderVolumen;

    private void Start()
    {
        // Si hay un valor guardado, lo carga; si no, empieza en la mitad (0.5)
        float volumenGuardado = PlayerPrefs.GetFloat("VolumenGeneral", 0.5f);
        sliderVolumen.value = volumenGuardado;

        // Aplica ese valor al AudioMixer
        CambiarVolumen(volumenGuardado);

        // Escucha los cambios en tiempo real
        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
    }

    public void CambiarVolumen(float valor)
    {
        
        float volumenEnDB = Mathf.Lerp(-80f, 0f, valor);
        audioMixer.SetFloat("VolumenGeneral", volumenEnDB);

        // Guarda el valor para mantenerlo entre ejecuciones
        PlayerPrefs.SetFloat("VolumenGeneral", valor);
    }
}


