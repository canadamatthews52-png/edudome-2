using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorBaldiScript : MonoBehaviour
{
    private AudioQueueScript queueScript;

    // Tutor Baldi Voicelines
    public AudioClip BAL_OhHi; // "Oh, hi! Welcome to my schoolhouse!"

    // Tutor Baldi Prize Voiceline
    public AudioClip BAL_GetPrize1;
    public AudioClip BAL_GetPrize2;
    public AudioClip BAL_GetPrize3;
    public AudioClip BAL_GetPrize4;
    public AudioClip BAL_GetPrize5;
    public AudioClip BAL_GetPrize6;
    private void Start()
    {
        queueScript = GetComponent<AudioQueueScript>();
        queueScript.QueueAudio(BAL_OhHi);
    }

    public void Prize()
    {
        queueScript.QueueAudio(BAL_GetPrize1);
        if (PlayerPrefs.GetString("modeType") != "party")
        {
            queueScript.QueueAudio(BAL_GetPrize2);
        }
        queueScript.QueueAudio(BAL_GetPrize3);
        queueScript.QueueAudio(BAL_GetPrize4);
        queueScript.QueueAudio(BAL_GetPrize5);
        queueScript.QueueAudio(BAL_GetPrize6);

    }
}
