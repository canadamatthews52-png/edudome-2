using UnityEngine;
#if UNITY_EDITOR   
[CreateAssetMenu(fileName = "ObjectData_Material", menuName = "ScriptableObjects/ObjectData_Material", order = 1)]
public class ObjectData_Material : ScriptableObject
{
    public Material[] Material;
    public Material[] Posters;
}
#endif