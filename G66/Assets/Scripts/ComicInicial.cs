using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ComicInicial : MonoBehaviour
{
    [Header("Imagen a mover")]
    public RectTransform image;

    [Header("Movimiento")]
    public Vector2 startPos;
    public Vector2 endPos;
    public float duration = 6f;
    public AnimationCurve curve;

    [Header("Zoom")]
    public float startScale = 1f;
    public float endScale = 1.15f; // zoom suave

    [Header("Fade")]
    public Image fadeImage;
    public float fadeTime = 1.2f;

    [Header("Escena siguiente")]
    public string nextScene = "Juego";

    private float t;

    void Start()
    {
        image.anchoredPosition = startPos;
        image.localScale = Vector3.one * startScale;

        // Empezar con pantalla negra
        fadeImage.color = new Color(0, 0, 0, 1);
        StartCoroutine(FadeIn());
        StartCoroutine(PlayPan());
    }

    IEnumerator FadeIn()
    {
        float f = 0;

        while (f < fadeTime)
        {
            f += Time.deltaTime;
            float alpha = Mathf.Lerp(1, 0, f / fadeTime);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
    }

    IEnumerator PlayPan()
    {
        t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = curve.Evaluate(t / duration);

            // movimiento
            image.anchoredPosition = Vector2.Lerp(startPos, endPos, k);

            // zoom suave
            float scale = Mathf.Lerp(startScale, endScale, k);
            image.localScale = Vector3.one * scale;

            yield return null;
        }

        // Fade out al terminar
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float f = 0;

        while (f < fadeTime)
        {
            f += Time.deltaTime;
            float alpha = Mathf.Lerp(0, 1, f / fadeTime);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        SceneManager.LoadScene(nextScene);
    }
}
