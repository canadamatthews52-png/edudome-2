using UnityEngine;
using UnityEditor;
using System;
using Random = UnityEngine.Random;

#if UNITY_EDITOR
public class MainEditorStuff : EditorWindow
{
    [SerializeField] private GameObject vendingMachine;
    [SerializeField] private Texture2D mainTexture;
    [SerializeField] private Texture2D usedTexture;
    [SerializeField] private int ID;

    [MenuItem("Decompile Editor/Add/Vending Machine")]
    public static void ShowVendingMachineWindow()
    {
        VendingMachineWindow.ShowWindow();
    }

    [MenuItem("Decompile Editor/Editors/Map Editor")]
    public static void ShowMapEditorWindow()
    {
        MapEditorWindow.ShowWindow();
    }

    [MenuItem("Decompile Editor/Add/NPC")]
    public static void ShowNPCWindow()
    {
        AddNPCWindow.ShowWindow();
    }

    public class VendingMachineWindow : EditorWindow
    {
        [SerializeField] private static GameObject vendingMachine;
        [SerializeField] private static Texture2D mainTexture;
        [SerializeField] private static Texture2D usedTexture;
        [SerializeField] private static Texture2D sideTexture;
        [SerializeField] private static string machineName;
        [SerializeField] private static int ID;

        public static void ShowWindow()
        {
            GetWindow<VendingMachineWindow>("Add Vending Machine");
            vendingMachine = FindBlankMachine();
        }

        void OnGUI()
        {
            vendingMachine = (GameObject)EditorGUILayout.ObjectField("GameObject:", vendingMachine, typeof(GameObject), false);
            mainTexture = (Texture2D)EditorGUILayout.ObjectField("Main Texture:", mainTexture, typeof(Texture2D), false);
            usedTexture = (Texture2D)EditorGUILayout.ObjectField("Used Texture:", usedTexture, typeof(Texture2D), false);
            sideTexture = (Texture2D)EditorGUILayout.ObjectField("Side Texture:", sideTexture, typeof(Texture2D), false);

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Machine Name:", GUILayout.Width(100));
            machineName = EditorGUILayout.TextField(machineName);
            EditorGUILayout.EndHorizontal();

            ID = EditorGUILayout.IntField("ID:", ID);

            if (GUILayout.Button("Create"))
            {
                CreateVendingMachine();
                this.Close();
                EditorUtility.DisplayDialog("Success", "Vending machine generated.", "OK");
            }
        }

        private void CreateVendingMachine()
        {
            if (vendingMachine != null && mainTexture != null && usedTexture != null)
            {
                GameObject newVendingMachine = Instantiate(vendingMachine, new Vector3(-14, 4, 9), Quaternion.identity);
                VendingMachineScript vmScript = newVendingMachine.GetComponent<VendingMachineScript>();

                if (vmScript != null)
                {
                    Material normalMaterial = new Material(Shader.Find("Legacy Shaders/Diffuse"));
                    normalMaterial.mainTexture = mainTexture;
                    vmScript.normalMaterial = normalMaterial;

                    Material usedMaterial = new Material(Shader.Find("Legacy Shaders/Diffuse"));
                    usedMaterial.mainTexture = usedTexture;
                    vmScript.usedMaterial = usedMaterial;

                    vmScript.ID = ID;
                    vmScript.front.material = normalMaterial;
                    Material material = new Material(Shader.Find("Legacy Shaders/Diffuse"));
                    material.mainTexture = sideTexture;
                    vmScript.left.material = material;
                    vmScript.right.material = material;
                    vmScript.sideMaterial = material;
                    newVendingMachine.name = machineName + "Machine";
                    newVendingMachine.tag = "CustomVendingMachine";
                }
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Please assign all fields.", "OK");
            }
        }

        private static GameObject FindBlankMachine()
        {
            string[] guids = AssetDatabase.FindAssets("BlankMachine t:GameObject");

            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                return AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            else
            {
                Debug.LogWarning("No BlankMachine found in the project.");
                return null;
            }
        }
    }

    public class MapEditorWindow : EditorWindow
    {
        [SerializeField] private ObjectData_Halls ODH;
        [SerializeField] private ObjectData_MapTiles ODMT;
        [SerializeField] private ObjectData_Material ODM;
        [SerializeField] private Vector2Int TileCreationPosition;
        [SerializeField] private bool HavePosters;

        public static void ShowWindow()
        {
            GetWindow<MapEditorWindow>("Map Editor");
        }

        void OnGUI()
        {
            GUILayout.Label("Map Editor", EditorStyles.boldLabel);
            ODH = (ObjectData_Halls)EditorGUILayout.ObjectField("ObjectData_Halls:", ODH, typeof(ObjectData_Halls), false);
            ODMT = (ObjectData_MapTiles)EditorGUILayout.ObjectField("ObjectData_MapTiles:", ODMT, typeof(ObjectData_MapTiles), false);
            ODM = (ObjectData_Material)EditorGUILayout.ObjectField("ObjectData_Material:", ODM, typeof(ObjectData_Material), false);
            TileCreationPosition = EditorGUILayout.Vector2IntField("Tile Creation Position:", TileCreationPosition);
            HavePosters = EditorGUILayout.Toggle("Have Posters:", HavePosters);

            if (GUILayout.Button("Add Tile (To make map)"))
            {
                AddTile();
            }

            if (GUILayout.Button("Generate Map"))
            {
                GenerateMap();
            }
        }

