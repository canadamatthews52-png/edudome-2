using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DevBookScript : MonoBehaviour
{
    private GameControllerScript gc;

    public GameObject[] pages;

    private int page = 0;

    private DitherScript creditsTransition;
    // Start is called before the first frame update
    void Start()
    {
        gc = FindObjectOfType<GameControllerScript>();
        gc.ActivateDevNotebook();
        StartCoroutine(StartDevBook());
        creditsTransition = GetComponent<DitherScript>();
    }

    IEnumerator StartDevBook()
    {
        yield return new WaitForSecondsRealtime(0.8f);
        GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = true;
        FindObjectOfType<InGameCursorController>().graphicRaycaster = GetComponent<GraphicRaycaster>();
    }

    public void NextPage()
    {
        if (page != pages.Length)
        {
            creditsTransition.from = pages[page].transform.GetChild(0).gameObject;
            creditsTransition.to = pages[page + 1].transform.GetChild(0).gameObject;
            creditsTransition.Transition();
            page++;
        }
    }

    public void PreviousPage()
    {
        if (page != 0)
        {
            creditsTransition.from = pages[page].transform.GetChild(0).gameObject;
            creditsTransition.to = pages[page - 1].transform.GetChild(0).gameObject;
            creditsTransition.Transition();
            page--;
        }
    }

    public void ExitBook()
    {
        gc.DeactivateDevNotebook(gameObject, page, pages.Length);
    }
}
