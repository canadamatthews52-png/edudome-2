using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisableButtonSpecificMode : MonoBehaviour
{
    public string modeName;

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetString("modeType") == modeName)
        {
            GetComponent<Button>().enabled = false;

            Color color = GetComponent<Image>().color;
            color.a = 0.5f;

            GetComponent<Image>().color = color;
        }
        else
        {
            GetComponent<Button>().enabled = transform;

            Color color = GetComponent<Image>().color;
            color.a = 1f;

            GetComponent<Image>().color = color;
        }
    }
}
