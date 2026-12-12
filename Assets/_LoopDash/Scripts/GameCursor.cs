using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Підміняє системний курсор на власний. Повісьте на порожній об'єкт у сцені MainMenu
/// (і в сценах рівнів, якщо курсор там теж потрібен).
/// </summary>
public class GameCursor : MonoBehaviour
{
    [SerializeField] private Texture2D defaultCursor;
    [SerializeField] private Texture2D clickCursor;
    [Tooltip("Точка 'кінчика' стрілки в пікселях від лівого верхнього кута текстури.")]
    [SerializeField] private Vector2 hotspot = new Vector2(6f, 5f);

    private bool clicking;

    private void OnEnable() => Apply(defaultCursor);

    private void OnDisable() => Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

    private void Update()
    {
        if (Mouse.current == null) return;

        bool pressed = Mouse.current.leftButton.isPressed;
        if (pressed == clicking) return;

        clicking = pressed;
        Apply(clicking && clickCursor != null ? clickCursor : defaultCursor);
    }

    private void Apply(Texture2D texture)
    {
        Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
    }
}
