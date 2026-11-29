using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class FlappyBirdGameplayCheck
{
    [MenuItem("Tools/Flappy Bird/Check Gameplay (Play Mode)")]
    public static void Run()
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
        var game = UnityEngine.Object.FindAnyObjectByType<GameManager>();
        if (game == null || !game.enabled) throw new InvalidOperationException("Open the authored SampleScene first.");
        var spawner = UnityEngine.Object.FindAnyObjectByType<PipeSpawner>();
        var bird = game.Bird.GetComponent<Rigidbody2D>();
        var initialPosition = bird.position;
        var oldBest = PlayerPrefs.GetInt("FlappyBird.BestScore", 0);
        var hadBest = PlayerPrefs.HasKey("FlappyBird.BestScore");
        var simulation = Physics2D.simulationMode;
        try
        {
            Physics2D.simulationMode = SimulationMode2D.Script;
            game.ResetRound();
            Expect(game.State == GameManager.RoundState.Ready && !bird.simulated, "Ready state holds bird still");
            game.StartRound();
            Step();
            Expect(bird.position.y > initialPosition.y, "Rigidbody2D flap moves upwards");
            var first = spawner.FirstPipe;
            var pipeBody = first.GetComponent<Rigidbody2D>();
            Teleport(pipeBody, new Vector2(bird.position.x - 1.05f, bird.position.y));
            Step();
            Expect(game.Score == 1 && first.HasScored, "Native score trigger awards a point");
            first.TryScore();
            Expect(game.Score == 1, "Each pair scores only once");

            Teleport(pipeBody, new Vector2(bird.position.x, bird.position.y + 1.5f));
            Step();
            Expect(game.State == GameManager.RoundState.GameOver, "Native pipe collider ends round");
            Expect(PlayerPrefs.GetInt("FlappyBird.BestScore", 0) >= 1, "Best score persists");
            first.TryScore();
            Expect(game.Score == 1, "No score after game over");

            game.StartRound();
            var spawned = spawner.SpawnPipe();
            var prefab = new SerializedObject(spawner).FindProperty("pipePrefab").objectReferenceValue;
            Expect(PrefabUtility.IsPartOfPrefabAsset(prefab) && spawned != first && spawned.GetComponentsInChildren<BoxCollider2D>().Length == 3,
                "Spawner instantiates the linked pipe prefab with colliders and score zone");
            game.ResetRound();
            Expect(spawner.SpawnedCount == 0 && game.Score == 0 && first.gameObject.activeSelf, "Restart clears spawned pipes and restores starter");

            game.StartRound(); Step(); Teleport(bird, new Vector2(0, -4.0f)); Step();
            var ground = UnityEngine.Object.FindAnyObjectByType<GroundScroller>().GetComponent<BoxCollider2D>();
            Expect(game.State == GameManager.RoundState.GameOver,
                "Native ground collider ends round; bird=" + bird.position + ", ground=" + ground.bounds + ", contact=" + bird.IsTouching(ground));
            game.StartRound(); Step(); Teleport(bird, new Vector2(0, 5.5f)); Step();
            Expect(game.State == GameManager.RoundState.GameOver, "Native ceiling collider ends round");

            var animator = game.Bird.GetComponentInChildren<Animator>();
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Flappy Bird/Animations/BirdFlap.anim");
            Expect(animator.runtimeAnimatorController != null && clip != null && AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                "Bird has a native looping animation and Animator Controller");
            var ui = UnityEngine.Object.FindAnyObjectByType<GameUI>();
            var uiData = new SerializedObject(ui);
            var button = (Button)uiData.FindProperty("playButton").objectReferenceValue;
            var title = (Text)uiData.FindProperty("titleText").objectReferenceValue;
            var label = (Text)uiData.FindProperty("buttonText").objectReferenceValue;
            var panel = (GameObject)uiData.FindProperty("roundPanel").objectReferenceValue;
            var visual = animator.transform;

            button.onClick.Invoke();
            Expect(game.State == GameManager.RoundState.Ready && !bird.simulated && bird.linearVelocity == Vector2.zero,
                "Replay button returns to Ready without a flap");
            Expect(panel.activeSelf && title.text == "FLAPPY BIRD" && label.text == "CHƠI NGAY" && game.Score == 0,
                "Replay restores the start screen and zero score");
            ExpectAngle(visual, 0, "Replay restores neutral bird rotation");
            button.onClick.Invoke();
            Expect(game.State == GameManager.RoundState.Playing && !panel.activeSelf,
                "A separate start-button click begins the next round");
            ExpectAngle(visual, 30, "A flap immediately tilts the bird up 30 degrees");
            var updateTilt = typeof(BirdController).GetMethod("UpdateTilt", BindingFlags.Instance | BindingFlags.NonPublic);
            updateTilt.Invoke(game.Bird, new object[] { .1f });
            var angle = Mathf.DeltaAngle(0, visual.localEulerAngles.z);
            Expect(angle < 30 && angle >= -30, "Without another flap the bird tips down smoothly");
            updateTilt.Invoke(game.Bird, new object[] { 10f });
            ExpectAngle(visual, -30, "Downward tilt stops at minus 30 degrees");
            game.Bird.Flap();
            ExpectAngle(visual, 30, "Another flap restores the upward 30-degree tilt");

            CheckPresentation(game);
            File.WriteAllText("Temp/FlappyBirdGameplayCheck.txt", "PASS: 36 checks: 20 gameplay/replay/tilt checks; ground stays still at start, moves only during play, stops at game over and replay; full viewport, background/ground coverage and rendered edges at 9:16, 1:1 and 16:9.");
            Debug.Log("Flappy Bird gameplay checks: PASS (36 checks).");
        }
        catch (Exception error)
        {
            File.WriteAllText("Temp/FlappyBirdGameplayCheck.txt", "FAIL: " + error);
            throw;
        }
        finally
        {
            Physics2D.simulationMode = simulation;
            if (hadBest) PlayerPrefs.SetInt("FlappyBird.BestScore", oldBest);
            else PlayerPrefs.DeleteKey("FlappyBird.BestScore");
            PlayerPrefs.Save();
            typeof(GameManager).GetProperty(nameof(GameManager.BestScore)).SetValue(game, oldBest);
            game.ResetRound();
        }
    }

    private static void Step() { Physics2D.SyncTransforms(); Physics2D.Simulate(.02f); }
    private static void Teleport(Rigidbody2D body, Vector2 position)
    {
        body.position = position;
        body.transform.position = position;
    }
    private static void Expect(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void ExpectAngle(Transform visual, float expected, string message)
    {
        Expect(Mathf.Abs(Mathf.DeltaAngle(expected, visual.localEulerAngles.z)) < .01f, message);
    }

    private static void CheckPresentation(GameManager game)
    {
        var ground = UnityEngine.Object.FindAnyObjectByType<GroundScroller>();
        var groundData = new SerializedObject(ground);
        var tile = (Transform)groundData.FindProperty("tiles").GetArrayElementAtIndex(1).objectReferenceValue;
        var scroll = typeof(GroundScroller).GetMethod("Scroll", BindingFlags.Instance | BindingFlags.NonPublic);
        game.ResetRound();
        var start = tile.localPosition;
        scroll.Invoke(ground, new object[] { .25f });
        Expect(tile.localPosition == start, "Ground remains stationary on the start screen");
        game.StartRound();
        scroll.Invoke(ground, new object[] { .25f });
        Expect(tile.localPosition.x < start.x, "Ground scrolls while playing");
        game.EndRound(); start = tile.localPosition;
        scroll.Invoke(ground, new object[] { .25f });
        Expect(tile.localPosition == start, "Ground stops on game over");
        game.PlayOrRestart(); start = tile.localPosition;
        scroll.Invoke(ground, new object[] { .25f });
        Expect(game.State == GameManager.RoundState.Ready && tile.localPosition == start, "Ground stays still after replay returns to start");

        CheckViewport(game, ground, scroll, 540, 960, "Portrait");
        CheckViewport(game, ground, scroll, 960, 960, "Square");
        CheckViewport(game, ground, scroll, 1280, 720, "Landscape");
    }

    private static void CheckViewport(GameManager game, GroundScroller ground, MethodInfo scroll, int width, int height, string name)
    {
        var camera = Camera.main;
        var viewport = camera.GetComponent<PortraitCamera>();
        var resize = typeof(PortraitCamera).GetMethod("Resize", BindingFlags.Instance | BindingFlags.NonPublic);
        var background = (SpriteRenderer)new SerializedObject(viewport).FindProperty("background").objectReferenceValue;
        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;
        var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.targetTexture = target;
            camera.ResetAspect();
            camera.rect = new Rect(.1f, 0, .8f, 1);
            resize.Invoke(viewport, null);
            Expect(camera.rect == new Rect(0, 0, 1, 1), name + ": camera uses the full viewport");
            var left = camera.ViewportToWorldPoint(Vector3.zero).x;
            var right = camera.ViewportToWorldPoint(Vector3.right).x;
            Expect(background.bounds.min.x <= left + .01f && background.bounds.max.x >= right - .01f,
                name + ": background covers both screen edges");

            game.StartRound();
            var data = new SerializedObject(ground);
            var tileWidth = data.FindProperty("tileWidth").floatValue;
            var speed = data.FindProperty("speed").floatValue;
            scroll.Invoke(ground, new object[] { tileWidth * .49f / speed });
            var tiles = ground.GetComponentsInChildren<SpriteRenderer>();
            var bounds = tiles[0].bounds;
            foreach (var tile in tiles) bounds.Encapsulate(tile.bounds);
            Expect(bounds.min.x <= left + .01f && bounds.max.x >= right - .01f,
                name + ": scrolling ground covers the wider viewport");
            game.ResetRound();
            Canvas.ForceUpdateCanvases();
            RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            var edgeLeft = image.GetPixel(4, height / 2);
            var edgeRight = image.GetPixel(width - 5, height / 2);
            var floorCenter = image.GetPixel(width / 2, 5);
            var floorLeft = image.GetPixel(4, 5);
            var floorRight = image.GetPixel(width - 5, 5);
            Expect(edgeLeft.maxColorComponent > .1f && edgeRight.maxColorComponent > .1f
                && Vector3.Distance((Vector4)floorCenter, (Vector4)floorLeft) < .15f
                && Vector3.Distance((Vector4)floorCenter, (Vector4)floorRight) < .15f,
                name + ": rendered frame has no black side bars or uncovered ground edges");
            File.WriteAllBytes("Docs/Viewport-" + name + ".png", image.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = previousTarget;
            camera.ResetAspect();
            RenderTexture.active = previousActive;
            target.Release();
            UnityEngine.Object.DestroyImmediate(target);
            UnityEngine.Object.DestroyImmediate(image);
            resize.Invoke(viewport, null);
        }
    }

}
