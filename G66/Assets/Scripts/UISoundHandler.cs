using UnityEngine;
using FMODUnity; // Necesario para hablar con FMOD

public class UISoundHandler : MonoBehaviour
{
    // Esta etiqueta nos permite seleccionar el evento desde el Inspector
    [EventRef]
    public string clickSoundPath = "event:/UI/Button_Click";

    public void PlayClickSound()
    {
        // PlayOneShot es ideal para UI: reproduce el sonido una vez y se limpia solo
        RuntimeManager.PlayOneShot(clickSoundPath);
    }

    // Opcional: Si quieres un sonido diferente por parametro
    public void PlaySoundByPath(string path)
    {
        RuntimeManager.PlayOneShot(path);
    }
}