using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionsPageManager : MonoBehaviour
{
    public void SwitchPage(GameObject nextPage)
    {
        nextPage.SetActive(true);
        this.gameObject.SetActive(false);
    }
}
