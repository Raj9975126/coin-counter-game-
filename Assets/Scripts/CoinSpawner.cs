using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject coinPrefab;
    public float baseSpawnInterval = 1.1f;
    public float xRange = 7.5f;
    public float spawnY = 6.0f;
    public float initialDelay = 1.5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            if (GameManager.Instance != null && GameManager.Instance.isGameOver)
                yield break;

            float currentInterval = baseSpawnInterval;
            if (GameManager.Instance != null)
            {
                currentInterval = Mathf.Max(0.55f, baseSpawnInterval - (GameManager.Instance.score * 0.012f));
            }

            yield return new WaitForSeconds(currentInterval);

            if (GameManager.Instance != null && GameManager.Instance.isGameOver)
                yield break;

            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        if (coinPrefab == null) return;

        float randomX = Random.Range(-xRange, xRange);
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        GameObject newCoinObj = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
        Coin coinScript = newCoinObj.GetComponent<Coin>();

        if (coinScript != null)
        {
            float roll = Random.value;
            if (roll < 0.40f)
            {
                coinScript.SetType(CoinType.Yellow);
            }
            else if (roll < 0.60f)
            {
                coinScript.SetType(CoinType.White);
            }
            else if (roll < 0.75f)
            {
                coinScript.SetType(CoinType.Green);
            }
            else if (roll < 0.85f)
            {
                coinScript.SetType(CoinType.Red);
            }
            else if (roll < 0.95f)
            {
                coinScript.SetType(CoinType.Bomb);
            }
            else
            {
                coinScript.SetType(CoinType.Heart);
            }
        }
    }
}
