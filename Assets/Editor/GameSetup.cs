#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

[InitializeOnLoad]
public class GameSetup
{
    private const string PREF_KEY = "CoinCatcher_SetupDone_v2";

    static GameSetup()
    {
        EditorApplication.delayCall += CheckAndAutoSetup;
    }

    private static void CheckAndAutoSetup()
    {
        if (!EditorPrefs.GetBool(PREF_KEY, false) || !File.Exists("Assets/Scenes/CoinCatcherGame.unity"))
        {
            SetupCompleteGame();
            EditorPrefs.SetBool(PREF_KEY, true);
        }
    }

    [MenuItem("Coin Catcher/🎮 Auto Setup Complete Game Now")]
    public static void SetupCompleteGame()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.orthographic = true;
            mainCam.orthographicSize = 5f;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.12f, 0.16f, 0.24f);
            mainCam.transform.position = new Vector3(0, 0, -10f);
        }

        var dirLight = GameObject.Find("Directional Light");
        if (dirLight != null) Object.DestroyImmediate(dirLight);

        Sprite basketSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Basket.png");
        Sprite coinSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Coin.png");

        GameObject coinObj = new GameObject("Coin");
        var coinSr = coinObj.AddComponent<SpriteRenderer>();
        if (coinSprite != null)
        {
            coinSr.sprite = coinSprite;
        }
        else
        {
            coinSr.color = Color.yellow;
        }

        var coinCollider = coinObj.AddComponent<CircleCollider2D>();
        coinCollider.isTrigger = true;
        coinCollider.radius = 0.5f;

        var coinRb = coinObj.AddComponent<Rigidbody2D>();
        coinRb.bodyType = RigidbodyType2D.Kinematic;

        var coinScript = coinObj.AddComponent<Coin>();
        coinScript.fallSpeed = 5f;
        coinScript.scoreValue = 1;
        coinScript.bottomLimit = -5.5f;

        string prefabPath = "Assets/Prefabs/Coin.prefab";
        GameObject coinPrefab = PrefabUtility.SaveAsPrefabAsset(coinObj, prefabPath);
        Object.DestroyImmediate(coinObj);

        GameObject playerObj = new GameObject("Player");
        playerObj.tag = "Player";
        playerObj.transform.position = new Vector3(0, -4f, 0);
        playerObj.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        var playerSr = playerObj.AddComponent<SpriteRenderer>();
        if (basketSprite != null)
        {
            playerSr.sprite = basketSprite;
        }
        else
        {
            playerSr.color = new Color(0.7f, 0.45f, 0.2f);
        }

        var playerCollider = playerObj.AddComponent<BoxCollider2D>();
        playerCollider.size = new Vector2(1.8f, 0.6f);

        var playerRb = playerObj.AddComponent<Rigidbody2D>();
        playerRb.bodyType = RigidbodyType2D.Kinematic;

        var playerCtrl = playerObj.AddComponent<PlayerController>();
        playerCtrl.moveSpeed = 12f;
        playerCtrl.xBoundary = 7.5f;

        GameObject spawnerObj = new GameObject("CoinSpawner");
        spawnerObj.transform.position = new Vector3(0, 6f, 0);
        var spawner = spawnerObj.AddComponent<CoinSpawner>();
        spawner.coinPrefab = coinPrefab;
        spawner.spawnInterval = 1.1f;
        spawner.xRange = 7.2f;
        spawner.spawnY = 6.0f;
        spawner.initialDelay = 1.5f;

        GameObject gmObj = new GameObject("GameManager");
        var audioSource = gmObj.AddComponent<AudioSource>();
        var gm = gmObj.AddComponent<GameManager>();
        gm.audioSource = audioSource;

        gm.coinCatchSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/coin_catch.wav");
        gm.coinMissSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/coin_miss.wav");
        gm.gameOverSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/game_over.wav");
        gm.backgroundMusic = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/background_music.wav");

        string scenePath = "Assets/Scenes/CoinCatcherGame.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        EditorBuildSettings.scenes = scenes;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Coin Catcher Setup", 
            "Setup complete! Click the Play button (▶) to play!", 
            "Awesome!");
    }
}
#endif
