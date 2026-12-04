using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameCustomizer : MonoBehaviour
{
    public enum StaminometerType
    {
        Classic,
        FullGamePublicDemo,
        PlusOld,
        PlusNew,
        Circular,
    }

    public enum AmountOfItemSlots
    {
        _3,
        _5
    }

    public enum FloorStyle
    {
        Classic,
        Plus
    }

    public enum SchoolMusicType
    {
        Normal,
        Slowed,
        Off
    }

    public enum NullBossMusicType
    {
        MIDI,
        RawAudio,
        RawAudioFixedPitch
    }

    public enum NotebookCountStyle
    {
        PlusOld,
        PlusNew
    }

    [Tooltip("Choose the staminometer style.")]
    public StaminometerType _StaminometerType;
    [Tooltip("Choose the amount of inventory slots.")]
    public AmountOfItemSlots _AmountOfItemSlots;
    [Tooltip("Should the floor be Classic or Plus styled.")]
    public FloorStyle _FloorType;
    [Tooltip("School music type.")]
    public SchoolMusicType _SchoolMusicType;
    [Tooltip("Choose when the Null boss should use a MIDI or an audio file.")]
    public NullBossMusicType _NullBossMusicType;
    [Tooltip("Type of notebook counter.")]
    public NotebookCountStyle _NotebookCountStyle;
    [Tooltip("The audio file that plays when NullBossMusicType is RawAudio.")]
    public AudioClip NullBossMusicAudio;
    [Tooltip("Should the school shake during the boss.")]
    public bool SchoolShakeDuringBoss;
    [Tooltip("Should the vending machines have one use only. (Run out of goodness)")]
    public bool OneUseVendingMachines;
    [Tooltip("What should the notebook be named in the counter.")]
    public string NotebookName = "Notebooks";
    [Tooltip("Amount of notebooks to find.")]
    public int NotebookAmount = 7;
    [Tooltip("Should this NPC be enabled.")]
    public bool enableTutorBaldi = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enableBaldi = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enablePrincipal = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enable1stPrize = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enablePlaytime = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enableArtsAndCrafters = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enableBully = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enableGottaSweep = true;
    [Tooltip("Should this NPC be enabled.")]
    public bool enablePlaceface = false;
    [Tooltip("Can the player look up and down.")]
    public bool canLookUpAndDown = false;
    [Tooltip("The player's walk speed.")]
    public float playerWalkSpeed = 10f;
    [Tooltip("The player's run speed.")]
    public float playerRunSpeed = 16f;
    [Tooltip("Should the YCTP also have multiplication.")]
    public bool YCTP_UseMultiplication;
    [Tooltip("Should there be no YCTP when getting a notebook.")]
    public bool YCTP_NoYCTPEnabled;
    [Tooltip("Should the hang sound play.")]
    public bool ShouldHangSoundPlay;
    [Tooltip("Should Baldi say 'Ready or not, here I come!' when Baldi is enabled.")]
    public bool ShouldBaldiSayReadyOrNotOnActive;
    [Tooltip("Should the staminometer work like the Baldi's Basics Plus v0.6+ staminometer.\nThis works well if you have water fountains.")]
    public bool PlusStyledStaminometerAnimation;
    [Tooltip("Should FOV change when running.")]
    public bool FOVChangeWhenRunning;

    private void Start()
    {
        gc = FindObjectOfType<GameControllerScript>();
        instance = this;
        FindObjectOfType<PlayerScript>().walkSpeed = playerWalkSpeed;
        FindObjectOfType<PlayerScript>().runSpeed = playerRunSpeed;
        gc.useEmptyMachine = OneUseVendingMachines;
        if (_AmountOfItemSlots == AmountOfItemSlots._5)
        {
            int[] tempItem = new int[5];
            gc.item = tempItem;

            gc.itemSlotBgs[0].gameObject.SetActive(true);
            gc.itemSlotBgs[1].gameObject.SetActive(true);

            gc.itemSlotBgs[0].color = Color.red;
            gc.itemSlotBgs[2].color = Color.white;
            ItemSlots_.texture = ItemSlots5;
        }
        else if (_AmountOfItemSlots == AmountOfItemSlots._3)
        {
            RawImage[] tempItemSlot = new RawImage[3];
            tempItemSlot[0] = gc.itemSlot[2];
            tempItemSlot[1] = gc.itemSlot[3];
            tempItemSlot[2] = gc.itemSlot[4];

            gc.itemSlot = tempItemSlot;

            Image[] tempItemSlotBG = new Image[3];
            tempItemSlotBG[0] = gc.itemSlotBgs[2];
            tempItemSlotBG[1] = gc.itemSlotBgs[3];
            tempItemSlotBG[2] = gc.itemSlotBgs[4];

            gc.itemSlotBgs = tempItemSlotBG;
        }
        if (_FloorType == FloorStyle.Classic)
        {
            foreach (Material m in floorMats)
            {
                m.mainTextureScale = Vector2.one * 2f;
            }
        }
        else if (_FloorType == FloorStyle.Plus)
        {
            foreach (Material m in floorMats)
            {
                m.mainTextureScale = Vector2.one;
            }
        }
        foreach (Slider staminometer in Staminometers)
        {
            staminometer.gameObject.SetActive(false);
        }
        switch (_StaminometerType)
        {
            case StaminometerType.Classic:
                Staminometers[0].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[0];
                break;
            case StaminometerType.FullGamePublicDemo:
                Staminometers[1].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[1];
                break;
            case StaminometerType.PlusOld:
                Staminometers[2].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[2];
                break;
            case StaminometerType.PlusNew:
                Staminometers[3].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[3];
                break;
            case StaminometerType.Circular:
                Staminometers[4].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[4];
                break;
            default:
                Staminometers[3].gameObject.SetActive(true);
                FindObjectOfType<PlayerScript>().staminaBar = Staminometers[3];
                Debug.Log("Unrecognized staminometer type!");
                break;
        }
        switch (_SchoolMusicType)
        {
            case SchoolMusicType.Normal:
                {
                    break;
                }
            case SchoolMusicType.Slowed:
                {
                    gc.schoolMusic.pitch = 0.7f;
                    break;
                }
            case SchoolMusicType.Off:
                {
                    gc.schoolMusic.volume = 0f;
                    break;
                }
        }
        if (_NotebookCountStyle == NotebookCountStyle.PlusNew)
        {
            gc.notebookCount.gameObject.SetActive(false);
            plusNewNotebookCounter.SetActive(true);
            gc.notebookCount = notebookCounterMain;
        }
        if (YCTP_NoYCTPEnabled)
        {
            foreach (NotebookScript n in FindObjectsOfType<NotebookScript>())
            {
                n.noMath = true;
            }
        }
        if (ShouldBaldiSayReadyOrNotOnActive)
        {
            gc.baldiScrpt.GetComponent<AudioSource>().clip = BAL_ReadyOrNot;
            gc.baldiScrpt.GetComponent<AudioSource>().playOnAwake = true;
        }
    }

    [Header("Core Items")]
    [SerializeField]
    private Slider[] Staminometers;
    private GameControllerScript gc;
    [SerializeField]
    private Texture2D ItemSlots5;
    [SerializeField]
    private RawImage ItemSlots_;
    [SerializeField]
    private Material[] floorMats;
    [SerializeField]
    private GameObject plusNewNotebookCounter;
    [SerializeField]
    private TMP_Text notebookCounterMain;
    [SerializeField]
    public Animator plusNewNotebookAnimator;
    [SerializeField]
    public AudioClip BAL_ReadyOrNot;
    [SerializeField]
    public AudioClip notebookCollectSoundPlusNew;
    public static GameCustomizer instance;
}