using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VendingMachineScript : MonoBehaviour
{
    public bool usedUp;
    public Material normalMaterial;
    public Material usedMaterial;
    public Material sideMaterial;
    public MeshRenderer front;
    public MeshRenderer left;
    public MeshRenderer right;
    public int ID;
    // Update is called once per frame

    public void Get()
    {
        if (!usedUp)
        {
            if (GameControllerScript.instance.useEmptyMachine)
            {
                usedUp = true;
                front.material = usedMaterial;
                gameObject.tag = "CustomEmptyVendingMachine";
            }
        }
    }
}
