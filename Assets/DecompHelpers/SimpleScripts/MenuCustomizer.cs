using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class MenuCustomizer : MonoBehaviour
{
    [Tooltip("Should your mod have a Plus-styled intro.")]
    public bool PlusStyledIntro;

    private void Start()
    {
        audioDevice = GetComponent<AudioSource>();
        instance = this;
        if (PlusStyledIntro)
        {
            mainMenu.GetComponent<IntroScreenManager>().enabled = false;
            mainMenu.SetActive(false);
            plusStyledIntroScreen.SetActive(true);
            InGameCursorController cursor = FindObjectOfType<InGameCursorController>();
            cursor.InstantiateCursor();
            cursor.graphicRaycaster = plusStyledIntroScreen.GetComponent<GraphicRaycaster>();
        }
        else
        {

        }
    }

    [Header("Core Items")]
    public GameObject mainMenu;
    public GameObject plusStyledIntroScreen;
    public static MenuCustomizer instance;
    public AudioClip mus_intro;
    public AudioSource audioDevice;
}
