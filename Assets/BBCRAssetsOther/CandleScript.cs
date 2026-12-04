using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CandleScript : MonoBehaviour
{
    public Transform player;

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact)) && Time.timeScale != 0f & Vector3.Distance(this.player.position, base.transform.position) < 100f)
        {
            Ray ray = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
            RaycastHit raycastHit;
            if (Physics.Raycast(ray, out raycastHit) && (raycastHit.transform.CompareTag("Candle")))
            {
                FindObjectOfType<GameControllerScript>().PartyActivateGlitchSchool();
                GetComponent<CandleScript>().enabled = false;
            }
        }
    }
}
