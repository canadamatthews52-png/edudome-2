using UnityEngine;

public class GlitchBaldloonScript : MonoBehaviour
{
    public float speed = 5f; // Speed at which the object moves

    private Vector3 direction;

    void Start()
    {
        // Generate a random direction
        direction = Random.insideUnitSphere;
        direction.y = 0; // Ensure movement is only in the XZ plane for 2D movement
        direction.Normalize(); // Normalize the direction to ensure consistent speed
    }

    void Update()
    {
        // Move the object in the random direction
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the collided object's name starts with "Wall"
        if (other.gameObject.name.StartsWith("Wall"))
        {
            other.transform.parent.gameObject.SetActive(false);

            // Destroy the object itself
            Destroy(gameObject);
        }
    }
}
