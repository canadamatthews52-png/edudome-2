using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AnswerColorSelectionScript : MonoBehaviour
{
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
			base.transform.GetChild(0).GetComponent<TMP_Text>().color = Color.green;
		}
		this.wasHighlighted = true;
		this.highlighted = true;
    }
    public void UnHighlight()
    {
        base.transform.GetChild(0).GetComponent<TMP_Text>().color = Color.black;
    }
    // Token: 0x04000E19 RID: 3609
	private bool highlighted;

	// Token: 0x04000E1A RID: 3610
	private bool wasHighlighted;
}