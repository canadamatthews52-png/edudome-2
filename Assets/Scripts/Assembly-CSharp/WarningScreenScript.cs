using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x0200009E RID: 158
public class WarningScreenScript : MonoBehaviour
{
	bool clicked = false;

    private void Start()
    {
		Cursor.visible = false;
		FindObjectOfType<CursorFollowScript>().GetComponent<Image>().enabled = false;
    }

    // Token: 0x060002EA RID: 746 RVA: 0x00011490 File Offset: 0x0000F690
    private void Update()
	{
		if (Input.anyKeyDown && !clicked)
		{
			clicked = true;
			StartCoroutine(ditherToMainMenu());
		}
		if (clicked)
		{
			if (GetComponent<AudioSource>().volume >= 0f)
			{
				GetComponent<AudioSource>().volume -= 1 * Time.deltaTime;
			}
		}
	}
	IEnumerator ditherToMainMenu()
	{
		menuAnimator.SetTrigger("close");
		yield return new WaitForSeconds(2f);
		SceneManager.LoadScene("MainMenu");
	}

	public Animator menuAnimator;
}