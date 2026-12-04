using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor;
using UnityEngine;

public class MathMachineScript : MonoBehaviour
{
    private BaldiScript bs;
    private GameControllerScript gc;

    private GameObject disabled;

    [SerializeField] private int num1;
    [SerializeField] private int sign;
    [SerializeField] private int num3;

    [SerializeField] private int correct = -1;
    [SerializeField] private AudioClip gen;
    [SerializeField] private AudioClip[] praise;
    [SerializeField] private AudioClip pop;
    [SerializeField] private AudioClip err;

    [SerializeField] private AudioSource audioSource;

    public MeshRenderer meshRenderer;

    public Material right;
    public Material wrong;
    public Material normal;

    public bool won;

    private Transform player;

    [SerializeField] private TextMeshPro text1;
    [SerializeField] private TextMeshPro textsign;
    [SerializeField] private TextMeshPro text3;
    [SerializeField] private TextMeshPro text4;

    [SerializeField] private GameObject prize;

    [SerializeField] private GameObject[] balls;

    private float cooldown;

    public bool startNotebooks;

    private bool hasLost;

    public bool bonusMode;

    public void Pickup(int num, GameObject gameObject)
    {
        try
        {
            disabled.SetActive(true);
            disabled.transform.position = gameObject.transform.position;
        }
        catch { }
        disabled = gameObject;
        gameObject.SetActive(false);
        gc.isHoldingBall = true;
        gc.numOfBall = num;
    }

    public void GetNewProblem()
    {
        this.num1 = UnityEngine.Random.Range(0, 9);//Pick a random number between 0 and 9
        this.num3 = UnityEngine.Random.Range(0, 9);//Pick a random number between 0 and 9
        this.sign = UnityEngine.Random.Range(0, 1);// Picks a random sign (addition) or (subtraction)
        text1.text = num1.ToString();
        text3.text = num3.ToString();
        switch (this.sign)
        {
            case 0:
                textsign.text = "+"; correct = num1 + num3; break;
            default:
                textsign.text = "-"; correct = num1 - num3; break;
        }
        correct = num1 + num3;
    }

    private void Start()
    {
        player = FindObjectOfType<PlayerScript>().transform;
        gc = FindObjectOfType<GameControllerScript>(); 
        GetNewProblem();
        while (correct < 0 || correct > 9)
        {
            GetNewProblem();
        }

    }

