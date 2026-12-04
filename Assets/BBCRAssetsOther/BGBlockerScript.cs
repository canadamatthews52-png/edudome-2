using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGBlockerScript : MonoBehaviour
{
    public GameObject bgBlocker;

    private void Start()
    {
        if (bgBlocker == null)
        {
            bgBlocker = transform.GetChild(1).gameObject;
        }
    }
}
