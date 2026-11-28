using UnityEngine;

public enum CoinType
{
    Yellow,
    White,
    Red,
    Green,
    Bomb,
    Heart
}

public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    public CoinType coinType = CoinType.Yellow;
    public float fallSpeed = 5f;
    public int scoreValue = 1;
    public float bottomLimit = -5.5f;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        ApplyCoinType(coinType);
    }

    public void SetType(CoinType type)
    {
        coinType = type;
        ApplyCoinType(type);
    }

    private void ApplyCoinType(CoinType type)
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        switch (type)
        {
            case CoinType.Yellow:
                scoreValue = 1;
                fallSpeed = 5.0f;
                if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.88f, 0.1f);
                transform.localScale = new Vector3(0.6f, 0.6f, 1f);
                break;

            case CoinType.White:
                scoreValue = 2;
                fallSpeed = 6.0f;
                if (spriteRenderer != null) spriteRenderer.color = Color.white;
                transform.localScale = new Vector3(0.55f, 0.55f, 1f);
                break;

            case CoinType.Green:
                scoreValue = 3;
                fallSpeed = 5.5f;
                if (spriteRenderer != null) spriteRenderer.color = new Color(0.2f, 0.95f, 0.35f);
                transform.localScale = new Vector3(0.65f, 0.65f, 1f);
                break;

            case CoinType.Red:
                scoreValue = 5;
                fallSpeed = 7.5f;
                if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.22f, 0.22f);
                transform.localScale = new Vector3(0.7f, 0.7f, 1f);
                break;

            case CoinType.Bomb:
                scoreValue = 0;
                fallSpeed = 5.8f;
                if (spriteRenderer != null) spriteRenderer.color = new Color(0.18f, 0.18f, 0.18f);
                transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                break;

            case CoinType.Heart:
                scoreValue = 0;
                fallSpeed = 4.8f;
                if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.35f, 0.65f);
                transform.localScale = new Vector3(0.68f, 0.68f, 1f);
                break;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < bottomLimit)
        {
            if (coinType != CoinType.Bomb && coinType != CoinType.Heart)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoseLife();
                }
            }
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                if (coinType == CoinType.Bomb)
                {
                    GameManager.Instance.HitBomb();
                }
                else if (coinType == CoinType.Heart)
                {
                    GameManager.Instance.AddLife();
                }
                else
                {
                    GameManager.Instance.AddScore(scoreValue);
                }
            }
            Destroy(gameObject);
        }
    }
}
