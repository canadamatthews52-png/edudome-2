using UnityEngine;
#if UNITY_EDITOR   
[CreateAssetMenu(fileName = "ObjectData_Halls", menuName = "ScriptableObjects/ObjectData_Halls", order = 1)]
public class ObjectData_Halls : ScriptableObject
{
    public GameObject[] halls;
}
#endif