using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000018 RID: 24
public class ImageButtonHighlighter : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler, IEventSystemHandler
{
    private Button button;
    private Image image;
    private RawImage rawImage;

    private Sprite normalSprite;
    private Texture normalTexture;

    void Start()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        rawImage = GetComponent<RawImage>();
        if (image != null)
        {
            normalSprite = image.sprite;
        }
        else if (rawImage != null)
        {
            normalTexture = rawImage.texture;
        }
    }

    // Token: 0x06000057 RID: 87 RVA: 0x00003728 File Offset: 0x00001B28
    public void OnSelect(BaseEventData eventData)
    {
        if (image != null)
        {
            image.sprite = button.spriteState.highlightedSprite;
        }
        else if (rawImage != null)
        {
            rawImage.texture = button.spriteState.highlightedSprite.texture;
        }
    }

    // Token: 0x06000058 RID: 88 RVA: 0x00003735 File Offset: 0x00001B35
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (image != null)
        {
            image.sprite = button.spriteState.highlightedSprite;
        }
        else if (rawImage != null)
        {
            rawImage.texture = button.spriteState.highlightedSprite.texture;
        }
    }

    // Token: 0x06000059 RID: 89 RVA: 0x00003742 File Offset: 0x00001B42
    public void OnDeselect(BaseEventData eventData)
    {
        if (image != null)
        {
            image.sprite = normalSprite;
        }
        else if (rawImage != null)
        {
            rawImage.texture = normalTexture;
        }
    }

    // Token: 0x0600005A RID: 90 RVA: 0x0000374F File Offset: 0x00001B4F
    public void OnPointerExit(PointerEventData eventData)
    {
        if (image != null)
        {
            image.sprite = normalSprite;
        }
        else if (rawImage != null)
        {
            rawImage.texture = normalTexture;
        }
    }
}
