using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HighlightText : MonoBehaviour
{
    public TMP_Text text;
    public Color highlightColor;
    private Color originColor;
    // Start is called before the first frame update
    void Start()
    {
        if (text == null)
        {
            text = GetComponent<TMP_Text>();
        }
        originColor = text.color;
    }

    public void Select()
    {
        text.color = highlightColor;
    }
    public void Deselect()
    {
        text.color = originColor;
    }
}
