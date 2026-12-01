using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class UICursorManager : MonoBehaviour
{
    private Texture2D _cursorOpen;
    private Texture2D _cursorClosed;

    [SerializeField] bool _visible;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _cursorOpen = Resources.Load<Texture2D>("CursorOpen");
        _cursorClosed = Resources.Load<Texture2D>("CursorClosed");
        Cursor.SetCursor(_cursorOpen, new Vector2(33,33), CursorMode.ForceSoftware);
    }

    // Update is called once per frame
    void Update()
    {
        Cursor.visible = _visible;
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.SetCursor(_cursorClosed, new Vector2(33,33), CursorMode.ForceSoftware);
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Cursor.SetCursor(_cursorOpen, new Vector2(33,33), CursorMode.ForceSoftware);
        }
    }
}
