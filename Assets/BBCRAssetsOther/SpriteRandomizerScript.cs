using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteRandomizerScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int num = UnityEngine.Random.Range(0,sprites.Length);
        GetComponent<SpriteRenderer>().sprite = sprites[num];
    }

    public Sprite[] sprites;
}
