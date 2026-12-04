using UnityEngine;

public class AbodiButtonScript : MonoBehaviour
{
    public string url = "https://gamebanana.com/members/3117916";

    public void OpenURL()
    {
        Application.OpenURL(url);
    }
}
