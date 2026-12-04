using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(AudioSource))]
public class SliderCustom : MonoBehaviour
{
    public Image[] SliderElements;
    public int value;
    private int sliderIndex;

    public Sprite barHighlighted;
    public Sprite barUnHighlighted;

    public bool playSound;
    public AudioClip sliderSound;

    private AudioSource audioDevice;
    // Start is called before the first frame update
    public void Start()
    {
        audioDevice = GetComponent<AudioSource>();
        if (PlayerPrefs.HasKey("SliderCustom_" + gameObject.name))
        {
            value = PlayerPrefs.GetInt("SliderCustom_" + gameObject.name);
        }
    }

    // Update is called once per frame
    public void Update()
    {
        UpdateSlider();
    }

    public void Add()
    {
        if (!(value == SliderElements.Length))
        {
            value++;
        }
        UpdateSlider();

        if (playSound)
        {
            audioDevice.PlayOneShot(sliderSound);
        }
    }

    public void Subtract()
    {
        if (value != 0)
        {
            value--;
        }
        UpdateSlider();

        if (playSound)
        {
            audioDevice.PlayOneShot(sliderSound);
        }
    }

    public void UpdateSlider()
    {
        PlayerPrefs.SetInt("SliderCustom_" + gameObject.name, value);
        sliderIndex = 0;
        foreach (Image element in SliderElements)
        {
            sliderIndex++;
            if (sliderIndex >= value + 1)
            {
                element.sprite = barUnHighlighted;
            }
            else
            {
                element.sprite = barHighlighted;
            }
        }
    }
}
