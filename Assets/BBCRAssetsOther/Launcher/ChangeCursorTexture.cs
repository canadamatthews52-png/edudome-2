using UnityEngine;

public class ChangeCursorTexture : MonoBehaviour
{
    public Texture2D customCursorTexture;

    void Start()
    {
        Cursor.visible = false;
        // Set the custom cursor texture
        Cursor.SetCursor(customCursorTexture, Vector2.zero, CursorMode.Auto);
    }
}
