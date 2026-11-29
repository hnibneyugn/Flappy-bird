using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class FlappyBirdSceneBuilder
{
    private const string Root = "Assets/Flappy Bird";

    [MenuItem("Tools/Flappy Bird/Build Editable Scene")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        Directory.CreateDirectory(Root + "/Prefabs");
        Directory.CreateDirectory(Root + "/Animations");
        Directory.CreateDirectory(FlappyBirdArtBuilder.Art);
        Directory.CreateDirectory("Backups");
        var current = EditorSceneManager.GetActiveScene();
        if (current.isDirty && current.path == "Assets/Scenes/SampleScene.unity") EditorSceneManager.SaveScene(current);
        if (!File.Exists("Backups/SampleScene.BeforeAssetRefactor.unity"))
            File.Copy("Assets/Scenes/SampleScene.unity", "Backups/SampleScene.BeforeAssetRefactor.unity");
        FlappyBirdArtBuilder.Create();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var backgroundSprite = ImportSprite(FlappyBirdArtBuilder.Art + "/DayBackground.png");
        var pipeSprite = ImportSprite(FlappyBirdArtBuilder.Art + "/GreenPipe.png");
        var groundSprite = ImportSprite(Root + "/Sprites/Ground.png");
        var frames = new Sprite[3];
        for (var i = 0; i < frames.Length; i++) frames[i] = ImportSprite(FlappyBirdArtBuilder.Art + "/Bird" + i + ".png");
        var controller = CreateAnimator(frames);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true;
        camera.orthographicSize = 5.6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(78, 192, 202, 255);
        camera.allowHDR = false;
        var viewport = camera.gameObject.AddComponent<PortraitCamera>();
        Set(viewport, "gameCamera", camera);
        var world = new GameObject("World").transform;
        var background = SpriteObject("Background", backgroundSprite, world, Vector2.zero, new Vector2(6.3f, 11.2f), -10);
        Set(viewport, "background", background);

        var groundRoot = new GameObject("Ground", typeof(BoxCollider2D));
        groundRoot.transform.position = new Vector3(0, -4.85f, 0);
        groundRoot.GetComponent<BoxCollider2D>().size = new Vector2(22.5f, 1.5f);
        var tiles = new Transform[3];
        for (var i = 0; i < 3; i++)
            tiles[i] = SpriteObject("Tile " + i, groundSprite, groundRoot.transform, new Vector2((i - 1) * 7.5f, 0), new Vector2(7.5f, 1.5f), 5).transform;
        SetArray(groundRoot.AddComponent<GroundScroller>(), "tiles", tiles);
        var ground = SaveAndPlace(groundRoot, world).GetComponent<GroundScroller>();
        Set(viewport, "ground", ground);

        var birdRoot = new GameObject("Bird", typeof(Rigidbody2D), typeof(CircleCollider2D));
        var body = birdRoot.GetComponent<Rigidbody2D>();
        body.simulated = false;
        body.gravityScale = 1.85f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        birdRoot.GetComponent<CircleCollider2D>().radius = .22f;
        var visual = SpriteObject("Visual", frames[0], birdRoot.transform, Vector2.zero, new Vector2(.68f, .48f), 2);
        var animator = visual.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        var birdComponent = birdRoot.AddComponent<BirdController>();
        Set(birdComponent, "body", body); Set(birdComponent, "animator", animator); Set(birdComponent, "visual", visual.transform);
        var bird = SaveAndPlace(birdRoot, world).GetComponent<BirdController>();
        bird.transform.position = new Vector3(0, .5f, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(bird.transform);

        var pipeRoot = new GameObject("PipePair", typeof(Rigidbody2D));
        var pipeBody = pipeRoot.GetComponent<Rigidbody2D>();
        pipeBody.bodyType = RigidbodyType2D.Kinematic;
        pipeBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        var lower = SpriteObject("Lower Pipe", pipeSprite, pipeRoot.transform, new Vector2(0, -5.35f), new Vector2(1.05f, 8), 0);
        lower.gameObject.AddComponent<BoxCollider2D>();
        var upper = SpriteObject("Upper Pipe", pipeSprite, pipeRoot.transform, new Vector2(0, 5.35f), new Vector2(1.05f, 8), 0);
        upper.flipY = true;
        upper.gameObject.AddComponent<BoxCollider2D>();
        var gate = new GameObject("Score Zone", typeof(BoxCollider2D));
        gate.transform.SetParent(pipeRoot.transform, false);
        gate.transform.localPosition = new Vector3(1.05f, 0, 0);
        gate.GetComponent<BoxCollider2D>().isTrigger = true;
        gate.GetComponent<BoxCollider2D>().size = new Vector2(.05f, 2.7f);
        Set(pipeRoot.AddComponent<PipePair>(), "body", pipeBody);
        var firstPipe = SaveAndPlace(pipeRoot, world).GetComponent<PipePair>();
        firstPipe.transform.position = new Vector3(2.15f, .5f, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(firstPipe.transform);
        var ceiling = new GameObject("Ceiling", typeof(BoxCollider2D));
        ceiling.transform.SetParent(world);
        ceiling.transform.position = new Vector3(0, 5.85f, 0);
        ceiling.GetComponent<BoxCollider2D>().size = new Vector2(20, .5f);

        var spawner = new GameObject("Pipe Spawner").AddComponent<PipeSpawner>();
        Set(spawner, "pipePrefab", AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/PipePair.prefab").GetComponent<PipePair>());
        Set(spawner, "firstPipe", firstPipe); Set(spawner, "pipeContainer", world);
        var audio = CreateAudio();
        var ui = CreateUI(camera);
        var manager = new GameObject("Game Manager").AddComponent<GameManager>();
        Set(manager, "bird", bird); Set(manager, "pipeSpawner", spawner); Set(manager, "ground", ground);
        Set(manager, "ui", ui); Set(manager, "audioPlayer", audio);
        new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/SampleScene.unity");
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        Debug.Log("Saved editable SampleScene, five prefabs and Bird animation assets.");
        FrameScene();
    }

    private static AnimatorController CreateAnimator(Sprite[] frames)
    {
        var path = Root + "/Animations/BirdFlap.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.frameRate = 10;
        var keys = new ObjectReferenceKeyframe[5];
        var order = new[] { 0, 1, 2, 1, 0 };
        for (var i = 0; i < keys.Length; i++) keys[i] = new ObjectReferenceKeyframe { time = i / 10f, value = frames[order[i]] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        var controllerPath = Root + "/Animations/Bird.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath)
            ?? AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var machine = controller.layers[0].stateMachine;
        AnimatorState state = null;
        foreach (var child in machine.states) if (child.state.name == "Flap") state = child.state;
        if (state == null) state = machine.AddState("Flap");
        state.motion = clip;
        machine.defaultState = state;
        EditorUtility.SetDirty(clip); EditorUtility.SetDirty(controller);
        return controller;
    }

    private static GameAudio CreateAudio()
    {
        var obj = new GameObject("GameAudio", typeof(AudioSource));
        var source = obj.GetComponent<AudioSource>();
        source.playOnAwake = false;
        var audio = obj.AddComponent<GameAudio>();
        Set(audio, "source", source);
        Set(audio, "flap", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/flap_sfx.ogg"));
        Set(audio, "score", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/score_sfx.ogg"));
        Set(audio, "hit", AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/hit_sfx.ogg"));
        return SaveAndPlace(obj, null).GetComponent<GameAudio>();
    }

    private static GameUI CreateUI(Camera camera)
    {
        var obj = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.sortingOrder = 100;
        canvas.planeDistance = 1;
        var scaler = obj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(540, 960);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var score = Text(obj.transform, "Score", new Vector2(.2f, .8f), new Vector2(.8f, .95f), "0", 72, Color.white);
        score.fontStyle = FontStyle.Bold;
        var outline = score.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, .45f); outline.effectDistance = new Vector2(3, -3);
        var best = Text(obj.transform, "Best Score", new Vector2(.1f, .75f), new Vector2(.9f, .8f), "KỶ LỤC  0", 22, Color.white);
        var panel = new GameObject("Round Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(obj.transform, false);
        Anchors((RectTransform)panel.transform, new Vector2(.06f, .28f), new Vector2(.94f, .66f));
        panel.GetComponent<Image>().color = new Color32(12, 43, 52, 255);
        panel.GetComponent<Image>().raycastTarget = false;
        var title = Text(panel.transform, "Title", new Vector2(.04f, .66f), new Vector2(.96f, .91f), "FLAPPY BIRD", 42, Color.white);
        title.fontStyle = FontStyle.Bold;
        var hint = Text(panel.transform, "Instructions", new Vector2(.07f, .34f), new Vector2(.93f, .65f), "Nhấn Space hoặc chạm để bắt đầu.", 22, new Color32(194, 232, 228, 255));
        var button = new GameObject("Play Button", typeof(RectTransform), typeof(Image), typeof(Button));
        button.transform.SetParent(panel.transform, false);
        Anchors((RectTransform)button.transform, new Vector2(.18f, .09f), new Vector2(.82f, .29f));
        button.GetComponent<Image>().color = new Color32(255, 199, 75, 255);
        var label = Text(button.transform, "Label", Vector2.zero, Vector2.one, "CHƠI NGAY", 25, new Color32(45, 42, 28, 255));
        label.fontStyle = FontStyle.Bold;
        Text(obj.transform, "Controls", new Vector2(.04f, .015f), new Vector2(.96f, .07f), "SPACE / CLICK / CHẠM ĐỂ BAY", 17, new Color32(29, 56, 51, 255));
        var ui = obj.AddComponent<GameUI>();
        Set(ui, "scoreText", score); Set(ui, "bestText", best); Set(ui, "roundPanel", panel);
        Set(ui, "titleText", title); Set(ui, "hintText", hint); Set(ui, "playButton", button.GetComponent<Button>()); Set(ui, "buttonText", label);
        // Keep the Scene view clear; GameManager shows the panel on entering Play Mode.
        panel.SetActive(false);
        obj.SetActive(false);
        var instance = SaveAndPlace(obj, null);
        instance.GetComponent<Canvas>().worldCamera = camera;
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.GetComponent<Canvas>());
        return instance.GetComponent<GameUI>();
    }

    private static UnityEngine.UI.Text Text(Transform parent, string name, Vector2 min, Vector2 max, string value, int size, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(UnityEngine.UI.Text));
        obj.transform.SetParent(parent, false);
        Anchors((RectTransform)obj.transform, min, max);
        var text = obj.GetComponent<UnityEngine.UI.Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value; text.fontSize = size; text.color = color;
        text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
        return text;
    }

    private static void Anchors(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static GameObject SaveAndPlace(GameObject obj, Transform parent)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(obj, Root + "/Prefabs/" + obj.name + ".prefab");
        UnityEngine.Object.DestroyImmediate(obj);
        return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
    }

    private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var data = new SerializedObject(target);
        data.FindProperty(field).objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(UnityEngine.Object target, string field, Transform[] values)
    {
        var data = new SerializedObject(target);
        var array = data.FindProperty(field); array.arraySize = values.Length;
        for (var i = 0; i < values.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static SpriteRenderer SpriteObject(string name, Sprite sprite, Transform parent, Vector2 position, Vector2 size, int order)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false); obj.transform.localPosition = position;
        obj.transform.localScale = new Vector3(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y, 1);
        var renderer = obj.AddComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sortingOrder = order;
        return renderer;
    }

    private static Sprite ImportSprite(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100; importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false; importer.alphaIsTransparency = true;
        importer.npotScale = TextureImporterNPOTScale.None; importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void FrameScene()
    {
        var ground = GameObject.Find("Ground");
        if (ground != null) Selection.activeGameObject = ground;
        var view = SceneView.lastActiveSceneView;
        if (view == null) return;
        view.in2DMode = true;
        view.LookAt(Vector3.zero, Quaternion.identity, 6.8f, true, true);
        view.Repaint();
    }

}
