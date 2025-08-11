using UnityEngine;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D cursorNormal;
    [SerializeField] private Texture2D cursorShoot;
    [SerializeField] private Texture2D cursorReload;
    private Vector2 _hotspot = new Vector2(24, 24);
    void Start()
    {
        Cursor.SetCursor(cursorNormal, _hotspot, CursorMode.Auto);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.SetCursor(cursorShoot,_hotspot,CursorMode.Auto );
        }
        else if (Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(cursorNormal,_hotspot,CursorMode.Auto );
        }

        if (Input.GetMouseButtonDown(1))
        {
            Cursor.SetCursor(cursorReload,_hotspot,CursorMode.Auto );
        }
        else if (Input.GetMouseButtonUp(1))
        {
            Cursor.SetCursor(cursorNormal,_hotspot,CursorMode.Auto );
        }
    }
}
