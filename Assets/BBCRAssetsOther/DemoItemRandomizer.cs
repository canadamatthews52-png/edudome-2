using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoItemRandomizer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        gc = FindObjectOfType<GameControllerScript>();
        objects.SetActive(false);
        foreach (Transform spot in spots)
        {
            if (!spot.GetComponent<SpotTakenScript>().Taken)
            {
                spot.GetComponent<SpotTakenScript>().Taken = true;
                GameObject item = Instantiate(itemPrefab);

                item.transform.position = new Vector3(
                    spot.transform.position.x,
                    4f,
                    spot.transform.position.z
                );

                int itemID = UnityEngine.Random.Range(1, 10);
                item.GetComponent<PickupScript>().ID = itemID;
                item.GetComponent<PickupScript>().gc = gc;


                Texture itemTexture = gc.BigItemTextures[itemID];
                Sprite itemSprite = Sprite.Create((Texture2D)itemTexture, new Rect(0, 0, itemTexture.width, itemTexture.height), new Vector2(0.5f, 0.5f), 100);
                item.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = itemSprite;
            }
        }
    }

    private GameControllerScript gc;

    public GameObject itemPrefab;
    public Transform[] spots;

    public GameObject objects;
}
