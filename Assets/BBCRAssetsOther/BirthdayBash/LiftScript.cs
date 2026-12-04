using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftScript : MonoBehaviour
{
    bool isLifted;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isLifted)
        {
            isLifted = true;
            FindObjectOfType<GameControllerScript>().PartyLift();
        }
    }
}
