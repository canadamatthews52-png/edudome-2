using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DitherLoadScript : MonoBehaviour
{
    private void Start()
    {
        if(PlayerPrefs.HasKey("GetLoadPosition_X") & PlayerPrefs.HasKey("GetLoadPosition_Y"))
        {
            this.loadRect.localPosition = new Vector2(PlayerPrefs.GetFloat("GetLoadPosition_X"), PlayerPrefs.GetFloat("GetLoadPosition_Y"));
        }
        this.Close();
    }
    public void Close()
    {
        anim.SetTrigger("Close");
        base.StartCoroutine(this.DelayClose());
    }
    private IEnumerator DelayClose()
    {
        yield return new WaitForSecondsRealtime(animLoad.length);
        this.parentOfLoadDither.SetActive(false);
    }
    public AnimationClip animLoad;
    public Animator anim;
    public GameObject parentOfLoadDither;
    public RectTransform loadRect;
    public GameControllerScript gc;
}
