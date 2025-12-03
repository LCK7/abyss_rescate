using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Settings")]
    public int totalItems = 4;

    [Header("UI")]
    public TextMeshProUGUI recogidosText;
    public TextMeshProUGUI entregadosText;
    public GameObject endingPanel;          // Panel final negro
    public AudioSource endingMusic;         // Música final

    [Header("Sounds")]
    public AudioSource bellSound;

    private int collected = 0;
    private int delivered = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        ResetProgress();  // Siempre empezar desde cero
        UpdateUI();
    }

    private void ResetProgress()
    {
        collected = 0;
        delivered = 0;
    }

    // --------------------------------------------------------
    //      RECOGER OBJETO
    // --------------------------------------------------------
    public void CollectItem()
    {
        if (collected < totalItems)
        {
            collected++;
            UpdateUI();
        }
    }

    // --------------------------------------------------------
    //      ENTREGAR OBJETO
    // --------------------------------------------------------
    public void DeliverItem()
    {
        if (collected > 0)
        {
            delivered++;
            collected--;

            bellSound?.Play();
            UpdateUI();

            CheckWinCondition();
        }
    }

    // --------------------------------------------------------
    //      CONDICIÓN DE VICTORIA
    // --------------------------------------------------------
    private void CheckWinCondition()
    {
        if (delivered >= totalItems)
        {
            Debug.Log("GANASTE!");

            StartCoroutine(ShowEnding());
        }
    }

    private System.Collections.IEnumerator ShowEnding()
    {
        yield return new WaitForSeconds(1f);

        endingPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        endingPanel.GetComponent<FinalScreenManager>().ShowEnding();

        Time.timeScale = 0f;
    }

    private void UpdateUI()
    {
        if (recogidosText != null)
            recogidosText.text = $"Recogidos: {collected}";

        if (entregadosText != null)
            entregadosText.text = $"Entregados: {delivered}";
    }
}
