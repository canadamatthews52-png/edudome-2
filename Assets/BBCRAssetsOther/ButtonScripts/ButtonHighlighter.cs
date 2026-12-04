using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ButtonHighlighter : MonoBehaviour
{
    private void Start()
    {
        if (text == null)
		{
			text = GetComponent<TMP_Text>();
		}
    }
    void Update()
    {
        if (!this.highlighted && this.wasHighlighted)
		{
			this.wasHighlighted = false;
			this.UnHighlight();
		}
		this.highlighted = false;
    }
    // Token: 0x06000BFA RID: 3066 RVA: 0x00009255 File Offset: 0x00007455
	private void OnDisable()
	{
		this.UnHighlight();
		this.wasHighlighted = false;
		this.highlighted = false;
	}
    public void Highlight()
    {
		if (!this.wasHighlighted)
		{
			this.text.fontStyle = FontStyles.Underline;
		}
		this.wasHighlighted = true;
		this.highlighted = true;
    }
    public void UnHighlight()
    {
        this.text.fontStyle = FontStyles.Normal;
    }

    // Token: 0x04000E19 RID: 3609
	private bool highlighted;

	// Token: 0x04000E1A RID: 3610
	private bool wasHighlighted;

    public TMP_Text text;
}