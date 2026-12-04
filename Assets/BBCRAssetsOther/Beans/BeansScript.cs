using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BeansScript : MonoBehaviour
{
    private NavMeshAgent agent;

    private bool chewing;

    private float cooldown;

    private AudioSource audioDevice;

    public AudioClip[] aud_chewing = new AudioClip[5]; // When Beans see the player.

    public AudioClip[] aud_skipping = new AudioClip[5]; // When Beans is wandering

    public AudioClip[] aud_spitSounds = new AudioClip[5]; // When Beans spit.

    public AudioClip[] aud_playerHit = new AudioClip[5]; // When the gum hits the player

    public AudioClip[] aud_npcHit = new AudioClip[5]; // When the gum hits the NPC

    public AudioClip aud_spit; // When Beans spit.

    public GameObject gumPrefab; // The prefab of the gum.

    public Sprite npcHitGumSprite; // The sprite when the gum hits the NPC

    public static Sprite spriteNPCGum; // This is for to get the sprite of the npcHitGumSprite.

    private GameObject gum; // The gum that will be used to modify the game object and store it.

    public Animator anim; // The sprite animator

    /*
    NOTE TO THE ANIMATION:
    IF THE ANIMATION IS TOO FAST, LOWER THE SAMPLES
    IF THE ANIMATION IS ALREADY PERFECT AT 60 SAMPLES, KEEP IT.
 
    IF THE ANIMATION IS TOO SLOW, RAISE THE SAMPLES
    */

    private void Start()
    {
        spriteNPCGum = npcHitGumSprite;
        agent = GetComponent<NavMeshAgent>(); // Gets the component
        audioDevice = GetComponent<AudioSource>(); // Gets the component
        if (audioDevice == null) // If the Audio Source is empty
        {
            audioDevice = gameObject.AddComponent<AudioSource>(); // Creates the audio source
            audioDevice.spatialBlend = 1f;
            audioDevice.maxDistance = 90f;
            audioDevice.minDistance = 20f;
            audioDevice.rolloffMode = AudioRolloffMode.Linear;
        }
        if (anim == null) // Is the animator empty?
        {
            anim = GetComponentInChildren<Animator>(); // Try to get the component on the children
        }
        Wander();
    }

    private void Update()
    {
        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        agent.isStopped = chewing;
        if (!chewing)
        {
            if (agent.velocity.magnitude <= 0.4f)
            {
                Wander();
            }
            if (agent.velocity.magnitude <= 1f)
            {
                anim.SetBool("Running", false);
            }
            else
            {
                anim.SetBool("Running", true);
            }
        }
        Vector3 direction = GameObject.Find("Player").transform.position - base.transform.position;
        RaycastHit raycastHit;
        if (Physics.Raycast(base.transform.position + Vector3.up * 2f, direction, out raycastHit, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) & raycastHit.transform.tag == "Player" & cooldown <= 0f)
        {
            cooldown = 30f;
            chewing = true;
            StartCoroutine(Spit());
        }
    }

    private void LateUpdate()
    {
        Transform player = GameObject.Find("Player").transform;
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
    }

    private void Wander()
    {
        AILocationSelectorScript wanderer = FindObjectOfType<AILocationSelectorScript>();
        wanderer.GetNewTargetHallway();
        agent.SetDestination(wanderer.transform.position);
        if (Random.Range(0f, 99f) >= 98f & !audioDevice.isPlaying)
        {
            audioDevice.PlayOneShot(aud_skipping[Random.Range(0, 4)]);
        }
    }

    private IEnumerator Spit()
    {
        audioDevice.Stop();
        audioDevice.PlayOneShot(aud_chewing[Random.Range(0, 4)]);
        anim.SetBool("Running", false);
        anim.SetTrigger("Chewing");
        yield return new WaitForSeconds(5f);
        Vector3 pos = transform.position;
        pos.y = gumPrefab.transform.position.y;
        gum = Object.Instantiate(gumPrefab, pos, transform.rotation);
        if (!gum.GetComponent<BsodaSparyScript>())
        {
            gum.AddComponent<BsodaSparyScript>();
            gum.GetComponent<BsodaSparyScript>().speed = 20f;
        }
        gum.name = "Gum";
        audioDevice.PlayOneShot(aud_spit);
        anim.SetTrigger("Spit");
        chewing = false;
        yield return new WaitForSecondsRealtime(1f);
        audioDevice.PlayOneShot(aud_spitSounds[Random.Range(0, 4)]);
        yield break;
    }

    public void SorryPlayer()
    {
        audioDevice.PlayOneShot(aud_playerHit[Random.Range(0, 4)]);
    }

    public void SorryNPC()
    {
        audioDevice.PlayOneShot(aud_npcHit[Random.Range(0, 4)]);//
    }
}