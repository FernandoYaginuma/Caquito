using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI objetivoText;

    private int score = 0;

    [Header("Configuração de Cenas")]
    public string nomeDaCenaDeJogo = "Fase";

    [Header("Condição de Vitória")]
    public int pontosParaVencer = 5;
    public string nomeDaCenaDeVitoria = "WinScene";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == nomeDaCenaDeJogo)
        {
            ResetGameSession();
        }
        else
        {
            FindUIElements();
        }
    }

    private void ResetGameSession()
    {
        score = 0;
        Debug.Log("Nova sessão de jogo iniciada. Score resetado.");
        FindUIElements();
    }

    private void FindUIElements()
    {
        GameObject scoreTextObject = GameObject.FindWithTag("ScoreText");
        scoreText = (scoreTextObject != null)
            ? scoreTextObject.GetComponent<TextMeshProUGUI>()
            : null;

        GameObject objetivoTextObject = GameObject.FindWithTag("ObjetivoText");
        objetivoText = (objetivoTextObject != null)
            ? objetivoTextObject.GetComponent<TextMeshProUGUI>()
            : null;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Pontos: {score}";

        if (objetivoText != null)
            objetivoText.text = $"Objetivo: {pontosParaVencer} pontos";
    }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateUI();

        if (score >= pontosParaVencer)
        {
            VencerOJogo();
        }
    }

    public void SaveScore()
    {
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();
    }

    private void VencerOJogo()
    {
        Debug.Log("VITÓRIA! Pontuação atingida.");

        if (RunTimer.Instance != null)
            RunTimer.Instance.StopAndStoreTime(true);

        SaveScore();
        SceneManager.LoadScene(nomeDaCenaDeVitoria);
    }
}
