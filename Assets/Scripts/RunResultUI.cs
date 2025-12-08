using TMPro;
using UnityEngine;

public class RunResultUI : MonoBehaviour
{
    [Header("Referências de Texto")]
    [SerializeField] private TextMeshProUGUI lastTimeText;
    [SerializeField] private TextMeshProUGUI bestTimeText;

    private void Start()
    {
        float last = RunTimer.LastRunTime;

        float best = RunTimer.GetBestTime();

        if (lastTimeText != null)
        {
            lastTimeText.text = "Tempo da run: " + FormatTime(last);
        }

        if (bestTimeText != null)
        {
            if (best <= 0f)
            {
                bestTimeText.text = "Melhor tempo: --:--";
            }
            else
            {
                bestTimeText.text = "Melhor tempo: " + FormatTime(best);
            }
        }
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = (int)(timeInSeconds / 60f);
        int seconds = (int)(timeInSeconds % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
