using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000081 RID: 129
public class InGameCursorController : MonoBehaviour
{
    // Token: 0x060002BA RID: 698 RVA: 0x00019E14 File Offset: 0x00018014
    private void Start()
    {
        if (this.instantiateOnStart)
        {
            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.inGameCursorPre, this.mainMenuCanvas.transform);
            this.savingInGameCursor = gameObject;
            if (!PlayerPrefs.HasKey("CursorSensitivity"))
            {
                PlayerPrefs.SetInt("CursorSensitivity", 2);
            }
            if (hideOnStart)
            {
                this.savingInGameCursor.GetComponent<Image>().enabled = false;
            }
        }
    }

    // Token: 0x060002BB RID: 699 RVA: 0x00019E64 File Offset: 0x00018064
    private void Update()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (this.savingInGameCursor != null && this.savingInGameCursor.activeSelf)
        {
            if (SceneManager.GetActiveScene().name == "School")
            {
                if (!FindObjectOfType<GameControllerScript>().learningActive &&
                    !FindObjectOfType<GameControllerScript>().gamePaused)
                {
                    this.savingInGameCursor.transform.localPosition = Vector2.zero;
                }
                else
                {
                    this.position.x = Mathf.Clamp(this.position.x + Input.GetAxis("CursorMovementX") * ((PlayerPrefs.GetInt("SliderCustom_CursorSensitivity") + 1) / 2f), this.minRange.x, this.maxRange.x);
                    this.position.y = Mathf.Clamp(this.position.y + Input.GetAxis("CursorMovementY") * ((PlayerPrefs.GetInt("SliderCustom_CursorSensitivity") + 1) / 2f), this.minRange.y, this.maxRange.y);
                    this.localPosition.x = (float)Mathf.RoundToInt(this.position.x);
                    this.localPosition.y = (float)Mathf.RoundToInt(this.position.y);
                    this.savingInGameCursor.transform.localPosition = this.localPosition;
                }
            }
            else
            {
                this.position.x = Mathf.Clamp(this.position.x + Input.GetAxis("CursorMovementX") * ((PlayerPrefs.GetInt("SliderCustom_CursorSensitivity") + 1) / 2f), this.minRange.x, this.maxRange.x);
                this.position.y = Mathf.Clamp(this.position.y + Input.GetAxis("CursorMovementY") * ((PlayerPrefs.GetInt("SliderCustom_CursorSensitivity") + 1) / 2f), this.minRange.y, this.maxRange.y);
                this.localPosition.x = (float)Mathf.RoundToInt(this.position.x);
                this.localPosition.y = (float)Mathf.RoundToInt(this.position.y);
                this.savingInGameCursor.transform.localPosition = this.localPosition;
            }
            this.pointerEventData = new PointerEventData(this.eventSystem);
            this.pointerEventData.position = RectTransformUtility.WorldToScreenPoint(this.c, this.savingInGameCursor.transform.position);
            this.results.Clear();
            this.graphicRaycaster.Raycast(this.pointerEventData, this.results);
            if (savingInGameCursor.GetComponent<Image>().enabled)
            {
                foreach (RaycastResult raycastResult in this.results)
                {
                    this._button = raycastResult.gameObject.GetComponent<Button>();
                    this._buttonHighlighter = raycastResult.gameObject.GetComponent<ButtonHighlighter>();
                    this._buttonPresser = raycastResult.gameObject.GetComponent<ButtonPresser>();
                    this._buttonMode = raycastResult.gameObject.GetComponent<ButtonMode>();
                    this._buttonAnimation = raycastResult.gameObject.GetComponent<ButtonAnimation>();
                    this._buttonAnswerSelection = raycastResult.gameObject.GetComponent<AnswerColorSelectionScript>();
                    this._Scroll = raycastResult.gameObject.GetComponent<Scrollbar>();
                    this._inputField = raycastResult.gameObject.GetComponent<TMP_InputField>();
                    if (this._button != null && this._button.enabled)
                    {
                        this._button.Select();
                        if (this._button.name == "PauseQuitYes" && PlayerPrefs.GetString("modeType") == "null")
                        {
                            FindObjectOfType<GameControllerScript>().UnpauseGame();
                            FindObjectOfType<GameControllerScript>().Pauseable = false;
                            FindObjectOfType<PlayerScript>().gameOver = true;
                        }
                        if (this._buttonHighlighter != null)
                        {
                            this._buttonHighlighter.Highlight();
                        }
                        if (this._buttonMode != null)
                        {
                            this._buttonMode.ModeHighlight();
                        }
                        if (this._buttonAnimation != null)
                        {
                            this._buttonAnimation.HighlightAnimation();
                        }
                        if (this._buttonAnswerSelection != null)
                        {
                            this._buttonAnswerSelection.Highlight();
                        }
                        if (Input.GetButtonDown("MouseSubmit"))
                        {
                            this._button.onClick.Invoke();
                            if (this._buttonPresser != null)
                            {
                                this._buttonPresser.PressForHold();
                            }
                            Debug.Log("Button clicked.");
                        }
                        if (Input.GetButtonUp("MouseSubmit") & this._buttonPresser != null)
                        {
                            this._buttonPresser.UnHold();
                            Debug.Log("Button held.");
                        }
                    }
                    if (this._Scroll != null && this._Scroll.enabled)
                    {
                        this._Scroll.Select();
                        if (this._buttonHighlighter != null)
                        {
                            this._buttonHighlighter.Highlight();
                        }
                        if (this._buttonMode != null)
                        {
                            this._buttonMode.ModeHighlight();
                        }
                        if (this._buttonAnimation != null)
                        {
                            this._buttonAnimation.HighlightAnimation();
                        }
                        if (this._buttonAnswerSelection != null)
                        {
                            this._buttonAnswerSelection.Highlight();
                        }
                        if (Input.GetButtonDown("MouseSubmit"))
                        {
                            if (this._buttonPresser != null)
                            {
                                this._buttonPresser.PressForHold();
                            }
                            Debug.Log("Button clicked.");
                        }
                        if (Input.GetButtonUp("MouseSubmit") & this._buttonPresser != null)
                        {
                            this._buttonPresser.UnHold();
                            Debug.Log("Button held.");
                        }
                    }
                }
            }
        }
    }

    // Token: 0x060002BC RID: 700 RVA: 0x0001A26C File Offset: 0x0001846C
    public void InstantiateCursor()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.inGameCursorPre, this.mainMenuCanvas.transform);
        this.savingInGameCursor = gameObject;
    }

    // Token: 0x040004D6 RID: 1238
    public GameObject inGameCursorPre;

    // Token: 0x040004D7 RID: 1239
    public GameObject savingInGameCursor;

    // Token: 0x040004D8 RID: 1240
    public GameObject mainMenuCanvas;

    // Token: 0x040004D9 RID: 1241
    public Vector2 initPosition;

    // Token: 0x040004DA RID: 1242
    private Vector3 localPosition;

    // Token: 0x040004DB RID: 1243
    public Vector2 position;

    // Token: 0x040004DC RID: 1244
    public Vector2 minRange;

    // Token: 0x040004DD RID: 1245
    public Vector2 maxRange;

    // Token: 0x040004DE RID: 1246
    private PointerEventData pointerEventData;

    // Token: 0x040004DF RID: 1247
    public EventSystem eventSystem;

    // Token: 0x040004E0 RID: 1248
    private List<RaycastResult> results = new List<RaycastResult>();

    // Token: 0x040004E1 RID: 1249
    private Button _button;

    // Token: 0x040004E2 RID: 1250
    private ButtonHighlighter _buttonHighlighter;

    // Token: 0x040004E3 RID: 1251
    private ButtonAnimation _buttonAnimation;

    // Token: 0x040004E4 RID: 1252
    private ButtonPresser _buttonPresser;

    // Token: 0x040004E5 RID: 1253
    private ButtonMode _buttonMode;

    // Token: 0x040004E6 RID: 1254
    private Scrollbar _Scroll;

    private TMP_InputField _inputField;

    // Token: 0x040004E7 RID: 1255
    private AnswerColorSelectionScript _buttonAnswerSelection;

    // Token: 0x040004E8 RID: 1256
    private Camera c;

    // Token: 0x040004E9 RID: 1257
    public GraphicRaycaster graphicRaycaster;

    // Token: 0x040004EA RID: 1258
    public bool instantiateOnStart;

    public bool hideOnStart;
}
