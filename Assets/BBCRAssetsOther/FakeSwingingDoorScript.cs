using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FakeSwingingDoorScript : MonoBehaviour
{
    float openTime;

    public Material openMat;
    public Material closeMat;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            openTime = 3f;
            GetComponent<MeshRenderer>().material = openMat;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            openTime = 3f;
            GetComponent<MeshRenderer>().material = openMat;
        }
    }



    private void Update()
    {
        if (openTime >= 0f)
        {
            openTime -= 1f * Time.deltaTime;
        }
        else
        {
            GetComponent<MeshRenderer>().material = closeMat;
        }
    }
}
