using UnityEngine;
#if UNITY_EDITOR   
[CreateAssetMenu(fileName = "ObjectData_MapTiles", menuName = "ScriptableObjects/ObjectData_MapTiles", order = 1)]
public class ObjectData_MapTiles : ScriptableObject
{
    public GameObject[] mapTiles;
}
#endif