using UnityEngine;

public class NumBallScript : MonoBehaviour
{
    private Transform player;

    [SerializeField] private int num;

    [SerializeField] private MathMachineScript mathMachine;
    private void Start()
    {
        player = GameObject.Find("Player").transform;
    }
    private void Update()
    {
        RaycastHit raycastHit;
        if (Vector3.Distance(base.transform.position, mathMachine.transform.position) >= 50f)
        {
            base.transform.position = Vector3.Lerp(base.transform.position, mathMachine.transform.position,Time.deltaTime);
        }
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out raycastHit))
            {
                if (raycastHit.transform.gameObject.Equals(this.transform.gameObject) & Vector3.Distance(this.player.position, base.transform.position) < 10f)
                {
                    mathMachine.Pickup(num, this.gameObject);
                }
            }
        }
    }
}
