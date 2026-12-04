using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ButtonCounterScript : MonoBehaviour
{
    public TMP_Text Counter;
    public int Index;
    private AudioSource audioDevice;
    public AudioClip buttonPress;

    private void Start()
    {
        audioDevice = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact)) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit raycastHit, 10f) && raycastHit.transform.gameObject == transform.gameObject)
        {
            Index++;
            if (Index >= 10)
            {
                Index = 0;
            }
            audioDevice.PlayOneShot(buttonPress);
            Debug.Log(Index);
        }
        Counter.text = Index.ToString();
    }
}
