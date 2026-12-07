using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Références")]
    public Transform player;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI BestScoreText;

    private int maxZ = 0;
    public bool IsGameOver { get; private set; } = false;
    public int bestScore = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreUI();
    }

    void Update()
    {
        if (IsGameOver || player == null) return;

        // Le score correspond à la distance maximale atteinte vers l'avant (Z)
        int currentZ = Mathf.RoundToInt(player.position.z);
        if (currentZ > maxZ)
        {
            maxZ = currentZ;
            UpdateScoreUI();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = maxZ.ToString();
    }
    
    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (maxZ > bestScore)
        {
            bestScore = maxZ;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "Score : " + maxZ;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}