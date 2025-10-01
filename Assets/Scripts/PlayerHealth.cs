using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Para o Slider

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private Slider healthSlider; // arraste seu Slider da UI

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = (float)currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.SaveScore();

        // carrega a cena de GameOver
        SceneManager.LoadScene("GameOver");
    }
}
