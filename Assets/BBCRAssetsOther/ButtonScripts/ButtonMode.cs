using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonMode : MonoBehaviour
{
    public void ModeHighlight()
    {
        this.mode.SetActive(true);
    }
    public GameObject mode;
}