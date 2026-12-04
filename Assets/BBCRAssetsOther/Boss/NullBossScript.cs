using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NullBossScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && canKill)
        {
            FindObjectOfType<PlayerScript>().gameOver = true;
        }
        if (other.CompareTag("Projectile") && other.GetComponent<ProjectileScript>().Thrown)
        {
            Destroy(other.gameObject);
            FindObjectOfType<GameControllerScript>().Damage();
        }
    }

    private void Update()
    {
        agent.SetDestination(FindObjectOfType<PlayerScript>().transform.position);
        foreach (WindowScript w in FindObjectsOfType<WindowScript>())
        {
            if (!w.broken)
            {
                if (Vector3.Distance(transform.position, w.transform.position) < 5)
                {
                    w.BreakWindow();
                }
            }
        }
    }

    public NavMeshAgent agent;

    public bool canKill;
}
