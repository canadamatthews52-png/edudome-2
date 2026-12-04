using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000BE RID: 190
public class ExitButtonScript : MonoBehaviour
{
	public AudioSource audioDevice;
	public AudioClip BAL_ThanksForPlaying;

	public Animator mainMenuDither;
	// Token: 0x06000960 RID: 2400 RVA: 0x0002198E File Offset: 0x0001FD8E
	public void ExitGame()
	{
		StartCoroutine(ExitEnumerator());
	}

	public void RawExitGame()
	{
		Application.Quit();
	}

	IEnumerator ExitEnumerator()
	{
        		GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = false;

		Cursor.lockState = CursorLockMode.Locked;

        audioDevice.PlayOneShot(BAL_ThanksForPlaying);

		yield return new WaitForSecondsRealtime(BAL_ThanksForPlaying.length);

		mainMenuDither.SetTrigger("close");

		yield return new WaitForSecondsRealtime(0.8f);

        Application.Quit();
    }
}
