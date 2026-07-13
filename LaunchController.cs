using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Skor, combo, oyun akışı ve UI yönetimi.
/// "GameManager" adlı boş objeye eklenir. Sahnede 1 tane olmalı.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Skor Ayarları")]
    public int baseSkipScore = 100;
    public int skipBonus = 50;
    public int lilyPadBonus = 200;
    public float distanceMultiplier = 10f;
    public int maxThrows = 10;

    [Header("UI Referansları")]
    public Text scoreText;
    public Text skipCounterText;
    public Text comboText;
    public Text throwCounterText;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text bestScoreText;

    private int currentScore;
    private int currentThrows;
    private int currentCombo;
    private int bestScore;
    private bool gameStarted;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (startPanel != null) startPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateUI();
    }

    public void StartGame()
    {
        gameStarted = true;
        currentScore = 0;
        currentThrows = 0;
        currentCombo = 0;

        if (startPanel != null) startPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateUI();
    }

    public void OnStoneSkip(int skipCount)
    {
        currentCombo++;
        int points = baseSkipScore + (skipCount - 1) * skipBonus;
        if (currentCombo > 1) points += currentCombo * 25;
        currentScore += points;

        if (skipCounterText != null)
            skipCounterText.text = "Sekme: " + skipCount;

        ShowCombo("x" + currentCombo + "! +" + points);
        UpdateUI();
    }

    public void OnLilyPadHit()
    {
        currentScore += lilyPadBonus;
        ShowCombo("NILUFER! +" + lilyPadBonus);
        UpdateUI();
    }

    public void OnStoneSunk(float distanceX, int totalSkips)
    {
        currentCombo = 0;
        int distPoints = Mathf.RoundToInt(Mathf.Abs(distanceX) * distanceMultiplier);
        currentScore += distPoints;
        currentThrows++;

        if (throwCounterText != null)
            throwCounterText.text = "Atis: " + currentThrows + "/" + maxThrows;

        if (currentThrows >= maxThrows)
            Invoke(nameof(GameOver), 1.5f);

        UpdateUI();
    }

    void GameOver()
    {
        gameStarted = false;

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null) finalScoreText.text = "Skor: " + currentScore;
            if (bestScoreText != null) bestScoreText.text = "En Iyi: " + bestScore;
        }
    }

    void ShowCombo(string msg)
    {
        if (comboText != null)
        {
            comboText.text = msg;
            comboText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideCombo));
            Invoke(nameof(HideCombo), 1.5f);
        }
    }

    void HideCombo()
    {
        if (comboText != null) comboText.gameObject.SetActive(false);
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Skor: " + currentScore;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
