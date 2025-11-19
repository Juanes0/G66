using UnityEngine;

public class EfectoDistorsionFinal : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioDistortionFilter distortion;
    public Cronometro timer;   
    public float comenzarDistorsion = 50f;  // segundos restantes para comenzar
    public float maxDistortion = 0.8f;

    void Update()
    {
        if (timer.tiempoRestante <= comenzarDistorsion)
        {
            float t = 1 - (timer.tiempoRestante / comenzarDistorsion);
            distortion.distortionLevel = Mathf.Lerp(0f, maxDistortion, t);
        }
    }
}
