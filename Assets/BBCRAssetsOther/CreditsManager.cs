using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(AudioSource))]
public class CreditsManager : MonoBehaviour
{
    private void OnEnable()
    {
        creditsDither = GetComponent<DitherScript>();
        audioDevice = GetComponent<AudioSource>();

        StartCredits();
    }
    public void StartCredits()
    {
        StartCoroutine(Credits());
        audioDevice.PlayOneShot(mus_Credits);
    }

    IEnumerator Credits()
    {
        yield return new WaitForSeconds(7f);
        creditsDither.from = credits_0;
        creditsDither.to = credits_1;

        yield return new WaitForEndOfFrame();

        creditsDither.Transition();

        yield return new WaitForSeconds(7f);
        creditsDither.from = credits_1;
        creditsDither.to = credits_2;

        yield return new WaitForEndOfFrame();

        creditsDither.Transition();

        yield return new WaitForSeconds(7f);
        ResetCredits();
    }

    public void ResetCredits()
    {
        credits_2.transform.parent.gameObject.SetActive(false);
        credits_1.transform.parent.gameObject.SetActive(false);
        credits_0.transform.parent.gameObject.SetActive(true);

        FindObjectOfType<InGameCursorController>().graphicRaycaster = menuMenu.transform.parent.GetComponent<GraphicRaycaster>();

        creditsDither.from = creditsMenu;
        creditsDither.to = menuMenu;

        creditsDither.Transition();
    }

    private DitherScript creditsDither;
    private AudioSource audioDevice;
    public AudioClip mus_Credits;

    public GameObject credits_0;
    public GameObject credits_1;
    public GameObject credits_2;

    public GameObject menuMenu;
    public GameObject creditsMenu;
}
