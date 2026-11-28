using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float xBoundary = 7.5f;

    [Header("Mouse Controls")]
    public bool enableMouseControl = true;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        float horizontalInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                horizontalInput -= 1f;
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                horizontalInput += 1f;
            }
        }

        if (Mathf.Approximately(horizontalInput, 0f))
        {
            try
            {
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                    horizontalInput -= 1f;
                else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                    horizontalInput += 1f;
                else
                    horizontalInput = Input.GetAxisRaw("Horizontal");
            }
            catch
            {
            }
        }

        if (!Mathf.Approximately(horizontalInput, 0f))
        {
            Vector3 newPosition = transform.position + Vector3.right * horizontalInput * moveSpeed * Time.deltaTime;
            newPosition.x = Mathf.Clamp(newPosition.x, -xBoundary, xBoundary);
            transform.position = newPosition;
        }

        if (enableMouseControl)
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            if (mainCamera != null)
            {
                bool isMousePressed = false;

                if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                {
                    isMousePressed = true;
                }
                else
                {
                    try
                    {
                        isMousePressed = Input.GetMouseButton(0);
                    }
                    catch
                    {
                    }
                }

                if (isMousePressed)
                {
                    Vector3 mouseScreenPos = Vector3.zero;
                    if (Mouse.current != null)
                    {
                        Vector2 pos = Mouse.current.position.ReadValue();
                        mouseScreenPos = new Vector3(pos.x, pos.y, 10f);
                    }
                    else
                    {
                        try { mouseScreenPos = Input.mousePosition; } catch { }
                    }

                    Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
                    float targetX = Mathf.Clamp(mouseWorldPos.x, -xBoundary, xBoundary);
                    transform.position = new Vector3(
                        Mathf.MoveTowards(transform.position.x, targetX, moveSpeed * 2f * Time.deltaTime),
                        transform.position.y,
                        transform.position.z
                    );
                }
            }
        }
    }
}
