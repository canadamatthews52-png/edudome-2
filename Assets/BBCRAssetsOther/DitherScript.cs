using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.UI;

public class DitherScript : MonoBehaviour
{
    public void Transition()
    {
        Time.timeScale = 1f;
        StartCoroutine(TransitionEnumerator());
    }

    IEnumerator TransitionEnumerator()
    {
        GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = false;
        yield return new WaitForEndOfFrame();
        from.GetComponent<Animator>().SetTrigger("close");

        to.transform.parent.gameObject.SetActive(true);
        to.GetComponent<Animator>().SetTrigger("open");
        yield return new WaitForSecondsRealtime(0.7f);
        from.transform.parent.gameObject.SetActive(false);
        if (!hideCursor)
        {
            		GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = true;
        }
    }

    public GameObject from;
    public GameObject to;

    public bool hideCursor;
}