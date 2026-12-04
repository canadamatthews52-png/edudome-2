using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class NullLightsScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(LightsRandomizer());
    }

    IEnumerator LightsRandomizer()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f);

            AILocationSelectorScript loc = FindObjectOfType<AILocationSelectorScript>();
            int id = UnityEngine.Random.Range(0, loc.newLocation.Length);
            Vector3 newPos = loc.newLocation[id].position;

            transform.position = new Vector3(newPos.x,transform.position.y,newPos.z);
        }
    }
}
