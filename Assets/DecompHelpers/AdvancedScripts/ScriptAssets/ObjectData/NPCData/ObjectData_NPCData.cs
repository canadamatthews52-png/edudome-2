using UnityEngine;
#if UNITY_EDITOR   
[CreateAssetMenu(fileName = "ObjectData_NPCData", menuName = "ScriptableObjects/ObjectData_NPCData", order = 1)]
public class ObjectData_NPCData : ScriptableObject
{
    public GameObject NPCTemplate;
}
#endif