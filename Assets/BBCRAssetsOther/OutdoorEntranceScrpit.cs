using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutdoorEntranceScrpit : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetString("modeType") == "null")
        {
            StartCoroutine(Raise());
        }
    }

    public void Lower()
    {
        StartCoroutine(eLower());
    }

    IEnumerator Raise()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        transform.position = transform.position + new Vector3(0, 10, 0);
    }

    IEnumerator eLower()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        transform.position = transform.position + new Vector3(0, -10, 0);
    }
}
