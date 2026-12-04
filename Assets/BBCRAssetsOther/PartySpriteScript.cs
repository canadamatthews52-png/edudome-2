using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartySpriteScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.GetString("modeType") == "party")
        {
            if (GetComponent<SpriteRenderer>() != null)
            {
                GetComponent<SpriteRenderer>().sprite = partySprite;
                Debug.Log("Success Change Sprite For: " + transform.parent.name);
            }
            else
            {
                Debug.Log("Success Not Change Sprite For: " + transform.parent.name);
            }
        }
    }

    public Sprite partySprite;
}
