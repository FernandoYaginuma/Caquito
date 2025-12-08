using TMPro;
using UnityEngine;

public class LoadScore : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI lastRunTimeText;   // tempo da run que acabou
    [SerializeField] private TextMeshProUGUI bestTimeText;     

    private void Start()
    {
        // Pontos finais
        int score = PlayerPrefs.GetInt("FinalScore", 0);
        if (finalScoreText != null)
            finalScoreText.text = "Pontuação: " + score;

        // Tempo da última run
        float lastRun = RunTimer.LastRunTime;
        if (lastRunTimeText != null)
            lastRunTimeText.text = "Tempo da run: " + FormatTime(lastRun);

        // Melhor tempo
        float best = RunTimer.GetBestTime();
        if (bestTimeText != null)
        {
            if (best > 0f)
                bestTimeText.text = "Melhor tempo: " + FormatTime(best);
            else
                bestTimeText.text = "Melhor tempo: --:--";
        }
    }

    private string FormatTime(float time)
    {
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