    private void Update()
    {
        try
        {
            bs = GameObject.Find("Baldi").GetComponent<BaldiScript>();
        }
        catch { }
        if (Vector3.Distance(base.transform.position, player.position)> 50f && gc.isHoldingBall && disabled != null)
        {
            disabled.SetActive(true);
            disabled = null;
            gc.isHoldingBall = false;
        }
        if (Input.GetKeyDown(KeyCode.Q) && gc.isHoldingBall && disabled != null)
        {
            disabled.SetActive(true);
            disabled.transform.position = player.position + player.GetComponent<PlayerScript>().transform.forward * 2.5f;
            disabled = null;
            gc.isHoldingBall = false;
        }
        if (Input.GetMouseButtonDown(0) && gc.isHoldingBall)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit raycastHit;
            if (Physics.Raycast(ray, out raycastHit))
            {
                if (raycastHit.transform.gameObject.Equals(this.transform.gameObject) & Vector3.Distance(this.player.position, base.transform.position) < 10f)
                {
                    if (gc.numOfBall == correct)
                    {
                        StartCoroutine(Win());
                    }
                    else
                    {
                        StartCoroutine(Lose());
                    }
                }
            }
        }
        if (cooldown > 0)
        {
            text1.text = Mathf.RoundToInt(UnityEngine.Random.Range(0f, 9f)).ToString();
            text3.text = Mathf.RoundToInt(UnityEngine.Random.Range(0f, 9f)).ToString();
            if (Mathf.RoundToInt(UnityEngine.Random.Range(0f, 1f)) == 0) { textsign.text = "+"; }
            else { textsign.text = "-";}
            cooldown -= Time.deltaTime;
        }
        else if (cooldown < 0 & !won)
        {
            text1.text = num1.ToString();
            text3.text = num3.ToString();
            switch (this.sign)
            {
                case 0:
                    textsign.text = "+"; correct = num1 + num3; break;
                default:
                    textsign.text = "-"; correct = num1 - num3; break;
            }
        }
        if (gc.notebooks >= 1 && startNotebooks && !won)
        {
            text1.text = Mathf.RoundToInt(UnityEngine.Random.Range(0f, 9f)).ToString();
            text3.text = Mathf.RoundToInt(UnityEngine.Random.Range(0f, 9f)).ToString();
            if (Mathf.RoundToInt(UnityEngine.Random.Range(0f, 1f)) == 0) { textsign.text = "+"; }
            else { textsign.text = "-"; }

            text4.gameObject.SetActive(true);

            if (Mathf.RoundToInt(UnityEngine.Random.Range(0f, 1f)) == 0) { text4.text = "?"; }
            else { text4.text = "!"; }

            correct = (int)11.1;
        }
    }

    public IEnumerator Win()
    {
        if (!won & !hasLost & cooldown <= 0)
        {
            if (this.gc.notebooks == 0 & !this.gc.spoopMode)
            {
                this.gc.quarter.SetActive(true);
                this.gc.tutorBaldi.GetComponent<TutorBaldiScript>().Prize();
            }
            if (this.gc.notebooks == 1 & !this.gc.spoopMode)
            {
                this.gc.ActivateSpoopMode();
                this.gc.baldiScrpt.Hear(transform.position,1f);
            }
            if (this.gc.notebooks >= 1)
            {
                this.gc.baldiScrpt.GetAngry(1f);
            }
            gc.isHoldingBall = false; 
            disabled = null;
            won = true;
            meshRenderer.material = right;
            audioSource.PlayOneShot(gen);
            if (gc.baldiScrpt.isActiveAndEnabled)
            {
                StartCoroutine(BaldiPraiseEnuemerator());
                IEnumerator BaldiPraiseEnuemerator()
                {
                    gc.baldi.gameObject.name = "FriendlyBaldi";
                    gc.baldi.GetComponent<BaldiScript>().enabled = false;
                    gc.baldi.transform.GetChild(0).GetComponent<Animator>().enabled = false;
                    gc.baldi.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = gc.FriendlyBaldiSprite;
                    AudioClip praiseChosen = praise[Random.Range(0, praise.Length)];
                    gc.baldi.GetComponent<AudioSource>().PlayOneShot(praiseChosen);
                    yield return new WaitForSeconds(5f);
                    gc.baldi.gameObject.name = "Baldi";
                    gc.baldi.GetComponent<BaldiScript>().enabled = true;
                    gc.baldi.transform.GetChild(0).GetComponent<Animator>().enabled = true;
                    gc.baldi.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = gc.OriginBaldiSlapSprite;
                }
            }
            if (!bonusMode)
            {
                prize.SetActive(true);
            }
            else
            {
                FindObjectOfType<GameControllerScript>().demo_MM_BonusAnswered++;
                this.text1.text = FindObjectOfType<GameControllerScript>().demo_MM_BonusAnswered.ToString();
                this.textsign.text = "/";
                this.text3.text = "7";
            }
            text4.gameObject.SetActive(true);
            text4.text = correct.ToString();
            foreach (GameObject ball in balls)
            {
                audioSource.PlayOneShot(pop);
                ball.SetActive(false);
                yield return new WaitForSeconds(0.2f);
            }
        }

    }

    public IEnumerator Lose()
    {
        if (!won & cooldown <= 0)
        {
            try
            {
                bs.GetTempAngry(0.25f);
            }
            catch
            {
                //Nothing
            }
            gc.isHoldingBall = false;
            disabled = null;
            hasLost = true;
            meshRenderer.material = wrong;
            audioSource.PlayOneShot(err);
            prize.SetActive(true);
            text4.gameObject.SetActive(true);
            text4.text = correct.ToString();
            if (!gc.spoopMode)
            {
                gc.ActivateSpoopMode();
            }
            if (this.gc.notebooks >= 1)
            {
                this.gc.baldiScrpt.GetAngry(1f);
                StartCoroutine(baldiHear());
                IEnumerator baldiHear()
                {
                    yield return new WaitForSeconds(0.1f);
                    this.gc.baldiScrpt.Hear(FindObjectOfType<PlayerScript>().transform.position, 25f);
                }
            }
            foreach (GameObject ball in balls)
            {
                audioSource.PlayOneShot(pop);
                ball.SetActive(false);
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}
