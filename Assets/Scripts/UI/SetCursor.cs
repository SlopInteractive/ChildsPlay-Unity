using UnityEditor;
using UnityEngine;

public class SetCursor : MonoBehaviour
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
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Cursor.SetCursor(_cursorClosed, new Vector2(33,33), CursorMode.ForceSoftware);
        }
        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            Cursor.SetCursor(_cursorOpen, new Vector2(33,33), CursorMode.ForceSoftware);
        }
    }
}