        private void AddTile()
        {
            if (ODMT != null && ODMT.mapTiles.Length > 0 && ODMT.mapTiles[0] != null)
            {
                GameObject newTile = Instantiate(ODMT.mapTiles[0], new Vector3(TileCreationPosition.x * 5, 5, TileCreationPosition.y * 5), Quaternion.identity);
                newTile.tag = "MapEditorTile_Normal";
                EditorUtility.DisplayDialog("Success", "Tile added.", "OK");
                Selection.activeObject = newTile;
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Tile prefab _MapEditor_Tile_Normal not found.", "OK");
            }
        }

        private void AddDeco(GameObject g)
        {
            foreach (Transform t in g.transform)
            {
                if (!t.gameObject.name.StartsWith("Ceiling"))
                {
                    continue;
                }
                MeshRenderer r = t.GetComponent<MeshRenderer>();
                if (Random.Range(1, 7) == 1)
                {
                    r.material = ODM.Material[0];
                }
            }
            if (HavePosters)
            {
                if (Random.Range(1, 15) == 1)
                {
                    foreach (Transform t in g.transform)
                    {
                        if (!t.gameObject.name.StartsWith("Wall"))
                        {
                            continue;
                        }
                        t.GetComponent<MeshRenderer>().material = ODM.Posters[Random.Range(0, ODM.Posters.Length)];
                        break;
                    }
                }
            }
        }

        private void GenerateMap()
        {
            GameObject[] tiles = GameObject.FindGameObjectsWithTag("MapEditorTile_Normal");
            GameObject newEnv = new GameObject("CustomEnvironment");

            foreach (GameObject tile in tiles)
            {
                Collider[] tileToLeft = Physics.OverlapSphere(tile.transform.position + (Vector3.left * 10f), 1f);
                Collider[] tileToFront = Physics.OverlapSphere(tile.transform.position + (Vector3.forward * 10f), 1f);
                Collider[] tileToRight = Physics.OverlapSphere(tile.transform.position + (Vector3.right * 10f), 1f);
                Collider[] tileToBack = Physics.OverlapSphere(tile.transform.position + (Vector3.back * 10f), 1f);

                bool isTileFront = tileToFront.Length > 0;
                bool isTileBack = tileToBack.Length > 0;
                bool isTileLeft = tileToLeft.Length > 0;
                bool isTileRight = tileToRight.Length > 0;

                if (isTileLeft && isTileFront && isTileBack && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[4]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileFront && isTileBack)
                {
                    GameObject g = Instantiate(ODH.halls[5]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileFront && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[6]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileBack && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[7]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileFront && isTileBack && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[14]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileBack)
                {
                    GameObject g = Instantiate(ODH.halls[3]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[0]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileFront && isTileBack)
                {
                    GameObject g = Instantiate(ODH.halls[1]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileBack && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[8]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft && isTileFront)
                {
                    GameObject g = Instantiate(ODH.halls[2]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileFront && isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[13]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileBack)
                {
                    GameObject g = Instantiate(ODH.halls[9]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileRight)
                {
                    GameObject g = Instantiate(ODH.halls[10]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileFront)
                {
                    GameObject g = Instantiate(ODH.halls[11]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
                if (isTileLeft)
                {
                    GameObject g = Instantiate(ODH.halls[12]);
                    g.transform.position = tile.transform.position - new Vector3(0, 5, 0);
                    g.transform.parent = newEnv.transform;
                    AddDeco(g);
                    continue;
                }
            }

            foreach (GameObject tile in tiles)
            {
                DestroyImmediate(tile);
            }

            EditorUtility.DisplayDialog("Success", "Map generated.", "OK");
        }
    }
    public class AddNPCWindow : EditorWindow
    {
        [SerializeField] private ObjectData_NPCData ODND;
        [SerializeField] private Sprite Sprite;

        public static void ShowWindow()
        {
            GetWindow<AddNPCWindow>("Add NPC");
        }

        void OnGUI()
        {
            ODND = (ObjectData_NPCData)EditorGUILayout.ObjectField("ObjectData_NPCData:", ODND, typeof(ObjectData_NPCData), false);
            Sprite = (Sprite)EditorGUILayout.ObjectField("NPC Sprite:", Sprite, typeof(Sprite), false);
            if (GUILayout.Button("Create"))
            {
                GameObject g = Instantiate(ODND.NPCTemplate);
                SpriteRenderer r = g.transform.GetChild(0).GetComponent<SpriteRenderer>();
                r.sprite = Sprite;
                g.GetComponent<NPC_Custom>().player = FindObjectOfType<PlayerScript>().transform;
                this.Close();
                EditorUtility.DisplayDialog("Success", "Custom NPC generated. Customize other settings in the NPC GameObject.", "OK");
                Selection.activeGameObject = g;
            }
        }
    }


}
#endif
