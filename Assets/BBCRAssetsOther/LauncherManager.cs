using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LauncherManager : MonoBehaviour
{
    [Header("You can touch these.")]
    [Tooltip("Should your own logo appear after the Basically Games Logo.")]
    public bool ShouldHaveYourOwnLogoToo;

    [Header("Don't touch these!")]
    public GameObject BasicallyGamesLogo;
    public GameObject CustomLogo;

    public GameObject LauncherScreen;
    public GameObject WarningScreen;

    public GameObject CursorScreen;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (PlayerPrefs.GetInt("ToggleCustom_DisableLauncher") == 1)
        {
            StartButton(true);
        }
    }

    public void StartButton(bool DisableLauncher)
    {
        Time.timeScale = 1f;
        Color transparent = new Color();
        transparent.a = 0f;
        CursorScreen.transform.GetChild(0).GetComponent<Image>().color = transparent;
        CursorScreen.transform.GetChild(0).transform.localScale = Vector3.zero;
        CursorScreen.transform.GetChild(0).GetComponent<Image>().sprite = null;
        CursorScreen.transform.GetChild(0).transform.localPosition = Vector3.zero;
        StartCoroutine(StartEnumerator(DisableLauncher));
        Cursor.visible = false;
    }

    IEnumerator StartEnumerator(bool DisableLauncher)
    {
        if (!DisableLauncher)
        {
            yield return new WaitForSeconds(1f);
        }
        LauncherScreen.SetActive(false);
        yield return new WaitForEndOfFrame();
        BasicallyGamesLogo.SetActive(true);
        yield return new WaitForSeconds(3f);
        if (ShouldHaveYourOwnLogoToo)
        {
            BasicallyGamesLogo.SetActive(false);
            CustomLogo.SetActive(true);
            yield return new WaitForSeconds(3f);
        }
        CustomLogo.SetActive(false);
        BasicallyGamesLogo.SetActive(false);
        WarningScreen.SetActive(true);
        WarningScreen.transform.GetChild(0).GetComponent<Animator>().speed = 31718f;
        yield return new WaitForSeconds(0.03f);
        WarningScreen.transform.GetChild(0).GetComponent<Animator>().speed = 1f;
    }
}
