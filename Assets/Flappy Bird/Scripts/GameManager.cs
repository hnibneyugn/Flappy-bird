using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public sealed class GameManager : MonoBehaviour
{
    public enum RoundState { Ready, Playing, GameOver }

    [SerializeField] private BirdController bird;
    [SerializeField] private PipeSpawner pipeSpawner;
    [SerializeField] private GroundScroller ground;
    [SerializeField] private GameUI ui;
    [SerializeField] private GameAudio audioPlayer;

    public RoundState State { get; private set; }
    public int Score { get; private set; }
    public int BestScore { get; private set; }
    public BirdController Bird => bird;
    private float lastDeathTime;
    private readonly List<RaycastResult> uiHits = new();

    private void Awake()
    {
        if (bird == null || pipeSpawner == null || ground == null || ui == null || audioPlayer == null)
        {
            Debug.LogError("Assign all scene references on Game Manager.", this);
            enabled = false;
            return;
        }
        Application.targetFrameRate = 60;
        BestScore = PlayerPrefs.GetInt("FlappyBird.BestScore", 0);
        bird.Initialize(this);
        pipeSpawner.Initialize(this);
        ground.Initialize(this);
        ui.gameObject.SetActive(true);
        ui.Initialize(this);
        ResetRound();
    }

    private void Update()
    {
        var space = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        var click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        var touch = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        var overUI = false;
        if ((click || touch) && EventSystem.current != null)
        {
            var position = touch ? Touchscreen.current.primaryTouch.position.ReadValue() : Mouse.current.position.ReadValue();
            uiHits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = position }, uiHits);
            overUI = uiHits.Count > 0;
        }
        if (!space && (!(click || touch) || overUI)) return;
        if (State == RoundState.Playing) Flap();
        else if (State == RoundState.Ready || Time.unscaledTime - lastDeathTime > .35f) PlayOrRestart();
    }

    public void PlayOrRestart()
    {
        if (State == RoundState.GameOver) ResetRound();
        else if (State == RoundState.Ready) StartRound();
    }

    public void ResetRound()
    {
        State = RoundState.Ready;
        Score = 0;
        bird.ResetBird();
        pipeSpawner.ResetPipes();
        ground.ResetGround();
        ui.ShowReady(BestScore);
    }

    public void StartRound()
    {
        if (State == RoundState.Playing) return;
        ResetRound();
        State = RoundState.Playing;
        bird.StartFlying();
        pipeSpawner.StartSpawning();
        ui.ShowPlaying();
        Flap();
    }

    private void Flap()
    {
        bird.Flap();
        audioPlayer.PlayFlap();
    }

    public void AddScore()
    {
        if (State != RoundState.Playing) return;
        ui.SetScore(++Score);
        audioPlayer.PlayScore();
    }

    public void EndRound()
    {
        if (State != RoundState.Playing) return;
        State = RoundState.GameOver;
        lastDeathTime = Time.unscaledTime;
        bird.StopFlying();
        pipeSpawner.StopSpawning();
        audioPlayer.PlayHit();
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt("FlappyBird.BestScore", BestScore);
            PlayerPrefs.Save();
        }
        ui.ShowGameOver(Score, BestScore);
    }
}
