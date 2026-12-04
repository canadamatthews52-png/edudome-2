using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(Transform))]
public class MapEditor_TileSnappingScript : Editor
{
    void OnSceneGUI()
    {
        // Check if the currently selected GameObject has the correct tag
        if (Selection.activeTransform != null && Selection.activeTransform.tag.StartsWith("MapEditorTile"))
        {
            Transform selectedTransform = Selection.activeTransform;
            Vector3 position = selectedTransform.position;

            // Snap position to the nearest 10 units with an offset of 5
            float snapValue = 10f;
            float offset = 5f;

            position.x = Mathf.Round((position.x - offset) / snapValue) * snapValue + offset;
            position.y = offset; // Keeping y as a fixed offset value
            position.z = Mathf.Round((position.z - offset) / snapValue) * snapValue + offset;

            // Update the GameObject's position
            selectedTransform.position = position;
        }
    }
}
#endif
