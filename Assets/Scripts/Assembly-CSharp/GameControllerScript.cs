using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FluidMidi;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.ComponentModel;
using UnityEngine.XR;
using UnityEngine.AI;
using DecompileTools;

// Token: 0x020000C0 RID: 192
public class GameControllerScript : MonoBehaviour
{
    public Image numBallImage;
    public Sprite[] numBalls;
    public int numOfBall;
    public bool isHoldingBall;

    public Material BSODA_CrazyItem;
	public Material Zesty_CrazyItem;

	public static GameControllerScript instance;
	// Token: 0x06000964 RID: 2404 RVA: 0x00021AC4 File Offset: 0x0001FEC4
	private void Start()
	{
		instance = this;
		gc = FindObjectOfType<GameCustomizer>();
		RealFOV = Camera.main.fieldOfView;
		maxNotebooks = gc.NotebookAmount;
		if (!gc.enableTutorBaldi)
		{
			baldiTutor.SetActive(false);
		}
		this.cullingMask = this.PlayerCamera.cullingMask; // Changes cullingMask in the Camera
		this.audioDevice = base.GetComponent<AudioSource>(); //Get the Audio Source
		this.audioQueue = base.GetComponent<AudioQueueScript>(); //Get the Audio Source
		this.mode = PlayerPrefs.GetString("CurrentMode"); //Get the current mode
		if (this.mode == "endless") //If it is endless mode
		{
			this.baldiScrpt.endless = true; //Set Baldi use his slightly changed endless anger system
			this.AAC.endless = true; //Set Arts & Crafter anger to be infinite
		}
		string modeType = PlayerPrefs.GetString("modeType");

        if (modeType == "party")
		{
			GameObject[] items = GameObject.FindGameObjectsWithTag("Item");
			foreach (GameObject item in items)
			{
				if (item.name.StartsWith("Pickup_") && !item.name.StartsWith("Pickup_Present"))
				{
					GameObject present = Instantiate(PresentPrefab);
					present.transform.position = item.transform.position;
					present.name = "Pickup_Present";
					present.GetComponent<PickupScript>().ID = UnityEngine.Random.Range(1,10);
					present.GetComponent<PickupScript>().gc = GetComponent<GameControllerScript>();

					present.active = item.active;
					Destroy(item);
				}
			}

			tutorBaldi.GetComponent<AudioQueueScript>().ClearAudioQueue();
			tutorBaldi.Stop();
			tutorBaldi.clip = BAL_OhHiParty;
			tutorBaldi.Play();

			baldiTutor.transform.GetChild(0).GetComponent<Animator>().SetTrigger("partyWave");

			GameObject[] vendMachines = GameObject.FindGameObjectsWithTag("VendingMachine");
			foreach (GameObject machine in vendMachines)
			{
				MeshRenderer meshRenderer = machine.transform.GetChild(0).GetComponent<MeshRenderer>();
                if (machine.name.StartsWith("BSODA"))
				{
					meshRenderer.material = BSODA_CrazyItem;
				}
				else if (machine.name.StartsWith("Zesty"))
				{
					meshRenderer.material = Zesty_CrazyItem;
				}
			}

			PartyElements.SetActive(true);
			PartyElementsDelete.SetActive(false);
		}
		else if (modeType == "demo")
		{
            tutorBaldi.GetComponent<AudioQueueScript>().ClearAudioQueue();
            tutorBaldi.Stop();
            tutorBaldi.clip = BAL_OhHiDemo;
            tutorBaldi.Play();

			DemoElements.SetActive(true);
			DemoElementsDelete.SetActive(false);

			demo_Events.SetActive(true);
        }
		else if (modeType == "null")
		{
			ActivateSpoopMode();
			null_NullLight.SetActive(true);
			null_SchoolNullLights.SetActive(true);
			RenderSettings.ambientLight = null_AmbientColor;
			this.schoolMusic.Stop();
			this.schoolMusic.gameObject.SetActive(false);
			this.learnMusic.gameObject.SetActive(false);

			this.baldi.transform.GetChild(0).GetComponent<Animator>().enabled = false;
			this.baldi.transform.GetChild(0).transform.localScale = new Vector3(1.45f, 1.45f, 1.45f);

			this.baldi.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = null_Sprite;

			this.baldiScrpt.slap = null;
			this.baldiScrpt.speed = 0f;

			this.null_startChalkEraser.SetActive(true);

			PickupScript[] items = FindObjectsOfType<PickupScript>();

			foreach (PickupScript item in items)
			{
				if (item.ID == 9)
				{
					item.ID = 12;
                    Texture itemTexture = BigItemTextures[12];
                    Sprite itemSprite = Sprite.Create((Texture2D)itemTexture, new Rect(0, 0, itemTexture.width, itemTexture.height), new Vector2(0.5f, 0.5f), 100);
					item.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = itemSprite;
                }
				else if (item.ID == 10)
				{
                    item.ID = 5;
                    Texture itemTexture = BigItemTextures[5];
                    Sprite itemSprite = Sprite.Create((Texture2D)itemTexture, new Rect(0, 0, itemTexture.width, itemTexture.height), new Vector2(0.5f, 0.5f), 100);
                    item.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = itemSprite;
                }
			}
		}

		GameObject loadScreen = GameObject.Find("LoadScreen");

		if (loadScreen != null)
		{
			loadScreen.transform.GetChild(0).GetComponent<Animator>().SetTrigger("close");
			StartCoroutine(loadScreenDelete());
			IEnumerator loadScreenDelete()
			{
				yield return new WaitForSeconds(1f);
				Destroy(loadScreen);
			}
		}

		this.schoolMusic.Play(); //Play the school music
		this.LockMouse(); //Prevent the mouse from moving
		this.UpdateNotebookCount(); //Update the notebook count
		this.itemSelected = 0; //Set selection to item slot 0(the first item slot)
		if (PlayerPrefs.GetString("modeType") == "null")
		{
            this.gameOverDelay = null_Jumpscare.length - 4f;
        }
		else
		{
            this.gameOverDelay = 0.5f;
        }
        // Initialize the dictionary
        originalVertices = new Dictionary<MeshFilter, Vector3[]>();

        // Find all MeshRenderer components in the scene
        MeshRenderer[] meshRenderers = FindObjectsOfType<MeshRenderer>();

        // Store the original vertex positions for each mesh
        foreach (var meshRenderer in meshRenderers)
        {
            MeshFilter meshFilter = meshRenderer.GetComponent<MeshFilter>();
            if (meshFilter != null)
            {
                Mesh mesh = meshFilter.mesh;
                originalVertices[meshFilter] = mesh.vertices;
            }
        }
        foreach (GameObject element in FindObjectsOfType<GameObject>())
        {
            if (element.name.StartsWith("Wall") || element.name.StartsWith("Floor") || element.name.StartsWith("Ceiling"))
            {
                MeshRenderer meshRenderer = element.GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                {
                    // Store the original position
                    originalPositions[meshRenderer] = meshRenderer.transform.position;
                }
            }
        }
		if (PlayerPrefs.GetInt("ToggleCustom_FunSetting_FreeRun") == 1) {
			ActivateSpoopMode();
			this.baldi.SetActive(false);
            NotebookScript[] notebooks = FindObjectsOfType<NotebookScript>();
            foreach (NotebookScript notebook in notebooks)
            {
                notebook.noMath = true;
            }
			finalePlayer.Tempo = 0.8f;
			RenderSettings.skybox = freerunSkybox;
        }
    }

	public GameObject PartyElements;
	public GameObject PartyElementsDelete;

	public GameObject DemoElements;
	public GameObject DemoElementsDelete;

	public AudioClip BAL_OhHiDemo;

	public AudioClip BAL_OhHiParty;
	public GameObject PresentPrefab;

	public GameObject _present;
	public Sprite FriendlyBaldiSprite;
	public Sprite OriginBaldiSlapSprite;

	public bool Pauseable = true;

