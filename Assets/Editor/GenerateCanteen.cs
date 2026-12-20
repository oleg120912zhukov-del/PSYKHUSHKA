#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using Psykhushka;

public static class GenerateCanteen {
    // GitHub Actions opens Unity in batch mode. Create the playable scene automatically
    // before the Android build, so no desktop editor interaction is required.
    [InitializeOnLoadMethod]
    static void EnsureCiScene() {
        if (System.Environment.GetEnvironmentVariable("CI") == "true" && !File.Exists("Assets/Scenes/Canteen.unity"))
            Generate();
    }

    [MenuItem("PSYKHUSHKA/Generate Canteen Greybox")]
    public static void Generate() {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Material wall = Make("Walls", new Color(.29f,.31f,.30f));
        Material floor = Make("Floor", new Color(.13f,.14f,.14f));
        Material metal = Make("OldMetal", new Color(.24f,.26f,.25f), .65f);
        Material wood = Make("OldWood", new Color(.20f,.15f,.11f));
        Cube("Floor", new Vector3(0,-.15f,0), new Vector3(14,.3f,18), floor);
        Cube("BackWall", new Vector3(0,2.1f,9), new Vector3(14,4.2f,.25f), wall);
        Cube("LeftWall", new Vector3(-7,2.1f,0), new Vector3(.25f,4.2f,18), wall);
        Cube("RightWall", new Vector3(7,2.1f,0), new Vector3(.25f,4.2f,18), wall);
        Cube("FrontWallLeft", new Vector3(-4.5f,2.1f,-9), new Vector3(5,4.2f,.25f), wall);
        Cube("FrontWallRight", new Vector3(4.5f,2.1f,-9), new Vector3(5,4.2f,.25f), wall);
        Cube("Ceiling", new Vector3(0,4.25f0,), new Vector3(14,.25f,18), wall);
        for (int z=-5; z<=5; z+=5) for (int x=-4; x<=4; x+=4) {
            Cube("DiningTable", new Vector3(x,.85f,z), new Vector3(2.4f,.18f,1.3f), wood);
            foreach (float dx in new float[]{-1f,1f}) foreach (float dz in new float[]{-.48f,.48f})
                Cube("TableLeg", new Vector3(x+dx,.4f,z+dz), new Vector3(.12f,.8f,.12f), metal);
        }
        var pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder); pot.name="CoveredStockpot_StoryProp"; pot.transform.position=new Vector3(0,.35f,2); pot.transform.localScale=new Vector3(1.1f,.7f,1.1f); pot.GetComponent<Renderer>().sharedMaterial=metal;
        var key = GameObject.CreatePrimitive(PrimitiveType.Sphere); key.name="CanteenKey"; key.transform.position=new Vector3(2,1.05f,-5); key.transform.localScale=Vector3.one*.22f; key.AddComponent<KeyPickup>();
        var door = Cube("LockedExitDoor", new Vector3(0,1.55f,-8.7f), new Vector3(2.4f,3.1f,.18f), wood); door.AddComponent<LockedDoor>();
        var player = new GameObject("Player"); player.transform.position=new Vector3(0,0,-6.8f);
        var cc=player.AddComponent<CharacterController>(); cc.height=1.7f; cc.radius=.32f; cc.center=new Vector3(0,.85f,0);
        var camObj=new GameObject("Main Camera"); camObj.tag="MainCamera"; camObj.transform.SetParent(player.transform); camObj.transform.localPosition=new Vector3(0,1.55f,0); var cam=camObj.AddComponent<Camera>(); camObj.AddComponent<AudioListener>();
        var fp=player.AddComponent<FirstPersonPlayer>(); var so=new SerializedObject(fp); so.FindProperty("cameraPivot").objectReferenceValue=camObj.transform; so.ApplyModifiedProperties();
        var inter=player.AddComponent<PlayerInteractor>(); inter.viewCamera=cam;
        CreateMobileHud(fp, inter);
        var lightObj=new GameObject("CeilingLight"); lightObj.transform.position=new Vector3(0,3.8f,0); var light=lightObj.AddComponent<Light>(); light.type=LightType.Point; light.range=11; light.intensity=2; light.color=new Color(1,.82f,.62f);
        RenderSettings.ambientLight=new Color(.12f,.13f,.13f); RenderSettings.fog=true; RenderSettings.fogColor=new Color(.12f,.13f,.13f); RenderSettings.fogDensity=.025f;
        Directory.CreateDirectory("Assets/Scenes");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Canteen.unity", true) };
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Canteen.unity"); AssetDatabase.SaveAssets();
        Debug.Log("PSYKHUSHKA: Canteen greybox generated. Keyboard/mouse test is available in Editor; mobile touch UI wiring is next.");
    }
    static void CreateMobileHud(FirstPersonPlayer player, PlayerInteractor interactor) {
        var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        var canvasObject = new GameObject("MobileHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920,1080);

        // Right half: transparent drag surface for camera look.
        var look = MakeUi("LookArea", canvasObject.transform, new Color(1,1,1,.005f), new Vector2(.48f,0), new Vector2(1,1));
        look.gameObject.AddComponent<TouchLookArea>().player = player;

        // Left thumbstick.
        var stick = MakeUi("Joystick", canvasObject.transform, new Color(.15f,.17f,.19f,.42f), new Vector2(.035f,.055f), new Vector2(.23f,.36f));
        var handle = MakeUi("Handle", stick, new Color(.75f,.78f,.8f,.65f), new Vector2(.25f,.25f), new Vector2(.75f,.75f));
        var joystick = stick.gameObject.AddComponent<TouchJoystick>(); joystick.player = player; joystick.handle = handle;

        // Large interaction control, suitable for touch screens.
        var buttonRect = MakeUi("InteractButton", canvasObject.transform, new Color(.18f,.2f,.22f,.82f), new Vector2(.82f,.07f), new Vector2(.97f,.22f));
        var button = buttonRect.gameObject.AddComponent<Button>(); button.targetGraphic = buttonRect.GetComponent<Image>();
        button.onClick.AddListener(interactor.Interact);
        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text)); labelObject.transform.SetParent(buttonRect,false);
        var labelRect = labelObject.GetComponent<RectTransform>(); labelRect.anchorMin=Vector2.zero; labelRect.anchorMax=Vector2.one; labelRect.offsetMin=Vector2.zero; labelRect.offsetMax=Vector2.zero;
        var text = labelObject.GetComponent<Text>(); text.text="ВЗАИМОДЕЙСТВИЕ"; text.alignment=TextAnchor.MiddleCenter; text.color=Color.white; text.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); text.resizeTextForBestFit=true;
    }

    static RectTransform MakeUi(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax) {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent,false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin=anchorMin; rect.anchorMax=anchorMax; rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
        var image = go.GetComponent<Image>(); image.color=color; image.raycastTarget=true; return rect;
    }

    static Material Make(string n, Color c, float metal=0) { var s=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"); var m=new Material(s){name=n,color=c}; if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metal); AssetDatabase.CreateAsset(m,"Assets/Materials/"+n+".mat"); return m; }
    static GameObject Cube(string n, Vector3 p, Vector3 s, Material m) { var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=n; g.transform.position=p; g.transform.localScale=s; g.GetComponent<Renderer>().sharedMaterial=m; return g; }
}
#endif
