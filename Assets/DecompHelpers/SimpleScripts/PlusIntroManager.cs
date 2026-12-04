using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlusIntroManager : MonoBehaviour
{
    public TMP_Text yourName;
    private AudioSource audioDevice;
    public AudioClip BAL_controls;
    public Button nameButton;
    public GameObject mainMenuDither;
    public GameObject myDither;
    bool activated2;
    bool activated;


    public void NameClicked()
    {
        if (!activated2 && yourName.text != string.Empty)
        {
            activated2 = true;
            activated = true;
            StartCoroutine(Controls());
        }
    }

    IEnumerator Controls()
    {
        nameButton.enabled = false;
        audioDevice.Stop();
        audioDevice.PlayOneShot(BAL_controls);
        yield return new WaitForSeconds(BAL_controls.length);
        DitherScript ds = gameObject.AddComponent<DitherScript>();
        ds.from = myDither;
        ds.to = mainMenuDither;
        ds.Transition();
        FindObjectOfType<InGameCursorController>().graphicRaycaster = mainMenuDither.transform.parent.GetComponent<GraphicRaycaster>();
        MenuCustomizer.instance.audioDevice.PlayOneShot(MenuCustomizer.instance.mus_intro);
    }

    private void Start()
    {
        yourName.text = string.Empty;
        audioDevice = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!activated)
        {
            foreach (KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode) && keyCode != KeyCode.Return)
                {
                    string keyString = keyCode.ToString();
                    bool isShiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

                    if (keyString.Length == 1)
                    {
                        if (!isShiftHeld)
                        {
                            keyString = keyString.ToLower();
                        }

                        yourName.text += keyString;
                    }
                    else if (keyCode == KeyCode.Space)
                    {
                        yourName.text += " ";
                    }
                    else if (keyCode == KeyCode.Backspace && yourName.text.Length > 0)
                    {
                        yourName.text = yourName.text.Substring(0, yourName.text.Length - 1);
                    }
                }
            }
        }

    }
}
