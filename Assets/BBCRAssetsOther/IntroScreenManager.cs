using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IntroScreenManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        delay = 1.5f;
        if (!FindObjectOfType<MenuCustomizer>().PlusStyledIntro)
        {
            audioDevice.PlayOneShot(mus_intro);
            animator.speed = 0.5f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDone)
        {
            if (delay >= 0f)
            {
                delay -= 1f * Time.deltaTime;
            }
            else
            {
                audioDevice.PlayOneShot(BAL_MainMenu);
                cursor.InstantiateCursor();
                animator.speed = 1.0f;
                isDone = true;
            }
        }
    }

    public Animator animator;
    public InGameCursorController cursor;

    float delay;
    bool isDone;

    public GameObject optionsMenu;

    public AudioClip BAL_MainMenu;

    public AudioClip mus_intro;

    public AudioSource audioDevice;
}
