using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x02000018 RID: 24
public class ChangeTextOnHover : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IEventSystemHandler
{
    public TMP_Text textToChange;

    [TextArea]
    public string textString;

    // Token: 0x06000057 RID: 87 RVA: 0x00003728 File Offset: 0x00001B28
    public void OnSelect(BaseEventData eventData)
    {
        textToChange.text = textString;
    }

    // Token: 0x06000058 RID: 88 RVA: 0x00003735 File Offset: 0x00001B35
    public void OnPointerEnter(PointerEventData eventData)
    {
        textToChange.text = textString;
    }
}
