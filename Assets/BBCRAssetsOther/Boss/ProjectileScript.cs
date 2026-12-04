using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ProjectileScript : MonoBehaviour
{
    private PlayerScript player;

    private GameObject cm;

    public bool pickedUp;

    public bool Thrown;

    private void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<PlayerScript>();
        cm = GameObject.FindWithTag("MainCamera");
        base.GetComponent<BsodaSparyScript>().enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !this.Thrown && !this.pickedUp && !player.holdingProjectile)
        {
            this.pickedUp = true;
            player.holdingProjectile = true;
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && this.pickedUp && !this.Thrown)
        {
            this.Thrown = true;
            GetComponent<BsodaSparyScript>().enabled = true;
            player.holdingProjectile = false;
        }
    }

    private void LateUpdate()
    {
        if (this.pickedUp && !this.Thrown)
        {
            if (!Input.GetButton("Look Behind"))
            {
                base.transform.position = this.player.transform.position + this.player.transform.forward * 3f + Vector3.up * -2f;
                base.transform.rotation = this.cm.transform.rotation;
            }
            else
            {
                base.transform.position = this.player.transform.position + this.player.transform.forward * -3f + Vector3.up * -2f;
                base.transform.rotation = this.cm.transform.rotation;
            }
        }
    }
}
