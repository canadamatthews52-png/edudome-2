using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingBallon : MonoBehaviour //Because of this script, numberballons can fly out of the class boundaries. Great translation (No).
{
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        ChangeBallonDirection();
    }

    private void Update()
    {
        if (rb.velocity.magnitude <= 0)
        {
            ChangeBallonDirection();
        }
        rb.velocity = direction * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        direction = Vector3.Reflect(direction, collision.contacts[0].normal);
    }

    private void ChangeBallonDirection()
    {
        direction.x = Random.Range(-1f, 1f);
        direction.z = Random.Range(-1f, 1f);
        direction = direction.normalized;
    }

    private Rigidbody rb;
    private Vector3 direction;
    [SerializeField]
    private float speed = 4;
}