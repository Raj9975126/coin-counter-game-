using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public int score = 0;
    public int highScore = 0;
    public int coinsCaught = 0;
    public int maxLives = 3;
    public int currentLives;
    public bool isGameOver = false;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip coinCatchSound;
    public AudioClip coinMissSound;
    public AudioClip gameOverSound;
    public AudioClip backgroundMusic;

    private AudioSource bgmSource;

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
        highScore = PlayerPrefs.GetInt("CoinCatcher_HighScore", 0);

#if UNITY_EDITOR
        if (backgroundMusic == null)
        {
            backgroundMusic = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/background_music.wav");
        }
#endif

        if (backgroundMusic != null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true;
            bgmSource.volume = 0.35f;
            bgmSource.playOnAwake = false;
            bgmSource.Play();
        }
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        coinsCaught++;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("CoinCatcher_HighScore", highScore);
            PlayerPrefs.Save();
        }

        PlaySound(coinCatchSound);
    }

    public void AddLife()
    {
        if (isGameOver) return;

        if (currentLives < maxLives)
        {
            currentLives++;
        }
        PlaySound(coinCatchSound);
    }

    public void HitBomb()
    {
        if (isGameOver) return;

        LoseLife();
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        currentLives--;
        PlaySound(coinMissSound);

        if (currentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        isGameOver = true;

        if (bgmSource != null)
        {
            bgmSource.Stop();
        }

        PlaySound(gameOverSound);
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
        int boxW = 250;
        int boxH = 118;

        GUI.Box(new Rect(15, 15, boxW, boxH), "");

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 19;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(1f, 0.85f, 0.1f);
        GUI.Label(new Rect(25, 20, 230, 24), "Score: " + score + "  (Best: " + highScore + ")", style);

        style.normal.textColor = Color.white;
        GUI.Label(new Rect(25, 46, 230, 24), "Coins Caught: " + coinsCaught, style);

        style.normal.textColor = new Color(1f, 0.35f, 0.35f);
        string heartsStr = "";
        for (int i = 0; i < currentLives; i++) heartsStr += "♥ ";
        GUI.Label(new Rect(25, 72, 230, 24), "Lives: " + heartsStr + "(" + currentLives + ")", style);

        GUIStyle infoStyle = new GUIStyle(GUI.skin.label);
        infoStyle.fontSize = 13;
        infoStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
        GUI.Label(new Rect(25, 96, 230, 20), "Avoid Bombs | Catch Hearts ♥", infoStyle);

        if (isGameOver)
        {
            float screenW = Screen.width;
            float screenH = Screen.height;
            float panelW = 360;
            float panelH = 260;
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
            GUI.Label(new Rect(px, py + 62, panelW, 28), "Final Score: " + score, goScoreStyle);

            GUIStyle goBestStyle = new GUIStyle(GUI.skin.label);
            goBestStyle.fontSize = 19;
            goBestStyle.fontStyle = FontStyle.Bold;
            goBestStyle.alignment = TextAnchor.MiddleCenter;
            goBestStyle.normal.textColor = new Color(1f, 0.85f, 0.1f);
            GUI.Label(new Rect(px, py + 92, panelW, 26), "High Score: " + highScore, goBestStyle);

            GUIStyle goCoinsStyle = new GUIStyle(GUI.skin.label);
            goCoinsStyle.fontSize = 18;
            goCoinsStyle.alignment = TextAnchor.MiddleCenter;
            goCoinsStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);
            GUI.Label(new Rect(px, py + 120, panelW, 26), "Coins Caught: " + coinsCaught, goCoinsStyle);

            GUIStyle btnStyle = new GUIStyle(GUI.skin.button);
            btnStyle.fontSize = 20;
            btnStyle.fontStyle = FontStyle.Bold;
            if (GUI.Button(new Rect(px + 60, py + 175, panelW - 120, 50), "RESTART", btnStyle))
            {
                RestartGame();
            }
        }
    }
}
