using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NullPadScript : MonoBehaviour
{
    GameControllerScript gc;
    BaldiScript baldiScript;

    public TMP_Text text;

    public string[] nullQuotes;
    Transform playerTransform;

    public Texture check;
    public Texture X;
    public RawImage[] results;

    // Token: 0x06000982 RID: 2434 RVA: 0x000231E0 File Offset: 0x000215E0
    private void Start()
    {
        gc = FindObjectOfType<GameControllerScript>();
        this.gc.ActivateNullPad();
        this.baldiScript = this.gc.baldiScrpt;
        playerTransform = FindObjectOfType<PlayerScript>().transform;
        StartCoroutine(StartMathGame());

    }

    IEnumerator StartMathGame()
    {
        yield return new WaitForSecondsRealtime(0.8f);
        GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = true;
        FindObjectOfType<InGameCursorController>().graphicRaycaster = GetComponent<GraphicRaycaster>();
        int index = UnityEngine.Random.Range(0,nullQuotes.Length);
        text.text = nullQuotes[index];
        foreach (RawImage img in results)
        {
            img.texture = check;
        }
    }

    public void DeactivateNullPad()
    {
        if (this.gc.notebooks >= 2)
        {
            this.baldiScript.GetAngry(1f);
        }
        this.baldiScript.Hear(playerTransform.position, 1f);
        this.gc.DeactivateLearningGame(gameObject);
    }
}
