using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalScreenManager : MonoBehaviour
{
    public CanvasGroup panelGroup;        // Panel negro de fondo
    public TextMeshProUGUI finalText;     // Texto final
    public AudioSource endingMusic;       // Música final
    public GameObject menuButton;         // Botón de volver al menú

    private void Awake()
    {
        // Inicia todo visible
        panelGroup.alpha = 1f;
        finalText.alpha = 1f;
        menuButton.SetActive(false);      // Botón oculto al inicio
        gameObject.SetActive(false);      // Panel oculto al inicio
    }

    public void ShowEnding()
    {
        gameObject.SetActive(true);

        // Detener todos los sonidos del jugador
        PlayerMovement pm = Object.FindFirstObjectByType<PlayerMovement>();
        if(pm != null)
            pm.StopAllPlayerSounds();

        // Activar panel negro y texto
        panelGroup.alpha = 1f;
        finalText.alpha = 1f;

        // Reproducir música final
        if(endingMusic != null)
            endingMusic.Play();

        // Mostrar botón de menú
        menuButton.SetActive(true);

        // Pausar el juego
        Time.timeScale = 0f;
    }


    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
