using UnityEngine.AI;
using UnityEngine;

public class WindowScript : MonoBehaviour
{
    public bool enableOffMeshScript;
    public bool broken;
    public MeshRenderer window_In;
    public MeshRenderer window_Out;
    public MeshCollider meshCollider_In;
    public MeshCollider meshCollider_Out;
    public Material window_Broken;

    public void BreakWindow()
    {
        if (!this.broken)
        {
            this.gameObject.GetComponent<AudioSource>().Play();
            this.window_In.material = this.window_Broken;
            this.window_Out.material = this.window_Broken;
            this.meshCollider_In.enabled = false;
            this.meshCollider_Out.enabled = false;
            this.broken = true;
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "NPC" & other.transform.name != "1st Prize" && this.enableOffMeshScript)
        {
            this.BreakWindow();
        }
    }

    public void Update()
    {
        if (this.broken)
        {
            this.gameObject.GetComponent<NavMeshObstacle>().enabled = false;
        }
        else
        {
            if (this.enableOffMeshScript)
            {
                this.gameObject.GetComponent<NavMeshObstacle>().enabled = false;
                this.gameObject.GetComponent<BoxCollider>().size = new Vector3(2f, 10f, 3f);
            }
            else
            {
                this.gameObject.GetComponent<NavMeshObstacle>().enabled = true;
                this.gameObject.GetComponent<BoxCollider>().size = new Vector3(6f, 10f, 3f);
            }
        }
    }
}
