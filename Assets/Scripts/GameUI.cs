using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    // UI
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;

    // Start
    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    // GameOver
    public void ShowGameOver(string message, Color color)
    {
        gameOverText.text = message;
        gameOverText.color = color;
        gameOverPanel.SetActive(true);
    }

    // Restart
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
