using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public int score = 0;
    public int coinsCaught = 0;
    public int maxLives = 3;
    public int currentLives;
    public bool isGameOver = false;

    [Header("TextMeshPro UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Standard UI Text Fallback")]
    public Text scoreTextLegacy;
    public Text livesTextLegacy;
    public Text finalScoreTextLegacy;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip coinCatchSound;
    public AudioClip coinMissSound;
    public AudioClip gameOverSound;

    private void Awake()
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
        currentLives = maxLives;
        isGameOver = false;
        coinsCaught = 0;
        score = 0;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        coinsCaught++;
        UpdateUI();
        PlaySound(coinCatchSound);
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        currentLives--;
        UpdateUI();
        PlaySound(coinMissSound);

        if (currentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    private void UpdateUI()
    {
        string scoreStr = "Score: " + score + " | Coins: " + coinsCaught;
        if (scoreText != null) scoreText.text = scoreStr;
        if (scoreTextLegacy != null) scoreTextLegacy.text = scoreStr;

        string livesStr = "Lives: " + currentLives;
        if (livesText != null) livesText.text = livesStr;
        if (livesTextLegacy != null) livesTextLegacy.text = livesStr;
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        PlaySound(gameOverSound);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        string finalStr = "Final Score: " + score + "\nCoins Caught: " + coinsCaught;
        if (finalScoreText != null) finalScoreText.text = finalStr;
        if (finalScoreTextLegacy != null) finalScoreTextLegacy.text = finalStr;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnGUI()
    {
        int boxW = 230;
        int boxH = 96;

        GUI.Box(new Rect(15, 15, boxW, boxH), "");

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(1f, 0.85f, 0.1f);
        GUI.Label(new Rect(25, 20, 210, 26), "Score: " + score, style);

        style.normal.textColor = Color.white;
        GUI.Label(new Rect(25, 48, 210, 26), "Coins Caught: " + coinsCaught, style);

        style.normal.textColor = new Color(1f, 0.35f, 0.35f);
        GUI.Label(new Rect(25, 76, 210, 26), "Lives: " + currentLives, style);

        if (isGameOver)
        {
            float screenW = Screen.width;
            float screenH = Screen.height;
            float panelW = 360;
            float panelH = 230;
            float px = (screenW - panelW) * 0.5f;
            float py = (screenH - panelH) * 0.5f;

            GUI.Box(new Rect(px, py, panelW, panelH), "");

            GUIStyle goTitleStyle = new GUIStyle(GUI.skin.label);
            goTitleStyle.fontSize = 32;
            goTitleStyle.fontStyle = FontStyle.Bold;
            goTitleStyle.alignment = TextAnchor.MiddleCenter;
            goTitleStyle.normal.textColor = new Color(1f, 0.25f, 0.25f);
            GUI.Label(new Rect(px, py + 15, panelW, 40), "GAME OVER", goTitleStyle);

            GUIStyle goScoreStyle = new GUIStyle(GUI.skin.label);
            goScoreStyle.fontSize = 22;
            goScoreStyle.fontStyle = FontStyle.Bold;
            goScoreStyle.alignment = TextAnchor.MiddleCenter;
            goScoreStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(px, py + 62, panelW, 30), "Final Score: " + score, goScoreStyle);

            GUIStyle goCoinsStyle = new GUIStyle(GUI.skin.label);
            goCoinsStyle.fontSize = 20;
            goCoinsStyle.fontStyle = FontStyle.Bold;
            goCoinsStyle.alignment = TextAnchor.MiddleCenter;
            goCoinsStyle.normal.textColor = new Color(1f, 0.85f, 0.1f);
            GUI.Label(new Rect(px, py + 95, panelW, 30), "Coins Caught: " + coinsCaught, goCoinsStyle);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
            btnStyle.fontSize = 20;
            btnStyle.fontStyle = FontStyle.Bold;
            if (GUI.Button(new Rect(px + 60, py + 145, panelW - 120, 50), "RESTART", btnStyle))
            {
                RestartGame();
            }
        }
    }
}
