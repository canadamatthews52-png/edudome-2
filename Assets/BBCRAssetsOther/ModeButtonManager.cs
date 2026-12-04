using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModeButtonManager : MonoBehaviour
{
    public void ChangeMode()
    {
        PlayerPrefs.SetString("modeType", modeName);
    }

    public string modeName;
}
