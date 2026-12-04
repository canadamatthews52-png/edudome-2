using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public class GameEventsManager : MonoBehaviour
{
    public static GameEventsManager Instance;

    public UnityEvent DoorOpen;
    public UnityEvent DoorClose;
    public UnityEvent DoorRattle;

    public UnityEvent SwingingDoorOpen;

    public UnityEvent BaldiSlap;
    public UnityEvent GotDetention;

    public UnityEvent SpoopModeActivated;
    public UnityEvent FinaleModeActivated;

    private void Start()
    {
        Instance = this;
    }
}
