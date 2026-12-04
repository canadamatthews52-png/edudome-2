using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class NPC_Custom : MonoBehaviour
{
    public float cooldown = 1f;
    public float targetPlayerCooldown = 0f;
    private NavMeshAgent agent;
    private AILocationSelectorScript wanderer;
    private bool playerSeen;
    public Transform player;
    [Header("Customizable Features")]
    public bool ChasePlayerOnSeen;
    public bool WanderOnPlayerTouch;
    public UnityEvent EventOnPlayerTouch;

    private void Start()
    {
        wanderer = FindObjectOfType<AILocationSelectorScript>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }
        if (targetPlayerCooldown > 0f)
        {
            targetPlayerCooldown -= Time.deltaTime;
        }
        if (ChasePlayerOnSeen)
        {
            Vector3 direction = this.player.position - base.transform.position;
            RaycastHit raycastHit;
            if (Physics.Raycast(base.transform.position, direction, out raycastHit, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) & raycastHit.transform.CompareTag("Player") && targetPlayerCooldown <= 0f)
            {
                this.playerSeen = true; 
                this.TargetPlayer();
            }
            else if (this.playerSeen & this.cooldown <= 0f)
            {
                this.playerSeen = false; 
                this.Wander();
            }
            else if (this.agent.velocity.magnitude <= 1f & this.cooldown <= 0f)
            {
                this.Wander();
            }
        }
        else
        {
            if (agent.velocity.magnitude <= 1f && cooldown <= 0f)
            {
                Wander();
            }
        }
    }

    private void TargetPlayer()
    {
        this.agent.SetDestination(this.player.position); //Set it's destination to the player
        this.cooldown = 1f;
    }

    private void Wander()
    {
        wanderer.GetNewTarget();
        Transform t = wanderer.transform;
        agent.SetDestination(t.position);
        cooldown = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (targetPlayerCooldown <= 0f)
        {
            if (other.CompareTag("Player"))
            {
                if (WanderOnPlayerTouch)
                {
                    this.targetPlayerCooldown = 15f;
                    this.Wander();
                }
                Debug.Log(gameObject.name + " Touched Player!");
                EventOnPlayerTouch.Invoke();
            }
        }
    }
}
