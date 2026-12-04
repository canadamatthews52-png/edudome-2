using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DemoEventsManager : MonoBehaviour
{
    public FloodEventMgr floodEvent;

    public GameObject eventBG;

    public TMP_Text eventText;

    public string floodEventText;

    public string fogEventText;

    public string partyEventText;

    private AudioSource audioDevice;

    public AudioClip bell;

    public AudioClip fogAmbience;

    public GameObject officeTrigger;

    public GameObject itemTemplate;

    public AudioClip mus_party;

    public void StartEvents()
    {
        audioDevice = GetComponent<AudioSource>();
        StartCoroutine(EventMain());
    }

    IEnumerator EventMain()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(10,40));

            audioDevice.PlayOneShot(bell);

            yield return new WaitForSeconds(bell.length);

            eventBG.SetActive(true);

            StartCoroutine(EventBGDisappear());

            int index = UnityEngine.Random.Range(1,3);
            if (index == 1)
            {
                eventText.text = floodEventText;
                floodEvent.StartEvent();
                yield return new WaitForSeconds(UnityEngine.Random.Range(20, 80));
                floodEvent.StopEvent();
                GetComponent<GameControllerScript>().player.GetComponent<CharacterController>().enabled = true;
                GetComponent<GameControllerScript>().player.height = 4f;

                foreach (GameObject NPC in GameObject.FindGameObjectsWithTag("NPC"))
                {
                    NPC.transform.position = new Vector3(
                        NPC.transform.position.x,
                        2.017255f,
                        NPC.transform.position.z
                        );
                }
            }
            if (index == 2)
            {
                eventText.text = fogEventText;
                RenderSettings.fog = true;
                RenderSettings.fogColor = Color.white;
                RenderSettings.fogDensity = 0.07f;
                audioDevice.PlayOneShot(fogAmbience);
                yield return new WaitForSeconds(fogAmbience.length);
                RenderSettings.fog = false;
            }
            if (index == 3)
            {
                eventText.text = partyEventText;
                GameObject item = Instantiate(itemTemplate);
                item.transform.position = new Vector3
                    (
                        officeTrigger.transform.position.x,
                        4f,
                        officeTrigger.transform.position.z
                    );

                SpriteRenderer sr = item.transform.GetChild(0).GetComponent<SpriteRenderer>();
                PickupScript script = item.GetComponent<PickupScript>();

                script.gc = FindObjectOfType<GameControllerScript>();
                script.ID = UnityEngine.Random.Range(1, 10);

                Texture itemTexture = FindObjectOfType<GameControllerScript>().BigItemTextures[script.ID];
                Sprite itemSprite = Sprite.Create((Texture2D)itemTexture, new Rect(0, 0, itemTexture.width, itemTexture.height), new Vector2(0.5f, 0.5f), 100);
                sr.sprite = itemSprite;

                AudioSource audioDevice = officeTrigger.GetComponent<AudioSource>();
                audioDevice.PlayOneShot(mus_party);

                yield return new WaitForSeconds(mus_party.length);
            }
        }
    }

    IEnumerator EventBGDisappear()
    {
        yield return new WaitForSeconds(5);

        eventBG.SetActive(false);
    }
}
