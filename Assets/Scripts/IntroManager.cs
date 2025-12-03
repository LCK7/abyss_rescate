using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    public CanvasGroup panelFade;
    public TextMeshProUGUI storyText;
    public AudioSource introMusic;

    public float fadeTime = 2f;

    void Start()
    {
        StartCoroutine(PlayIntro());
    }

    IEnumerator PlayIntro()
    {
        Debug.Log("Intro iniciada");

        // Asegurar estado inicial
        panelFade.alpha = 1;
        storyText.alpha = 1;

        Debug.Log("Fade-in completado");

        // Fade-in del texto
        for (float t = 0; t <= 1; t += Time.deltaTime / fadeTime)
        {
            storyText.alpha = t;
            yield return null;
        }

        Debug.Log("Texto visible");

        // Esperar 10 segundos leyendo la historia
        yield return new WaitForSeconds(10f);

        // Fade negro completo
        for (float t = 0; t <= 1; t += Time.deltaTime / fadeTime)
        {
            panelFade.alpha = t;
            yield return null;
        }

        Debug.Log("Cargando SampleScene...");
        SceneManager.LoadScene("SampleScene");
    }
}
