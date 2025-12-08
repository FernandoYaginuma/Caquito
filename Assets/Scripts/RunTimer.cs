using TMPro;
using UnityEngine;

public class RunTimer : MonoBehaviour
{
    public static RunTimer Instance { get; private set; }

    public static float LastRunTime { get; private set; }

    private const string BEST_TIME_KEY = "BestTime";

    [Header("Texto do Timer na HUD")]
    [SerializeField] private TextMeshProUGUI timerText;

    private float elapsedTime = 0f;
    private bool isRunning = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        elapsedTime = 0f;
        AtualizarTexto();
    }

    private void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;
        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        if (timerText == null) return;

        int minutes = (int)(elapsedTime / 60f);
        int seconds = (int)(elapsedTime % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }


    public void StopAndStoreTime(bool isVictory)
    {
        if (!isRunning) return;

        isRunning = false;
        LastRunTime = elapsedTime;

        if (isVictory)
        {
            AtualizarBestTime();
        }
    }

    private void AtualizarBestTime()
    {
        float bestTime = PlayerPrefs.GetFloat(BEST_TIME_KEY, 0f);

        if (bestTime <= 0f || elapsedTime < bestTime)
        {
            PlayerPrefs.SetFloat(BEST_TIME_KEY, elapsedTime);
            PlayerPrefs.Save();
        }
    }

    public static float GetBestTime()
    {
        return PlayerPrefs.GetFloat(BEST_TIME_KEY, 0f);
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}
