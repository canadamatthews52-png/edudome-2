using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class ToggleCustom : MonoBehaviour
{
    public bool isOn;
    public GameObject check;

    public bool playSound;
    public AudioClip toggleSound;

    private AudioSource audioDevice;

    public void Start()
    {
        audioDevice = GetComponent<AudioSource>();
        StartCoroutine(Wait());
        if (PlayerPrefs.GetInt("ToggleCustom_" + gameObject.name) == 1)
        {
            this.isOn = true;
        }
    }

    IEnumerator Wait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        
        this.check.SetActive(isOn);
    }

    public void Toggle()
    {
        if (playSound)
        {
            audioDevice.PlayOneShot(toggleSound);
        }
        isOn = !isOn;
        check.SetActive(isOn);
        if (isOn)
        {
            PlayerPrefs.SetInt("ToggleCustom_" + gameObject.name, 1);
        }
        else
        {
            PlayerPrefs.SetInt("ToggleCustom_" + gameObject.name, 0);
        }
    }
}