	// Token: 0x06000965 RID: 2405 RVA: 0x00021B5C File Offset: 0x0001FF5C
	private void Update()
	{
		if (!this.learningActive)
		{
			if (Singleton<InputManager>.Instance.GetActionKey(InputAction.PauseOrCancel) && Pauseable)
			{
				if (!this.gamePaused)
				{
					this.PauseGame();
				}
			}
			if (!this.gamePaused & Time.timeScale != 1f)
			{
				Time.timeScale = 1f;
			}
			if ((Input.GetMouseButtonDown(1) || Singleton<InputManager>.Instance.GetActionKey(InputAction.UseItem)) && Time.timeScale != 0f)
			{
				this.UseItem();
			}
			if (Input.GetAxis("Mouse ScrollWheel") > 0f)
            {
                this.ChangeItemSelection(-1);
            }
            else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
            {
                this.ChangeItemSelection(1);
            }
			for (int i = 0; i < this.item.Length; i++)
            {
                bool keyCode = Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot0 + 0 + i);
                if ((keyCode))
                {
                    this.itemSelected = i;
                    this.UpdateItemSelection();
                    break;
                }
            }
		}
		else
		{
			if (Time.timeScale != 0f)
			{
				Time.timeScale = 0f;
			}
		}
		if (this.player.stamina < 0f & !this.warning.activeSelf)
		{
			this.warning.SetActive(true); //Set the warning text to be visible
		}
		else if (this.player.stamina > 0f & this.warning.activeSelf)
		{
			this.warning.SetActive(false); //Set the warning text to be invisible
		}
		if (this.player.gameOver)
		{
			this.Pauseable = false;
			if (this.mode == "endless" && this.notebooks > PlayerPrefs.GetInt("HighBooks") && !this.highScoreText.activeSelf)
			{
				this.highScoreText.SetActive(true);
			}
			if (PlayerPrefs.GetString("modeType") == "null")
			{
				foreach (GameObject element in FindObjectsOfType<GameObject>())
				{
					if (element.name.StartsWith("Wall") ||
                        element.name.StartsWith("Floor") ||
                        element.name.StartsWith("Ceiling")
                        )
                    {
						float range = 0.1f;
						float _rand = UnityEngine.Random.Range(-range, range);

						element.transform.position = new Vector3(
							element.transform.position.x + _rand,
							element.transform.position.y + _rand,
							element.transform.position.z + _rand);
					}
				}
			}
			Time.timeScale = 0f;
			this.gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			this.PlayerCamera.farClipPlane = this.gameOverDelay * 400f; //Set camera farClip 
			if (!isAlreadyDead)
			{
				isAlreadyDead = true;
                if (PlayerPrefs.GetString("modeType") == "null")
				{
                    audioDevice.PlayOneShot(null_Jumpscare);
                }
				else
				{
                    int num = UnityEngine.Random.Range(0, deathSounds.Length);
                    AudioClip deathSound = deathSounds[num];
                    audioDevice.PlayOneShot(deathSound);
                }
            }
			if (PlayerPrefs.GetInt("Rumble") == 1)
			{

			}
			if (this.gameOverDelay <= 0f)
			{
				if (this.mode == "endless")
				{
					if (this.notebooks > PlayerPrefs.GetInt("HighBooks"))
					{
						PlayerPrefs.SetInt("HighBooks", this.notebooks);
					}
					PlayerPrefs.SetInt("CurrentBooks", this.notebooks);
				}
				Time.timeScale = 1f;
				if (PlayerPrefs.GetString("modeType") == "null")
				{
					Application.Quit(080004003);
					#if UNITY_EDITOR
						UnityEditor.EditorApplication.isPlaying = false;
					#endif
                }
                else
				{
                    SceneManager.LoadScene("MainMenu");
                }
			}
		}
        if (exitsReached == 2 && !this.audioDevice.isPlaying)
        {
            if (PlayerPrefs.GetString("modeType") != "null")
            {
                this.audioDevice.clip = ChaosEarlyLoop;
                this.audioDevice.loop = true;
                this.audioDevice.Play();
            }

        }
        if (exitsReached == 3 && !this.audioDevice.isPlaying)
        {
            if (PlayerPrefs.GetString("modeType") != "null")
            {
                this.audioDevice.clip = ChaosFinalLoop;
                this.audioDevice.loop = true;
                this.audioDevice.Play();
            }

        }
		if (gamePaused)
		{
			pauseMenu.SetActive(true);
		}
        if (isHoldingBall)
        {
            numBallImage.gameObject.SetActive(true);
            numBallImage.sprite = numBalls[numOfBall];
        }
        else
        {
            numBallImage.gameObject.SetActive(false);
        }
		if (birthdayBash_GlitchMode && !birthdayBash_FinaleGlitchMode)
		{
			if (birthdayBash_RedBaldloonCounter.Index == 1 &&
				birthdayBash_BlueBaldloonCounter.Index == 4 &&
				birthdayBash_GreenBaldloonCounter.Index == 7 &&
				birthdayBash_PurpleBaldloonCounter.Index == 3 &&
				birthdayBash_OrangeBaldloonCounter.Index == 2)
			{
				PartyActivateFinaleGlitchSchool();
			}
		}
		if (gc.FOVChangeWhenRunning)
		{
			if (Input.GetKey(KeyCode.LeftShift) && player.stamina > 0.1f && !null_BossStarted)
			{
				Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, RealFOV + 20f, Time.deltaTime * 7.5f);
			}
			else
			{
                Camera.main.fieldOfView = Mathf.Lerp(Camera.main.fieldOfView, RealFOV, Time.deltaTime * 7.5f);
            }
		}
    }

	public AudioClip[] deathSounds;
	private bool isAlreadyDead;
	public GameCustomizer gc;

    // Token: 0x06000966 RID: 2406 RVA: 0x00021F8C File Offset: 0x0002038C
    private void UpdateNotebookCount()
	{
		if (this.mode == "story")
		{
			if (gc._NotebookCountStyle == GameCustomizer.NotebookCountStyle.PlusOld)
			{
                this.notebookCount.text = this.notebooks.ToString() + "/" + this.maxNotebooks + " " + gc.NotebookName;
            }
			else
			{
				this.notebookCount.text = this.notebooks.ToString() + "/" + this.maxNotebooks;
            }
			//this.notebookCount.text = "Notebooks Left: " + (this.maxNotebooks - this.notebooks).ToString();
		}
		else
		{
            if (gc._NotebookCountStyle == GameCustomizer.NotebookCountStyle.PlusOld)
            {
                this.notebookCount.text = this.notebooks.ToString() + " Notebooks";
            }
            else
            {
                this.notebookCount.text = this.notebooks.ToString();
            }
            //this.notebookCount.text = "Notebooks Found: " + this.notebooks.ToString();
        }
		if (this.notebooks == this.maxNotebooks & this.mode == "story")
		{
			this.ActivateFinaleMode();
		}
		if (this.notebooks == 2 & this.mode == "story" && PlayerPrefs.GetString("modeType") == "null")
		{
			this.baldiScrpt.speed = 90f;
		}
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x00022024 File Offset: 0x00020424
	public void CollectNotebook()
	{
		this.notebooks++;
		GameCustomizer.instance.plusNewNotebookAnimator.SetTrigger("collect");
		this.UpdateNotebookCount();
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x0002203A File Offset: 0x0002043A
	public void LockMouse()
	{
		if (!this.learningActive)
		{
			this.cursorController.LockCursor(); //Prevent the cursor from moving
			this.mouseLocked = true;
			this.reticle.SetActive(true);
		}
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x00022065 File Offset: 0x00020465
	public void UnlockMouse()
	{
		this.cursorController.UnlockCursor(); //Allow the cursor to move
		this.mouseLocked = false;
		this.reticle.SetActive(false);
	}

	// Token: 0x0600096A RID: 2410 RVA: 0x00022085 File Offset: 0x00020485
	public void PauseGame()
	{
		if (!this.learningActive)
		{
			
			Time.timeScale = 0f;
			this.gamePaused = true;
			AudioListener.pause = true;
			this.pauseMenu.SetActive(true);
			FindObjectOfType<InGameCursorController>().graphicRaycaster = pauseMenu.GetComponent<GraphicRaycaster>();

			StartCoroutine(PauseEnumerator());

			SongPlayer[] songPlayers = FindObjectsOfType<SongPlayer>();
			foreach (SongPlayer songPlr in songPlayers)
			{
				songPlr.Pause();
			}

		}
	}

	// Token: 0x0600096B RID: 2411 RVA: 0x000220C5 File Offset: 0x000204C5
	public void ExitGame()
	{
		AudioListener.pause = false;
		SceneManager.LoadScene("MainMenu");
	}

	// Token: 0x0600096C RID: 2412 RVA: 0x000220D1 File Offset: 0x000204D1
	public void UnpauseGame()
	{
		Time.timeScale = 1f;
		this.gamePaused = false;
		AudioListener.pause = false;
		StartCoroutine(UnPauseEnumerator());
		this.LockMouse();
        SongPlayer[] songPlayers = FindObjectsOfType<SongPlayer>();
        foreach (SongPlayer songPlr in songPlayers)
        {
            songPlr.Resume();
        }
    }

	IEnumerator PauseEnumerator()
	{
        pauseMenu.transform.GetChild(0).GetComponent<Animator>().SetTrigger("open");
        yield return new WaitForSecondsRealtime(0.9f);
				GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = true;
    }

	IEnumerator UnPauseEnumerator()
	{
        		GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = false;
        pauseMenu.transform.GetChild(0).GetComponent<Animator>().SetTrigger("close");
		yield return new WaitForSecondsRealtime(0.9f);
		pauseMenu.SetActive(false);
    }
	public GameEventsManager gem;
	// Token: 0x0600096D RID: 2413 RVA: 0x000220F8 File Offset: 0x000204F8
	public void ActivateSpoopMode()
	{
        gem.SpoopModeActivated.Invoke();
        if (PlayerPrefs.GetInt("ToggleCustom_FunSetting_FreeRun") == 0)
        {
            this.baldi.SetActive(gc.enableBaldi); //Turns on Baldi
            this.entrance_0.Lower(); //Lower all the exits
            this.entrance_1.Lower();
            this.entrance_2.Lower();
            this.entrance_3.Lower();
        }
        this.spoopMode = true; //Tells the game its time for spooky
		this.baldiTutor.SetActive(false); //Turns off Baldi(The one that you see at the start of the game)
        if (PlayerPrefs.GetString("modeType") != "null")
		{
            this.principal.SetActive(gc.enablePrincipal); //Turns on Principal
            this.crafters.SetActive(gc.enableArtsAndCrafters); //Turns on Crafters
            this.playtime.SetActive(gc.enablePlaytime); //Turns on Playtime
            this.gottaSweep.SetActive(gc.enableGottaSweep); //Turns on Gotta Sweep
            this.bully.SetActive(gc.enableBully); //Turns on Bully
            this.firstPrize.SetActive(gc.enable1stPrize); //Turns on First-Prize
            this.TestEnemy.SetActive(FindObjectOfType<GameCustomizer>().enablePlaceface); //Turns on Test-Enemy
        }
		if (PlayerPrefs.GetString("modeType") == "classic" || PlayerPrefs.GetString("modeType") == "party")
		{
            if (gc.ShouldHangSoundPlay)
			{
                this.audioDevice.PlayOneShot(this.aud_Hang); //Plays the hang sound
            }
        }
		if (PlayerPrefs.GetString("modeType") == "demo")
		{
			demo_NPCs.SetActive(true);
			GetComponent<DemoEventsManager>().StartEvents();
		}
		this.learnMusic.Stop(); //Stop all the music
		this.schoolMusic.Stop();

	}

	// Token: 0x0600096E RID: 2414 RVA: 0x000221BF File Offset: 0x000205BF
	private void ActivateFinaleMode()
	{
        if (PlayerPrefs.GetInt("ToggleCustom_FunSetting_FreeRun") == 0)
        {
            this.finaleMode = true;
            this.entrance_0.Raise(); //Raise all the enterances(make them appear)
            this.entrance_1.Raise();
            if (PlayerPrefs.GetString("modeType") != "party")
            {
                this.entrance_2.Raise();
            }
            this.entrance_3.Raise();
        }

        gem.FinaleModeActivated.Invoke();

        if (PlayerPrefs.GetString("modeType") == "null")
		{
			FindObjectOfType<OutdoorEntranceScrpit>().Lower();
		}
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x000221F4 File Offset: 0x000205F4
	public void GetAngry(float value) //Make Baldi get angry
	{
		if (!this.spoopMode)
		{
			this.ActivateSpoopMode();
		}
		this.baldiScrpt.GetAngry(value);
	}

    // Token: 0x06000970 RID: 2416 RVA: 0x00022214 File Offset: 0x00020614
    public void ActivateLearningGame()
    {
        //this.camera.cullingMask = 0; //Sets the cullingMask to nothing
        this.learningActive = true;
        this.UnlockMouse(); //Unlock the mouse
        this.tutorBaldi.GetComponent<AudioQueueScript>().ClearAudioQueue();
        this.tutorBaldi.Stop(); //Make tutor Baldi stop talking
        if (!this.spoopMode) //If the player hasn't gotten a question wrong
        {
            base.StartCoroutine(audioQueue.FadeOut(this.schoolMusic, 0.25f)); //Fade out the school music
            this.learnMusic.Play(); //Start playing the learn music
        }
    }

    public void ActivateNullPad()
    {
        //this.camera.cullingMask = 0; //Sets the cullingMask to nothing
        this.learningActive = true;
        this.UnlockMouse(); //Unlock the mouse
    }

    // Token: 0x06000971 RID: 2417 RVA: 0x00022278 File Offset: 0x00020678
    public void DeactivateLearningGame(GameObject subject)
	{
		this.PlayerCamera.cullingMask = this.cullingMask; //Sets the cullingMask to Everything
		this.learningActive = false;
        GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = false;
        StartCoroutine(iDeactivateLearningGame(subject));
		this.LockMouse(); //Prevent the mouse from moving
		if (this.player.stamina < 100f) //Reset Stamina
		{
			this.player.stamina = 100f;
		}
		if (!this.spoopMode) //If it isn't spoop mode, play the school music
		{
			this.schoolMusic.Play();
			base.StartCoroutine(audioQueue.FadeOut(this.learnMusic, 0.25f)); 
		}
		if (this.notebooks == 1 & !this.spoopMode) // If this is the players first notebook and they didn't get any questions wrong, reward them with a quarter
		{
			this.baldiTutor.GetComponent<TutorBaldiScript>().Prize();
			if (PlayerPrefs.GetString("modeType") == "party")
			{
                this._present.SetActive(true);
				this._present.GetComponent<PickupScript>().ID = UnityEngine.Random.Range(1,10);
            }
			else
			{
                this.quarter.SetActive(true);
            }
		}
		else if (spoopMode && !BAL_hasAlreadyHeardSpoopMode)
		{
			BAL_hasAlreadyHeardSpoopMode = true;
			baldiScrpt.Hear(playerTransform.position, 1f);
		}
		else if (this.notebooks == this.maxNotebooks & this.mode == "story") // Plays the all 7 notebook sound
		{
			if (PlayerPrefs.GetString("modeType") != "null")
			{
                this.audioDevice.PlayOneShot(this.aud_AllNotebooks, 0.8f);
                this.finalePlayer.Play();
            }
        }
	}

	bool BAL_hasAlreadyHeardSpoopMode;

	IEnumerator iDeactivateLearningGame(GameObject subject)
	{
		if (PlayerPrefs.GetString("modeType") == "null")
		{
            subject.GetComponent<NullPadScript>().enabled = false;
        }
		else if (subject.GetComponent<MathGameScript>() != null)
		{
            subject.GetComponent<MathGameScript>().enabled = false;
        }
		subject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("close");
		yield return new WaitForSecondsRealtime(1f);
        UnityEngine.Object.Destroy(subject);
    }

	// Token: 0x06000972 RID: 2418 RVA: 0x00022360 File Offset: 0x00020760
	private void ChangeItemSelection(int change)
    {
        this.itemSelected += change;
        if (this.itemSelected < 0)
        {
            this.itemSelected = (this.item.Length - 1);
        }
        if (this.itemSelected > (this.item.Length - 1))
        {
            this.itemSelected = 0;
        }
        this.UpdateItemSelection();
    }

	// Token: 0x06000974 RID: 2420 RVA: 0x00022425 File Offset: 0x00020825
	private void UpdateItemSelection()
    {
        for (int i = 0; i < this.itemSlotBgs.Length; i++)
        {
            if (this.itemSlotBgs[i] != this.itemSlotBgs[this.itemSelected])
            {
                this.itemSlotBgs[i].color = new Color(1f, 1f, 1f, 1f);
            }
            else
            {
                this.itemSlotBgs[i].color = new Color(1f, 0f, 0f, 1f);
            }
        }
        this.UpdateItemName();
    }

	// Token: 0x06000975 RID: 2421 RVA: 0x0002245C File Offset: 0x0002085C
	public void CollectItem(int item_ID)
	{
		if (this.item[this.itemSelected] == 0)
		{
			this.item[this.itemSelected] = item_ID;
			this.itemSlot[this.itemSelected].texture = this.itemTextures[item_ID];
		}
		else if (this.item[0] == 0)
		{
			this.item[0] = item_ID;
			this.itemSlot[0].texture = this.itemTextures[item_ID];
		}
		else if (this.item[1] == 0)
		{
			this.item[1] = item_ID;
			this.itemSlot[1].texture = this.itemTextures[item_ID];
		}
		else if (this.item[2] == 0)
		{
			this.item[2] = item_ID;
			this.itemSlot[2].texture = this.itemTextures[item_ID];
		}
		else if (FindObjectOfType<GameCustomizer>()._AmountOfItemSlots == GameCustomizer.AmountOfItemSlots._5)
		{
            if (this.item[3] == 0)
            {
                this.item[3] = item_ID;
                this.itemSlot[3].texture = this.itemTextures[item_ID];
            }
            else if (this.item[4] == 0)
            {
                this.item[4] = item_ID;
                this.itemSlot[4].texture = this.itemTextures[item_ID];
            }
            else
            {
                this.item[this.itemSelected] = item_ID;
                this.itemSlot[this.itemSelected].texture = this.itemTextures[item_ID];
            }
        }
        else
		{
			this.item[this.itemSelected] = item_ID;
			this.itemSlot[this.itemSelected].texture = this.itemTextures[item_ID];
		}
		this.UpdateItemName();
	}


	// Token: 0x06000976 RID: 2422 RVA: 0x00022528 File Offset: 0x00020928
	private void UseItem()
	{
		if (this.item[this.itemSelected] != 0)
		{
			if (this.item[this.itemSelected] == 1)
			{
				this.player.stamina = this.player.maxStamina * 2f;
				this.audioDevice.PlayOneShot(this.aud_Crunch);
				this.ResetItem();
			}
			else if (this.item[this.itemSelected] == 2)
			{
				Ray ray = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit) && (raycastHit.collider.tag == "SwingingDoor" & Vector3.Distance(this.playerTransform.position, raycastHit.transform.position) <= 10f))
				{
					raycastHit.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
					this.ResetItem();
				}
			}
			else if (this.item[this.itemSelected] == 3)
			{
				Ray ray2 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit2;
				if (Physics.Raycast(ray2, out raycastHit2) && (raycastHit2.collider.tag == "Door" & Vector3.Distance(this.playerTransform.position, raycastHit2.transform.position) <= 10f))
				{
					DoorScript component = raycastHit2.collider.gameObject.GetComponent<DoorScript>();
					if (component.DoorLocked)
					{
						component.UnlockDoor();
						component.OpenDoor();
						this.ResetItem();
					}
				}
			}
			else if (this.item[this.itemSelected] == 4)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.bsodaSpray, this.playerTransform.position, this.cameraTransform.rotation);
				this.ResetItem();
				this.player.ResetGuilt("drink", 1f);
				this.audioDevice.PlayOneShot(this.aud_Soda);
			}
			else if (this.item[this.itemSelected] == 5)
			{
				Ray ray3 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit3;
				if (Physics.Raycast(ray3, out raycastHit3))
				{
					if (raycastHit3.collider.name == "BSODAMachine" & Vector3.Distance(playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						ResetItem();
						this.audioDevice.PlayOneShot(this.aud_Drop);
                        if (PlayerPrefs.GetString("modeType") != "party")
                        {
                            CollectItem(4);
                        }
                        else
                        {
                            if (UnityEngine.Random.Range(0, 3) == 1)
                            {
                                CollectItem(11);
                            }
							else
							{
                                CollectItem(UnityEngine.Random.Range(1, 10));
                            }
                        }
                        if (this.useEmptyMachine && PlayerPrefs.GetString("modeType") != "party")
                        {
                            raycastHit3.collider.gameObject.name = "EmptyMachine";
                            raycastHit3.collider.gameObject.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutOfBsoda;
                        }
					}
					else if (raycastHit3.collider.name == "ZestyMachine" & Vector3.Distance(playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						ResetItem();
						this.audioDevice.PlayOneShot(this.aud_Drop);
						if (PlayerPrefs.GetString("modeType") != "party")
						{
                            CollectItem(1);
                        }
						else
						{
                            if (UnityEngine.Random.Range(0, 3) == 1)
                            {
                                CollectItem(11);
                            }
                            else
                            {
                                CollectItem(UnityEngine.Random.Range(1, 10));
                            }
                        }
						if (this.useEmptyMachine && PlayerPrefs.GetString("modeType") != "party")
                        {
                            raycastHit3.collider.gameObject.name = "EmptyMachine";
                            raycastHit3.collider.gameObject.transform.GetChild(0).gameObject.GetComponent<MeshRenderer>().material = OutOfZesty;
                        }
					}
					else if (raycastHit3.collider.name == "PayPhone" & Vector3.Distance(playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						raycastHit3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
						this.audioDevice.PlayOneShot(this.aud_Drop);
						ResetItem();
					}
					else if (raycastHit3.collider.CompareTag("CustomVendingMachine") & Vector3.Distance(playerTransform.position, raycastHit3.transform.position) <= 10f)
					{
						raycastHit3.collider.GetComponent<VendingMachineScript>().Get();
						audioDevice.PlayOneShot(aud_Drop);
						ResetItem();
						CollectItem(raycastHit3.collider.gameObject.GetComponent<VendingMachineScript>().ID);
					}
				}
			}
			else if (this.item[this.itemSelected] == 6)
			{
				Ray ray4 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit4;
				if (Physics.Raycast(ray4, out raycastHit4) && (raycastHit4.collider.name == "TapePlayer" & Vector3.Distance(this.playerTransform.position, raycastHit4.transform.position) <= 10f))
				{
					raycastHit4.collider.gameObject.GetComponent<TapePlayerScript>().Play();
					this.ResetItem();
				}
			}
			else if (this.item[this.itemSelected] == 7)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.alarmClock, this.playerTransform.position, this.cameraTransform.rotation);
				gameObject.GetComponent<AlarmClockScript>().baldi = this.baldiScrpt;
				this.ResetItem();
			}
			else if (this.item[this.itemSelected] == 8)
			{
				Ray ray5 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit5;
				if (Physics.Raycast(ray5, out raycastHit5) && (raycastHit5.collider.tag == "Door" & Vector3.Distance(this.playerTransform.position, raycastHit5.transform.position) <= 10f))
				{
					raycastHit5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
					this.ResetItem();
					this.audioDevice.PlayOneShot(this.aud_Spray);
				}
			}
			else if (this.item[this.itemSelected] == 9)
			{
				Ray ray6 = Camera.main.ScreenPointToRay(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f));
				RaycastHit raycastHit6;
				if (this.player.jumpRope)
				{
					this.player.DeactivateJumpRope();
					this.playtimeScript.Disappoint();
					this.audioDevice.PlayOneShot(this.aud_Snip);
					this.ResetItem();
				}
				else if (Physics.Raycast(ray6, out raycastHit6) && raycastHit6.collider.name == "1st Prize")
				{
					this.firstPrizeScript.GoCrazy();
					this.audioDevice.PlayOneShot(this.aud_Snip);
					this.ResetItem();
				}
			}
			else if (this.item[this.itemSelected] == 10)
			{
				this.player.ActivateBoots();
				base.StartCoroutine(this.BootAnimation());
				this.ResetItem();
			}
			else if (this.item[this.itemSelected] == 11)
			{
				this.StartCoroutine(DangerousTeleporterUse());
				this.ResetItem();
			}
			else if (this.item[this.itemSelected] == 12)
			{
				Instantiate(null_ChalkEraserPrefab,playerTransform.position,playerTransform.rotation);
				this.ResetItem();
			}
		}
	}

    // Token: 0x04000633 RID: 1587
    public AudioClip aud_Teleport; //The sound that plays when you teleport

    // Token: 0x04000624 RID: 1572
    public Collider playerCollider; //The player's collider

    private IEnumerator DangerousTeleporterUse()
    {
        this.playerCollider.enabled = false;
		this.player.cc.enabled = false;
        int teleports = UnityEngine.Random.Range(7, 14);
        int teleportCount = 0;
        float baseTime = 0.3f;
        float currentTime = baseTime;
        float increaseFactor = 1.1f;
        while (teleportCount < teleports)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0f)
            {
                this.Teleport();
                teleportCount++;
                baseTime *= increaseFactor;
                currentTime = baseTime;
            }
            this.player.height = 4f;
            yield return null;
        }
        this.playerCollider.enabled = true;
        this.player.cc.enabled = true;
        yield break;
    }

    private void Teleport()
    {
        this.AILocationSelector.GetNewTarget();
        this.player.transform.position = this.AILocationSelector.transform.position + Vector3.up * this.player.height;
        this.audioDevice.PlayOneShot(this.aud_Teleport);
    }

    public AILocationSelectorScript AILocationSelector;

    // Token: 0x06000977 RID: 2423 RVA: 0x00022B40 File Offset: 0x00020F40
    private IEnumerator BootAnimation()
	{
		float time = 15f;
		float height = 375f;
		Vector3 position = default(Vector3);
		this.boots.gameObject.SetActive(true);
		while (height > -375f)
		{
			height -= 375f * Time.deltaTime;
			time -= Time.deltaTime;
			position = this.boots.localPosition;
			position.y = height;
			this.boots.localPosition = position;
			yield return null;
		}
		position = this.boots.localPosition;
		position.y = -375f;
		this.boots.localPosition = position;
		this.boots.gameObject.SetActive(false);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		this.boots.gameObject.SetActive(true);
		while (height < 375f)
		{
			height += 375f * Time.deltaTime;
			position = this.boots.localPosition;
			position.y = height;
			this.boots.localPosition = position;
			yield return null;
		}
		position = this.boots.localPosition;
		position.y = 375f;
		this.boots.localPosition = position;
		this.boots.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x00022B5B File Offset: 0x00020F5B
	private void ResetItem()
	{
		this.item[this.itemSelected] = 0;
		this.itemSlot[this.itemSelected].texture = this.itemTextures[0];
		this.UpdateItemName();
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00022B8B File Offset: 0x00020F8B
	public void LoseItem(int id)
	{
		this.item[id] = 0;
		this.itemSlot[id].texture = this.itemTextures[0];
		this.UpdateItemName();
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00022BB1 File Offset: 0x00020FB1
	private void UpdateItemName()
	{
		this.itemText.text = this.itemNames[this.item[this.itemSelected]];
	}
	public Transform FinaleLights;
	IEnumerator ExitReachede(int EXIT)
	{
		if (EXIT == 1)
		{
			foreach (Transform t in FinaleLights)
			{
				yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 0.7f));
				t.gameObject.SetActive(true);
			}
			yield return new WaitForSeconds(1f);
            RenderSettings.ambientLight = lightRed; //Make everything red and start player the weird sound
        }
		if (EXIT == 2)
		{
            foreach (Transform t in FinaleLights)
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 0.7f));
                t.GetComponent<Lighting>().shadowColor = Color.red;
            }
            yield return new WaitForSeconds(1f);
            RenderSettings.ambientLight = Color.red; //Make everything red and start player the weird sound
        }
        if (EXIT == 3)
        {
            foreach (Transform t in FinaleLights)
            {
                yield return new WaitForSeconds(UnityEngine.Random.Range(0f, 0.7f));
                t.GetComponent<Lighting>().shadowColor = darkRed;
            }
            yield return new WaitForSeconds(1f);
            RenderSettings.ambientLight = darkRed; //Make everything red and start player the weird sound
        }
    }

	// Token: 0x0600097B RID: 2427 RVA: 0x00022BD4 File Offset: 0x00020FD4
	public void ExitReached()
	{
		this.exitsReached++;
		if (ModdingHelper.IsNotCurrentMode("null"))
		{
            StartCoroutine(ExitReachede(this.exitsReached));
        }
		if (this.exitsReached == 1)
		{
			
			//RenderSettings.fog = true;
			this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
			if (PlayerPrefs.GetString("modeType") != "null")
			{
                this.finalePlayer.Tempo = 0.1f;
                
                RenderSettings.skybox = skyBoxRed; //Make skybox red
            }
		}
		if (this.exitsReached == 2) //Play a sound
		{
			audioDevice.Stop();
            this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
            if (PlayerPrefs.GetString("modeType") != "null")
            {
                this.audioDevice.PlayOneShot(ChaosEarlyLoop_Start);
                
                this.finalePlayer.Stop();
            }

        }
		if (this.exitsReached == 3) //Play a even louder sound
		{
			audioDevice.Stop();
            if (PlayerPrefs.GetString("modeType") != "null")
            {
                this.audioDevice.PlayOneShot(ChaosBuildup);
                
            }
			else
			{
                null_ExitBlocks.SetActive(true);
                baldiScrpt.enabled = false;
                baldi.name = "Null";
                baldi.GetComponent<NavMeshAgent>().speed = 200f;
                baldi.GetComponent<NavMeshAgent>().SetDestination(officeTrigger.position);
            }
            this.audioDevice.PlayOneShot(this.aud_Switch, 0.8f);
            if (PlayerPrefs.GetString("modeType") == "party")
            {
                this.entrance_2.Raise();
            }

        }
        if (this.exitsReached == 4)
		{
			StartCoroutine(WaitTillNullReachesPos());
		}
	}

	IEnumerator WaitTillNullReachesPos()
	{
		baldi.GetComponent<NavMeshAgent>().speed = 100f;
		baldi.GetComponent<NavMeshAgent>().SetDestination(null_EntrancesBoss[null_EntranceID].transform.position);

		while (baldi.transform.position.x != null_EntrancesBoss[null_EntranceID].transform.position.x &&
               baldi.transform.position.z != null_EntrancesBoss[null_EntranceID].transform.position.z
               )
		{
			yield return null;
		}

		baldi.SetActive(false);
		StartPreBoss();
        if (null_EntranceID == 0)
        {
            entrance_0.Lower();
        }
        else if (null_EntranceID == 1)

        {
            entrance_1.Lower();
        }

        else if (null_EntranceID == 2)
        {
            entrance_2.Lower();
        }
        else if (null_EntranceID == 3)
        {
            entrance_3.Lower();
        }
		audioDevice.PlayOneShot(aud_Switch);
    }

	public void PartyEnd()
	{
		RenderSettings.skybox = SkyboxNormal;
		this.exitsReached = -1;
		this.finaleMode = false;
		RenderSettings.ambientLight = Color.white;
		this.birthdayBash_Party.SetActive(true);
		this.audioDevice.Stop();
		this.audioDevice.clip = birthdayBash_mus_Party;
		this.audioDevice.loop = true;
		this.audioDevice.Play();
		npcs.SetActive(false);
		this.birthdayBash_CafeteriaExitTrigger.enabled = false;
		birthdayBash_Lift.transform.position = new Vector3(birthdayBash_Lift.transform.position.x, 0.01f, birthdayBash_Lift.transform.position.z);
		this.player.stamina = 3171899f;
		FinaleLights.gameObject.SetActive(false);
	}

	public void PartyLift()
	{
		birthdayBash_Lift.GetComponent<LiftScript>().enabled = false;
        player.GetComponent<CharacterController>().enabled = false;
		playerTransform.position = new Vector3(birthdayBash_Lift.transform.position.x, playerTransform.position.y, birthdayBash_Lift.transform.position.z);
		StartCoroutine(LiftAnimation());

		GameObject[] items = GameObject.FindGameObjectsWithTag("Item");

		foreach (GameObject item in items)
		{
			Destroy(item);
		}

		IEnumerator LiftAnimation()
		{
			while (birthdayBash_Lift.transform.position.y < 30f)
			{
                birthdayBash_Lift.transform.position = new Vector3(
					birthdayBash_Lift.transform.position.x,
                    birthdayBash_Lift.transform.position.y + 0.1f,
					birthdayBash_Lift.transform.position.z);
				player.height += 0.1f;
                yield return new WaitForEndOfFrame();
			}

            player.height += 0.25f;
			player.height = 34f;
			birthdayBash_Party.SetActive(false);

			birthdayBash_Fence.enabled = false;
            birthdayBash_Candle.GetComponent<CandleScript>().enabled = true;
		}
    }

	public void PartyActivateGlitchSchool()
	{
        birthdayBash_Fence.enabled = true;
        player.GetComponent<CharacterController>().enabled = true;
		birthdayBash_Candle.SetActive(false);
		foreach (GameObject entrance in birthdayBash_EntrancesToGlitchedSchool)
		{
			entrance.SetActive(false);
		}
        birthdayBash_glitchedSchool.SetActive(true);
        audioDevice.Stop();
		audioDevice.PlayOneShot(birthdayBash_Blow);
		birthdayBash_CandleLight.SetActive(false);
		birthdayBash_NullSecret.SetActive(true);
		birthdayBash_GlitchMode = true;
	}

	public void PartyActivateFinaleGlitchSchool()
	{
		birthdayBash_FinaleGlitchMode = true;
		audioDevice.PlayOneShot(BAL_WOW);
		birthdayBash_PuzzleFinishWall.SetActive(false);
		StartCoroutine(StartGlitchingCrazy());
	}

	IEnumerator StartGlitchingCrazy()
	{
		float waitTime = 3f;
		yield return new WaitForSeconds(3f);
		StartCoroutine(PartyTrueEnd());
		while (true)
		{
			if (birthdayBash_PartyTrueEndingBool)
			{
				yield break;
			}
			yield return new WaitForSeconds(waitTime);
			GameObject tempBaldloon = Instantiate(birthdayBash_redBaldloonPrefab);
			tempBaldloon.transform.position = new Vector3(6f, 34f, 180f);
			if (waitTime >= 0.2f)
			{
				if (UnityEngine.Random.Range(1,10) == 1 && waitTime > 2f)
				{
                    waitTime -= 1f;
                    player.walkSpeed += 32f;
                    player.runSpeed += 32f;
                }
				else
				{
                    waitTime -= 0.1f;
                }
				player.walkSpeed += 0.5f;
				player.runSpeed += 0.5f;
			}
		}
	}

	IEnumerator PartyTrueEnd()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(60,240));
		birthdayBash_PartyTrueEndingBool = true;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();


        GameObject[] tempBaldloons = GameObject.FindGameObjectsWithTag("Baldloon");

		foreach (GameObject baldloon in tempBaldloons)
		{
			baldloon.SetActive(false);
		}

		birthdayBash_resultsHud.SetActive(true);
        audioDevice.PlayOneShot(BAL_WOW);
		yield return new WaitForSeconds(5f);
		Application.Quit();
    }

    public void ClassicEnd()
    {
        Time.timeScale = 0f;
        this.npcs.SetActive(false);
        resultsHud.SetActive(true);
        this.exitsReached = -1;
        RenderSettings.ambientLight = Color.white;
        this.audioDevice.Stop();
        this.player.cc.enabled = false;
        StartCoroutine(ClassicEndEnumerator());
        IEnumerator ClassicEndEnumerator()
        {
            this.audioDevice.PlayOneShot(NULL_ClassicEnd);
            yield return new WaitForSecondsRealtime(NULL_ClassicEnd.length + 0.2f);
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void DemoEnd()
    {
        Time.timeScale = 0f;
        this.npcs.SetActive(false);
        demoResultsHud.SetActive(true);
        this.exitsReached = -1;
        RenderSettings.ambientLight = Color.white;
        this.audioDevice.Stop();
        this.player.cc.enabled = false;
        StartCoroutine(ClassicEndEnumerator());
        IEnumerator ClassicEndEnumerator()
        {
            this.audioDevice.PlayOneShot(BAL_DemoExplain);
            yield return new WaitForSecondsRealtime(BAL_DemoExplain.length + 0.2f);
            SceneManager.LoadScene("MainMenu");
        }
    }



    public void SecretClassicActivate()
	{
		RenderSettings.ambientLight = Color.white;
		audioDevice.volume = 0f;
		this.npcs.SetActive(false);
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00022CC1 File Offset: 0x000210C1
	public void DespawnCrafters()
	{
		this.crafters.SetActive(false); //Make Arts And Crafters Inactive
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00022CD0 File Offset: 0x000210D0
	public void Fliparoo()
	{
		this.player.height = 6f;
		this.player.fliparoo = 180f;
		this.player.flipaturn = -1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}

	public void StartPreBoss()
	{
		null_BossStarted = true;

		GameObject[] items = GameObject.FindGameObjectsWithTag("Item");

		foreach (GameObject item in items)
		{
			item.SetActive(false);
		}

		hud.SetActive(false);

		null_Boss.SetActive(true);

		null_Boss.transform.position = null_EntrancesBoss[null_EntranceID].transform.position;

		null_AudioDevice.PlayOneShot(null_Voiceline_PreBoss);

		this.baldi.SetActive(false);

		this.null_BossIntro.Play();

		LoseItem(0);
		LoseItem(1);
		LoseItem(2);
		if (gc._AmountOfItemSlots == GameCustomizer.AmountOfItemSlots._5)
		{
			LoseItem(3);
			LoseItem(4);
		}

		player.walkSpeed += 1f;
		player.runSpeed = player.walkSpeed;

		null_Script.agent.enabled = true;
        null_Script.agent.isStopped = true;

		FindObjectOfType<ProjectileSpawner>().StartSpawning();
    }

	public void SpeedUp()
	{
		null_Script.agent.speed += 3.5f;
		player.walkSpeed += 3.5f;
		player.runSpeed = player.walkSpeed;
		if (GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.MIDI)
		{
            null_ActualTempo += 0.08f;
            null_SongDrums.Tempo = null_ActualTempo;
        }
		else if (GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.RawAudio)
		{
			RawAudio_BossLoop.pitch += 0.05f;
		}
	}

	public void Damage()
	{
		if (!null_damageInProcess) {
			null_damageInProcess = true;
            null_Health--;
            if (null_Health == 10)
            {
				null_damageInProcess = false;
                StartCoroutine(FirstHitDamageCoroutine());
            }
            else
            {
                null_damageInProcess = false;
                StartCoroutine(HitCoroutine());
            }
        }
	}

	IEnumerator FirstHitDamageCoroutine()
	{
		null_SpriteRenderer.sprite = null_SpriteHit;
        null_AudioDevice.Stop();
        null_AudioDevice.PlayOneShot(null_Hit);
		yield return new WaitForSeconds(null_Hit.length - 0.2f);

        null_SpriteRenderer.sprite = null_SpriteNormal;

        null_BossIntro.Stop();

		null_BossIntro.loop = false;
		null_BossIntro.clip = null_BossStartIntro;
		null_BossIntro.Play();

		null_AudioDevice.Stop();

		null_AudioDevice.PlayOneShot(null_Voiceline_HitSpeech);

        player.walkSpeed += 7f;
        player.runSpeed = player.walkSpeed;

        null_Script.agent.isStopped = true;

		yield return new WaitForSeconds(null_BossStartIntro.length - 0.8f);
		if (GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.RawAudio ||
            GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.RawAudioFixedPitch)
		{
			RawAudio_BossLoop.clip = GameCustomizer.instance.NullBossMusicAudio;
			RawAudio_BossLoop.loop = true;
			RawAudio_BossLoop.Play();
		}
		else
		{
			null_BossLoop.Play();
			null_SongDrums.gameObject.SetActive(true);
		}

		null_Script.agent.isStopped = false;
		null_Script.agent.speed = player.walkSpeed;

		null_Script.canKill = true;

		if (GameCustomizer.instance.SchoolShakeDuringBoss)
		{
            StartCoroutine(NullBossShakeSchool());
        }
	}

	public AudioSource RawAudio_BossLoop;

	IEnumerator HitCoroutine()
	{
		if (null_Health <= 0)
		{
			player.walkSpeed = 10;
			player.runSpeed = 16;

			null_Boss.SetActive(false);
			null_SongDrums.Stop();
			null_BossLoop.Stop();
			RawAudio_BossLoop.Stop();
			StopCoroutine(NullBossShakeSchool());

			PlayerPrefs.SetString("modeType", "null_ending");

			null_BossFinish = true;
			playerTransform.position = new Vector3(-295f, playerTransform.position.y, 45f);
			yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            foreach (var entry in originalVertices)
            {
                MeshFilter meshFilter = entry.Key;
                Vector3[] originalVerts = entry.Value;

                Mesh mesh = meshFilter.mesh;
                mesh.vertices = originalVerts;
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();

				RenderSettings.skybox = skybox_Black;
            }
        }

        null_SpriteRenderer.sprite = null_SpriteHit;
		null_Script.canKill = false;
		null_Script.agent.isStopped = true;

		if (GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.MIDI)
		{
            null_BossLoop.Tempo = 0.001f;
        }

		SpeedUp();

        null_AudioDevice.PlayOneShot(null_Hit);
        yield return new WaitForSeconds(null_Hit.length);

		if (null_Health >= 2)
		{
            if (GameCustomizer.instance._NullBossMusicType == GameCustomizer.NullBossMusicType.MIDI)
            {
                null_BossLoop.Tempo = null_ActualTempo;
                null_BossLoop.Seek(null_SongDrums.Ticks);
            }
        }
        null_Script.agent.isStopped = false;

        null_SpriteRenderer.sprite = null_SpriteNormal;
        null_Script.canKill = true;
    }

	IEnumerator NullBossShakeSchool()
	{
		while (true)
		{
            yield return new WaitForSeconds(1f / 2f / null_ActualTempo);
			if (null_BossFinish)
			{
				yield break;
			}
            MeshRenderer[] meshRenderers = FindObjectsOfType<MeshRenderer>();

            foreach (MeshRenderer meshRenderer in meshRenderers)
            {
                if (meshRenderer.gameObject.name.StartsWith("Wall") ||
                    meshRenderer.gameObject.name.StartsWith("Floor") ||
                    meshRenderer.gameObject.name.StartsWith("Ceiling") ||
                    meshRenderer.gameObject.name.StartsWith("_Door"))
                {
                    StartCoroutine(ShakeWall(meshRenderer, 6f, 0.4f));
                }
            }
        }
	}

    public IEnumerator ShakeWall(MeshRenderer meshRenderer, float shakeAngle, float duration)
    {
        Mesh mesh = meshRenderer.GetComponent<MeshFilter>().mesh;
        Vector3[] originalVertices = mesh.vertices;
        Vector3[] distortedVertices = new Vector3[originalVertices.Length];

        Quaternion originalRotation = Quaternion.identity;
        Quaternion targetRotation = Quaternion.Euler(
            Random.Range(-shakeAngle, shakeAngle),
            Random.Range(-shakeAngle, shakeAngle),
            Random.Range(-shakeAngle, shakeAngle)
        );

        // Apply the rotation distortion to each vertex
        for (int i = 0; i < originalVertices.Length; i++)
        {
            distortedVertices[i] = targetRotation * originalVertices[i];
        }

        mesh.vertices = distortedVertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        float elapsedTime = 0f;

        // Gradually restore the vertices to the original positions
        while (elapsedTime <= duration)
        {
            for (int i = 0; i < originalVertices.Length; i++)
            {
                distortedVertices[i] = Vector3.Slerp(distortedVertices[i], originalVertices[i], elapsedTime / duration);
            }

            mesh.vertices = distortedVertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final vertices are exactly the original vertices
        mesh.vertices = originalVertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

	public void ActivateDevNotebook()
	{
		this.learningActive = true;
        //this.camera.cullingMask = 0; //Sets the cullingMask to nothing
        this.UnlockMouse(); //Unlock the mouse
    }

	public void DeactivateDevNotebook(GameObject subject, int page, int maxPage)
	{
		if (page >= maxPage - 1)
		{
			null_NullDeath.SetActive(true);
			StartCoroutine(NullDeathEnumerator());
		}

        this.PlayerCamera.cullingMask = this.cullingMask; //Sets the cullingMask to Everything
        this.learningActive = false;
        GameObject.FindGameObjectWithTag("Cursor").GetComponent<Image>().enabled = false;
        StartCoroutine(iDeactivateDevBook(subject));
        this.LockMouse(); //Prevent the mouse from moving
    }

	IEnumerator NullDeathEnumerator()
	{
		yield return new WaitForSecondsRealtime(11.220f);
		StartCoroutine(NullNotCalmEnumerator());
		playerCollider.enabled = false;
		yield return new WaitForSecondsRealtime(3.021f);
		null_NullDeath_keepCalm = true;
		yield return new WaitForEndOfFrame();
		playerCollider.enabled = true;
		ResetPositions();
		yield return new WaitForSecondsRealtime(46.962f);
		StartCoroutine(NullDiesEnumerator());
		yield return new WaitForSecondsRealtime(3f);
        audioDevice.PlayOneShot(null_Jumpscare);
        yield return new WaitForSecondsRealtime(13.552f);
		Destroy(null_NullDeath);
		PlayerPrefs.SetInt("nullBeaten", 0);
    }

	IEnumerator NullDiesEnumerator()
	{
		float range = 0.1f;

        while (true)
		{
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

			float tempRange = UnityEngine.Random.Range(-range * 1.25f, range * 1.25f);

            null_NullDeath.transform.position = new Vector3(
                            null_NullDeath.transform.position.x + tempRange * UnityEngine.Random.Range(-range * 1.25f, range * 1.25f),
                            null_NullDeath.transform.position.y + tempRange * UnityEngine.Random.Range(-range * 1.25f, range * 1.25f),
                            null_NullDeath.transform.position.z + tempRange * UnityEngine.Random.Range(-range * 1.25f, range * 1.25f));
			range += 0.01f;

			null_NullDeath.transform.localScale += new Vector3(tempRange, tempRange, tempRange);
        }
    }

	IEnumerator NullNotCalmEnumerator()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
            foreach (GameObject element in FindObjectsOfType<GameObject>())
            {
                if (element.name.StartsWith("Wall") || element.name.StartsWith("Floor") || element.name.StartsWith("Ceiling"))
                {
                    MeshRenderer meshRenderer = element.GetComponent<MeshRenderer>();
                    if (meshRenderer != null)
                    {

                        // Randomize the position
                        float range = 1.2f;
                        float _rand = UnityEngine.Random.Range(-range, range);

                        meshRenderer.transform.position = new Vector3(
                            meshRenderer.transform.position.x + _rand,
                            meshRenderer.transform.position.y + _rand,
                            meshRenderer.transform.position.z + _rand);
                    }
                }
            }
            if (null_NullDeath_keepCalm)
			{
				yield break;
			}
		}
	}

    public void ResetPositions()
    {
        foreach (var kvp in originalPositions)
        {
            kvp.Key.transform.position = kvp.Value;
        }
    }

    IEnumerator iDeactivateDevBook(GameObject subject)
    {
		subject.GetComponent<DevBookScript>().enabled = false;
        subject.transform.GetChild(0).GetComponent<Animator>().SetTrigger("close");
        yield return new WaitForSecondsRealtime(1f);
        UnityEngine.Object.Destroy(subject);
    }

    public AudioClip NULL_ClassicEnd;

	public GameObject resultsHud;

	// Token: 0x040005F7 RID: 1527
	public CursorControllerScript cursorController;

	// Token: 0x040005F8 RID: 1528
	public PlayerScript player;

	// Token: 0x040005F9 RID: 1529
	public Transform playerTransform;

	// Token: 0x040005FA RID: 1530
	public Transform cameraTransform;

	// Token: 0x040005FB RID: 1531
	public Camera PlayerCamera;

	// Token: 0x040005FC RID: 1532
	private int cullingMask;

	// Token: 0x040005FD RID: 1533
	public EntranceScript entrance_0;

	// Token: 0x040005FE RID: 1534
	public EntranceScript entrance_1;

	// Token: 0x040005FF RID: 1535
	public EntranceScript entrance_2;

	// Token: 0x04000600 RID: 1536
	public EntranceScript entrance_3;

	// Token: 0x04000601 RID: 1537
	public GameObject baldiTutor;

	// Token: 0x04000602 RID: 1538
	public GameObject baldi;

	// Token: 0x04000603 RID: 1539
	public BaldiScript baldiScrpt;

	// Token: 0x04000604 RID: 1540
	public AudioClip aud_Prize;

	// Token: 0x04000606 RID: 1542
	public AudioClip aud_AllNotebooks;

	// Token: 0x04000607 RID: 1543
	public GameObject principal;

	// Token: 0x04000608 RID: 1544
	public GameObject crafters;

	// Token: 0x04000609 RID: 1545
	public GameObject playtime;

	// Token: 0x0400060A RID: 1546
	public PlaytimeScript playtimeScript;

	// Token: 0x0400060B RID: 1547
	public GameObject gottaSweep;

	// Token: 0x0400060C RID: 1548
	public GameObject bully;

	// Token: 0x0400060D RID: 1549
	public GameObject firstPrize;

	// Token: 0x0400060D RID: 1549
	public GameObject TestEnemy;

	// Token: 0x0400060E RID: 1550
	public FirstPrizeScript firstPrizeScript;

	// Token: 0x0400060F RID: 1551
	public GameObject quarter;

	// Token: 0x04000610 RID: 1552
	public AudioSource tutorBaldi;

	// Token: 0x04000611 RID: 1553
	public RectTransform boots;

	// Token: 0x04000612 RID: 1554
	public string mode;

	// Token: 0x04000613 RID: 1555
	public int notebooks;

	// Token: 0x04000724 RID: 8723
	public int maxNotebooks;

	// Token: 0x04000614 RID: 1556
	public GameObject[] notebookPickups;

	// Token: 0x04000615 RID: 1557
	public int failedNotebooks;

	// Token: 0x04000616 RID: 1558
	public bool spoopMode;

	// Token: 0x04000617 RID: 1559
	public bool finaleMode;

	// Token: 0x04000618 RID: 1560
	public bool debugMode;

	// Token: 0x04000619 RID: 1561
	public bool mouseLocked;

	// Token: 0x0400061A RID: 1562
	public int exitsReached;

	// Token: 0x0400061B RID: 1563
	public int itemSelected;

	// Token: 0x0400061C RID: 1564
	public int[] item = new int[3];

	// Token: 0x0400061D RID: 1565
	public RawImage[] itemSlot = new RawImage[3];

	// Token: 0x0400061E RID: 1566
	public string[] itemNames = new string[]
	{
		"Nothing",
		"Energy flavored Zesty Bar",
		"Swinging Door Lock",
		"Principal's Keys",
		"BSODA",
		"Quarter",
		"Baldi's Least Favorite Tape",
		"Alarm Clock",
		"WD-NoSquee",
		"Safety Scissors",
		"Big Ol' Boots"
	};

	// Token: 0x0400061F RID: 1567
	public TMP_Text itemText;

	// Token: 0x04000620 RID: 1568
	public UnityEngine.Object[] items = new UnityEngine.Object[10];

	// Token: 0x04000621 RID: 1569
	public Texture[] itemTextures = new Texture[10];

	// Token: 0x04000622 RID: 1570
	public GameObject bsodaSpray;

	// Token: 0x04000623 RID: 1571
	public GameObject alarmClock;

	// Token: 0x04000624 RID: 1572
	public TMP_Text notebookCount;

	// Token: 0x04000625 RID: 1573
	public GameObject pauseMenu;

	// Token: 0x04000626 RID: 1574
	public GameObject highScoreText;

	// Token: 0x04000627 RID: 1575
	public GameObject warning;

	// Token: 0x04000628 RID: 1576
	public GameObject reticle;

	// Token: 0x0400062A RID: 1578
	public Image[] itemSlotBgs = new Image[3];

	// Token: 0x0400062B RID: 1579
	public bool gamePaused;

	// Token: 0x0400062C RID: 1580
	public bool learningActive;

	// Token: 0x0400062D RID: 1581
	private float gameOverDelay;

	// Token: 0x0400062E RID: 1582
	public AudioSource audioDevice;

	// Token: 0x0400062F RID: 1583
	public AudioClip aud_Soda;

	// Token: 0x04000630 RID: 1584
	public AudioClip aud_Spray;

	// Token: 0x04000631 RID: 1585
	public AudioClip aud_buzz;

	// Token: 0x04000632 RID: 1586
	public AudioClip aud_Hang;

	// Token: 0x04000633 RID: 1587
	public AudioClip aud_MachineQuiet;

	// Token: 0x04000634 RID: 1588
	public AudioClip aud_MachineStart;

	// Token: 0x04000635 RID: 1589
	public AudioClip aud_MachineRev;

	// Token: 0x04000636 RID: 1590
	public AudioClip aud_MachineLoop;

	// Token: 0x04000637 RID: 1591
	public AudioClip aud_Switch;

	// Token: 0x04000638 RID: 1592
	public AudioSource schoolMusic;

	// Token: 0x04000639 RID: 1593
	public AudioSource learnMusic;

	// Token: 0x0400063A RID: 1594
	public Material skyBoxRed;

	// Token: 0x0400063B RID: 1595
	public CraftersScript AAC;

	// Token: 0x0400063C RID: 1596
	public AudioClip aud_Crunch;

	// Token: 0x0400063D RID: 1597
	public AudioClip aud_Snip;

	// Token: 0x0400063E RID: 1598
	public AudioClip aud_Drop;

	// Token: 0x0400063F RID: 1599
	public Texture[] BigItemTextures = new Texture[10];

	// Token: 0x0400063G RID: 1600
	public Material OutOfBsoda;

	// Token: 0x0400063H RID: 1601
	public Material OutOfZesty;

	// Token: 0x0400063I RID: 1602
	private AudioQueueScript audioQueue;

	// Token: 0x0400063J RID: 1603
	public bool useEmptyMachine = false;

	// Token: 0x0400063K RID: 1604
	//private Player playerInput;

	public GameObject hud;

	public SongPlayer finalePlayer;

	public AudioClip ChaosEarlyLoop_Start;

	public AudioClip ChaosEarlyLoop;

	public AudioClip ChaosBuildup;

	public AudioClip ChaosFinalLoop;

    public GameObject npcs;

	public AudioClip door_Rattle;

	public GameObject birthdayBash_Lift;

	public GameObject birthdayBash_Party;

	public GameObject birthdayBash_Candle;

	public GameObject birthdayBash_glitchedSchool;

	public AudioClip birthdayBash_mus_Party;

	public GameObject[] birthdayBash_EntrancesToGlitchedSchool;

	public AudioClip birthdayBash_Blow;

	public GameObject birthdayBash_CandleLight;

	public Material SkyboxNormal;

	public MeshCollider birthdayBash_Fence;

	public ExitTriggerScript birthdayBash_CafeteriaExitTrigger;

	public bool birthdayBash_GlitchMode;

	public GameObject birthdayBash_NullSecret;

	public bool birthdayBash_FinaleGlitchMode;

	public AudioClip BAL_WOW;

	public GameObject birthdayBash_PuzzleFinishWall;

	public GameObject birthdayBash_redBaldloonPrefab;

	public GameObject birthdayBash_resultsHud;

	public bool birthdayBash_PartyTrueEndingBool;

	public GameObject demoResultsHud;

	public AudioClip BAL_DemoExplain;

	public GameObject null_NullLight;

	public GameObject null_SchoolNullLights;

	public Color null_AmbientColor;

	public Sprite null_Sprite;

    public GameObject null_startChalkEraser;

	public GameObject null_ChalkEraserPrefab;

	public AudioClip null_Jumpscare;

	public int null_EntranceID;

	public GameObject[] null_EntrancesBoss;

	public AudioClip null_Voiceline_PreBoss;

	public AudioClip null_Voiceline_HitSpeech;

	public AudioClip null_Hit;

	public AudioSource null_BossIntro;

	public SongPlayer null_BossLoop;

	public GameObject null_Boss;

	public AudioSource null_AudioDevice;

	public NullBossScript null_Script;

	public int null_Health;

	public AudioClip null_BossStartIntro;

	public SpriteRenderer null_SpriteRenderer;

	public Sprite null_SpriteNormal;

	public Sprite null_SpriteHit;

	public bool null_damageInProcess;

	public SongPlayer null_SongDrums;

	public float null_ActualTempo;

	public bool null_BossFinish;

    public GameObject null_ExitBlocks;

    private Dictionary<MeshFilter, Vector3[]> originalVertices;

    private Dictionary<MeshRenderer, Vector3> originalPositions = new Dictionary<MeshRenderer, Vector3>();

    public Material skybox_Black;

	public GameObject null_NullDeath;

	private bool null_NullDeath_keepCalm;

	public GameObject demo_NPCs;

	public int demo_MM_BonusAnswered;

	public Color lightRed;

	public Color darkRed;

	public Transform officeTrigger;

	public Material freerunSkybox;

    public ButtonCounterScript birthdayBash_RedBaldloonCounter;

    public ButtonCounterScript birthdayBash_BlueBaldloonCounter;

    public ButtonCounterScript birthdayBash_GreenBaldloonCounter;

    public ButtonCounterScript birthdayBash_PurpleBaldloonCounter;

    public ButtonCounterScript birthdayBash_OrangeBaldloonCounter;

	public GameObject demo_Events;

	private float RealFOV;

	public bool null_BossStarted;
}
