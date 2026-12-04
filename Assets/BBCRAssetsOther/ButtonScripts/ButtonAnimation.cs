using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonAnimation : MonoBehaviour
{
    private void Start()
    {
        anim.speed = 1f;
        anim.enabled = true;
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
    public void HighlightAnimation()
    {
		if (!this.wasHighlighted)
		{
			this.anim.SetTrigger(this.animationTriggerName);
		}
		this.wasHighlighted = true;
		this.highlighted = true;
    }
    public void UnHighlight()
    {
        this.anim.SetTrigger(this.stoppedAnimationTriggerName);
    }

    // Token: 0x04000E19 RID: 3609
	public bool highlighted;

	// Token: 0x04000E1A RID: 3610
	public bool wasHighlighted;

    public Animator anim;

    public string animationTriggerName;
    
    public string stoppedAnimationTriggerName;
}
