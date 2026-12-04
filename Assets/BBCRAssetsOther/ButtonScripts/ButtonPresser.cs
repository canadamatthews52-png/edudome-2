using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonPresser : MonoBehaviour
{
    private void Start()
    {
        if (GetComponent<Image>() != null)
        {
            image = GetComponent<Image>();
            if (GetComponent<Button>() != null)
            {
                if (heldSprite == null)
                {
                    heldSprite = GetComponent<Button>().spriteState.pressedSprite;
                }
                if (unHeldSprite == null)
                {
                    unHeldSprite = image.sprite;
                }
            }
            else
            {
                Debug.Log("No button for: " + this.gameObject.name);
            }
        }
        else
        {
            Debug.Log("No image for: " + this.gameObject.name);
        }
    }
    public void PressForHold()
    {
        this.held = true;
		this.image.sprite = this.heldSprite;
    }
    public void UnHold()
    {
        this.held = false;
        this.image.sprite = this.unHeldSprite;
    }
    // Token: 0x04000E1B RID: 3611
	public bool held;
    // Token: 0x04000E12 RID: 3602
	public Sprite heldSprite;
    // Token: 0x04000E10 RID: 3600
	public Sprite unHeldSprite;
    // Token: 0x04000E08 RID: 3592
	public Image image;
}