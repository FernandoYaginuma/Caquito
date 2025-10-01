using TMPro;
using UnityEngine;

public class LoadScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI finalScoreText;

    private void Start()
    {
        int score = PlayerPrefs.GetInt("FinalScore", 0);
        finalScoreText.text = "Pontuação: " + score;
    }
}
