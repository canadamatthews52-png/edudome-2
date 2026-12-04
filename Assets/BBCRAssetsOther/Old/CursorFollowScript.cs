using UnityEngine;

public class CursorFollowScript : MonoBehaviour
{
    public float minXRange = -128f;
    public float maxXRange = 128f;

    public float minYRange = -100f;
    public float maxYRange = 100f;

    private RectTransform rectTransform;

    public float xOffset = 9f;
    public float yOffset = -9f;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform.parent as RectTransform, Input.mousePosition, null, out localPoint);




        localPoint.x += xOffset;
        localPoint.y += yOffset;


        rectTransform.localPosition = localPoint;
    }
}