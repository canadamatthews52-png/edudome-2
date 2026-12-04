using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020000BF RID: 191
public class ExitTriggerScript : MonoBehaviour
{
	// Token: 0x06000962 RID: 2402 RVA: 0x000219A0 File Offset: 0x0001FDA0
	private void OnTriggerEnter(Collider other)
	{
        if (this.gc.notebooks >= this.gc.maxNotebooks & other.tag == "Player" && this.gc.finaleMode)
        {
            if (PlayerPrefs.GetString("modeType") == "party")
            {
                if (this.gc.notebooks >= this.gc.maxNotebooks & other.tag == "Player")
                {
                    gc.PartyEnd();
                    this.enabled = false;
                }
            }
            else if (PlayerPrefs.GetString("modeType") == "classic")
            {
                if (this.gc.notebooks >= this.gc.maxNotebooks & other.tag == "Player")
                {
                    if (this.gc.failedNotebooks >= this.gc.maxNotebooks) //If the player got all the problems wrong on all the 7 notebooks
                    {
                        GameObject.Find("BlackBG_UI").transform.GetChild(0).gameObject.GetComponent<Image>().enabled = true;
                        gc.SecretClassicActivate();
                        Time.timeScale = 0f;
                        StartCoroutine(secretEnumerator());
                        IEnumerator secretEnumerator()
                        {
                            yield return new WaitForSecondsRealtime(0.5f);
                            Time.timeScale = 1f;
                            other.transform.position = new Vector3(-495f, other.transform.position.y, 60f);
                            other.transform.rotation = Quaternion.Euler(0, 180, 0);
                            GameObject.Find("BlackBG_UI").transform.GetChild(0).gameObject.GetComponent<Image>().enabled = false;
                        }
                    }
                    else
                    {
                        this.gc.Pauseable = false;
                        this.gc.ClassicEnd();
                    }
                }
            }
            else if (PlayerPrefs.GetString("modeType") == "demo")
            {
                if (this.gc.notebooks >= this.gc.maxNotebooks & other.tag == "Player")
                {
                    this.gc.Pauseable = false;
                    this.gc.DemoEnd();
                }
            }

        }

    }

    // Token: 0x040005F6 RID: 1526
    public GameControllerScript gc;
}
