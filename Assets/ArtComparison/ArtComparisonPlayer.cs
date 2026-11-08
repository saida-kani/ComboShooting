using UnityEngine;
using UnityEngine.InputSystem;

// デザイン確認シーン専用。自機を画面内で動かす。
public class ArtComparisonPlayer : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 5f;

    private Camera gameCamera;

    private void Awake() => gameCamera = Camera.main;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Vector2 direction = Vector2.zero;
        bool acceptingInput = keyboard != null && Application.isFocused && Time.timeScale > 0f;
        if (acceptingInput)
        {
            direction.x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
            direction.y = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0)
                - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0);
        }
        Vector3 position = transform.position + (Vector3)(direction.normalized * moveSpeed * Time.deltaTime);
        if (gameCamera != null)
        {
            float depth = gameCamera.WorldToViewportPoint(position).z;
            Vector3 lower = gameCamera.ViewportToWorldPoint(new Vector3(0f, 0.14f, depth));
            Vector3 upper = gameCamera.ViewportToWorldPoint(new Vector3(1f, 0.92f, depth));
            // 自機の半径と、画面上下のUI用の余白を残す。
            position.x = Mathf.Clamp(position.x, lower.x + 0.6f, upper.x - 0.6f);
            position.y = Mathf.Clamp(position.y, lower.y + 0.6f, upper.y - 0.6f);
        }
        transform.position = position;
    }
}
