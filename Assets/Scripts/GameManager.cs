using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI References")]
    public Transform player;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI BestScoreText;
    public GameObject hudQuitButton;

    [Header("Audio settings UI")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Audios")]
    public AudioSource musicSource;
    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float maxMusicVolume = 0.25f;
    public AudioSource sfxSource;
    public AudioClip jumpClip;
    public AudioClip crashClip;
    public AudioClip buttonClip;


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

        float savedMusicVol = PlayerPrefs.GetFloat("MusicVolume", 0.4f);
        float savedSfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        if (musicSource != null)
        {
            musicSource.volume = savedMusicVol * maxMusicVolume;
            if (backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.loop = true;
                musicSource.Play();
            }
        }

        if (sfxSource != null)
            sfxSource.volume = savedSfxVol;

        // Initialise la position des sliders et écoute leurs changements
        if (musicSlider != null)
        {
            musicSlider.value = savedMusicVol;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSfxVol;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (hudQuitButton != null) hudQuitButton.SetActive(true);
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

    // Sounds control

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            float gameOverFactor = IsGameOver ? 0.4f : 1f;
            musicSource.volume = volume * maxMusicVolume * gameOverFactor;
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null) sfxSource.volume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    // --- Sound effects --- 
    public void PlayJumpSound()
    {
        if (sfxSource != null && jumpClip != null)
        {
            sfxSource.PlayOneShot(jumpClip);
        }
    }
    public void PlayButtonSound()
    {
        if (sfxSource != null && buttonClip != null)
        {
            sfxSource.PlayOneShot(buttonClip);
        }
    }
    
    // -- Game Over --
    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (musicSource != null) musicSource.volume *= 0.1f;

        if (sfxSource != null && crashClip != null)
        {
            sfxSource.PlayOneShot(crashClip);
        }

        if (maxZ > bestScore)
        {
            bestScore = maxZ;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        if (hudQuitButton != null) hudQuitButton.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "Score : " + maxZ;
        if (BestScoreText != null) BestScoreText.text = "Best sore yet : " + bestScore;
    }

    // Buttons 

    public void RestartGame()
    {
        PlayButtonSound();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        PlayButtonSound();
        Debug.Log("Quit game");

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else 
            Application.Quit();
        #endif
    }
}