using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class DemoBuilder
{
    const string ScenePath = "Assets/BaldiaDemo.unity";
    static Dictionary<Color, Material> mats;

    static GameObject Shape(PrimitiveType t, Transform parent, Vector3 pos, Vector3 scale, Color c, bool solid = true)
    {
        var g = GameObject.CreatePrimitive(t);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        if (!mats.TryGetValue(c, out var m)) mats[c] = m = new Material(Shader.Find("Standard")) { color = c };
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }
    static GameObject Box(Transform p, Vector3 pos, Vector3 s, Color c, bool solid = true)
        => Shape(PrimitiveType.Cube, p, pos, s, c, solid);

    static void Street(Transform root)
    {
        Box(root, new Vector3(0, -0.5f, 0), new Vector3(30, 1, 90), new Color(.55f, .47f, .36f));
        Box(root, new Vector3(0, .005f, 0), new Vector3(7, .01f, 90), new Color(.18f, .18f, .19f), false);
        Color[] paint = { new Color(.85f,.75f,.55f), new Color(.6f,.75f,.7f), new Color(.8f,.55f,.45f), new Color(.82f,.82f,.78f) };
        Color door = new Color(.1f, .3f, .25f), dark = new Color(.12f, .12f, .12f);
        var rng = new System.Random(7);
        for (int i = 0; i < 14; i++)
            foreach (int s in new[] { -1, 1 })
            {
                float z = -39 + i * 6, h = 3.2f * rng.Next(1, 4);
                if (s == 1 && i == 9) continue; // mosque plot
                Box(root, new Vector3(s * 8, h / 2, z), new Vector3(6, h, 5.8f), paint[rng.Next(4)]);
                Box(root, new Vector3(s * 8, h + .35f, z), new Vector3(6.1f, .7f, 5.9f), paint[rng.Next(4)]);
                bool shop = i % 3 == 0;
                Box(root, new Vector3(s * 4.98f, 1.15f, z), new Vector3(.08f, 2.3f, shop ? 4 : 1.3f), shop ? dark : door, false);
                if (shop) Box(root, new Vector3(s * 4.5f, 2.7f, z), new Vector3(1, .1f, 4.6f), paint[2], false);
                for (float y = 4.6f; y < h; y += 3.2f)
                    Box(root, new Vector3(s * 4.98f, y, z), new Vector3(.08f, 1.1f, 1.6f), dark, false);
            }
        Color white = new Color(.93f, .93f, .88f), green = new Color(.05f, .45f, .25f);
        Box(root, new Vector3(9, 2.5f, 15), new Vector3(7, 5, 5.8f), white);
        Shape(PrimitiveType.Sphere, root, new Vector3(9, 5, 15), new Vector3(4, 4, 4), green, false);
        Shape(PrimitiveType.Cylinder, root, new Vector3(6, 5, 12.5f), new Vector3(.8f, 5, .8f), white);
        Shape(PrimitiveType.Sphere, root, new Vector3(6, 10.2f, 12.5f), Vector3.one, green, false);
        for (int z = -36; z <= 36; z += 18)
            Shape(PrimitiveType.Cylinder, root, new Vector3(-4.2f, 3.5f, z), new Vector3(.25f, 3.5f, .25f), dark);
        foreach (float y in new[] { 6.3f, 6.8f })
            Box(root, new Vector3(-4.2f, y, 0), new Vector3(.03f, .03f, 72), dark, false);
        foreach (int e in new[] { -1, 1 })
            Box(root, new Vector3(0, 1.5f, e * 45), new Vector3(30, 3, 1), paint[0]);
        foreach (int s in new[] { -1, 1 })
            Box(root, new Vector3(s * 15, 1.5f, 0), new Vector3(1, 3, 90), paint[0]);
    }

    static Transform Person(Transform parent)
    {
        var p = new GameObject("Model").transform;
        p.SetParent(parent, false);
        Color cloth = new Color(.2f, .35f, .55f);
        Shape(PrimitiveType.Capsule, p, new Vector3(0, 1.05f, 0), new Vector3(.5f, .45f, .35f), cloth, false);
        Shape(PrimitiveType.Sphere, p, new Vector3(0, 1.67f, 0), Vector3.one * .3f, new Color(.65f, .45f, .32f), false);
        foreach (float x in new[] { -.13f, .13f })
            Box(p, new Vector3(x, .33f, 0), new Vector3(.18f, .66f, .2f), cloth, false);
        return p;
    }

    static RectTransform UI(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, float alpha)
    {
        var g = new GameObject(name, typeof(RectTransform), typeof(Image));
        var r = (RectTransform)g.transform;
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = pos; r.sizeDelta = size;
        g.GetComponent<Image>().color = new Color(0, 0, 0, alpha);
        return r;
    }
    static Text Label(RectTransform p, string s)
    {
        var g = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var r = (RectTransform)g.transform;
        r.SetParent(p, false);
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.sizeDelta = Vector2.zero;
        var t = g.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = s; t.fontSize = 34; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        return t;
    }
    static TouchPad Pad(RectTransform r, TouchPad.Kind k)
    {
        var p = r.gameObject.AddComponent<TouchPad>(); p.kind = k; return p;
    }
    static Button Btn(string s, Transform p, Vector2 anchor, Vector2 pos, out Text label)
    {
        var r = UI(s, p, anchor, pos, new Vector2(360, 110), .6f);
        label = Label(r, s);
        return r.gameObject.AddComponent<Button>();
    }

    [MenuItem("Karachi Life/1. Create Demo Scene")]
    public static void CreateScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        mats = new Dictionary<Color, Material>();
        var street = new GameObject("BaldiaStreet").transform;
        Street(street);
        foreach (var t in street.GetComponentsInChildren<Transform>()) t.gameObject.isStatic = true;
        var sun = Object.FindFirstObjectByType<Light>();
        sun.shadows = LightShadows.Soft; sun.color = new Color(1, .94f, .82f);

        var player = new GameObject("Player").AddComponent<PlayerController>();
        player.transform.position = new Vector3(0, .1f, -30);
        var pc = player.GetComponent<CharacterController>();
        pc.height = 1.8f; pc.radius = .3f; pc.center = Vector3.up * .9f;
        Person(player.transform);

        var bike = new GameObject("Honda125 (placeholder)").AddComponent<Motorcycle>();
        bike.transform.position = new Vector3(1.8f, .1f, -27);
        var bc = bike.GetComponent<CharacterController>();
        bc.height = 1.6f; bc.radius = .4f; bc.center = Vector3.up * .8f;
        bike.body = new GameObject("Body").transform;
        bike.body.SetParent(bike.transform, false);
        Color black = new Color(.05f, .05f, .05f), red = new Color(.7f, .04f, .04f);
        foreach (float z in new[] { -.65f, .65f })
            Shape(PrimitiveType.Cylinder, bike.body, new Vector3(0, .32f, z), new Vector3(.64f, .06f, .64f), black, false)
                .transform.localRotation = Quaternion.Euler(0, 0, 90);
        Box(bike.body, new Vector3(0, .5f, 0), new Vector3(.25f, .3f, .7f), Color.gray, false);
        Box(bike.body, new Vector3(0, .78f, .22f), new Vector3(.32f, .24f, .48f), red, false);
        Box(bike.body, new Vector3(0, .76f, -.33f), new Vector3(.28f, .12f, .68f), black, false);
        Box(bike.body, new Vector3(0, 1.05f, .55f), new Vector3(.75f, .05f, .05f), black, false);
        Box(bike.body, new Vector3(0, .9f, .68f), new Vector3(.22f, .22f, .16f), red, false);
        var rider = Person(bike.body);
        rider.localPosition = new Vector3(0, .15f, -.2f);
        bike.rider = rider.gameObject; bike.rider.SetActive(false);

        var canvas = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var cs = canvas.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080); cs.matchWidthOrHeight = 1;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var c = canvas.transform;

        var area = UI("Look", c, Vector2.zero, Vector2.zero, Vector2.zero, 0);
        area.anchorMax = Vector2.one;
        var look = Pad(area, TouchPad.Kind.Look);
        var joy = UI("Joystick", c, Vector2.zero, new Vector2(260, 250), new Vector2(300, 300), .3f);
        var stick = Pad(joy, TouchPad.Kind.Joystick);
        stick.knob = UI("Knob", joy, new Vector2(.5f, .5f), Vector2.zero, new Vector2(120, 120), .6f);
        stick.knob.GetComponent<Image>().raycastTarget = false;

        var drive = UI("Drive", c, Vector2.right, Vector2.zero, Vector2.zero, 0);
        var g = UI("Gas", drive, Vector2.zero, new Vector2(-190, 300), new Vector2(220, 220), .5f);
        var b = UI("Brake", drive, Vector2.zero, new Vector2(-440, 170), new Vector2(200, 200), .5f);
        Label(g, "GAS"); Label(b, "BRAKE");

        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        gm.enterButton = Btn("RIDE", c, new Vector2(1, .5f), new Vector2(-220, 80), out gm.enterLabel);
        gm.pauseButton = Btn("PAUSE", c, Vector2.one, new Vector2(-220, -90), out _);
        var menu = UI("PauseMenu", c, new Vector2(.5f, .5f), Vector2.zero, new Vector2(4000, 2000), .8f);
        gm.resumeButton = Btn("RESUME", menu, new Vector2(.5f, .5f), new Vector2(0, 80), out _);
        gm.qualityButton = Btn("GRAPHICS", menu, new Vector2(.5f, .5f), new Vector2(0, -80), out gm.qualityLabel);
        menu.gameObject.SetActive(false);

        var cam = Camera.main.gameObject.AddComponent<OrbitCamera>();
        cam.target = player.transform; cam.look = look;
        player.stick = stick; player.cam = cam.transform;
        bike.stick = stick; bike.gas = Pad(g, TouchPad.Kind.Button); bike.brake = Pad(b, TouchPad.Kind.Button);
        gm.player = player; gm.bike = bike; gm.cam = cam;
        gm.pauseMenu = menu.gameObject; gm.driveControls = drive.gameObject;

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Demo scene created. Press Play to test.");
    }

    static void Configure()
    {
        PlayerSettings.productName = "Karachi Life";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.example.karachilife");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
    }

    // Unity Build Automation pre-export hook. Keep this fully non-interactive:
    // cloud workers have no user to answer save/confirmation dialogs.
    public static void PreExport()
    {
        CreateSceneInternal(false);
        Configure();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Karachi Life: cloud build scene and Android settings prepared.");
    }

    [MenuItem("Karachi Life/2. Build Android APK")]
    public static void BuildApk()
    {
        if (!System.IO.File.Exists(ScenePath)) { Debug.LogError("Create the demo scene first."); return; }
        Configure();
        System.IO.Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/KarachiLife.apk",
            BuildTarget.Android, BuildOptions.None);
        Debug.Log("Build result: " + report.summary.result);
    }
}
