using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public sealed class BirdController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visual;
    [SerializeField, Min(1)] private float flapVelocity = 6.2f;
    [SerializeField, Min(0)] private float gravity = 1.85f;
    private GameManager game;
    private Vector3 startPosition;
    private float tilt;
    private int lastFlapFrame = -1;

    public void Initialize(GameManager owner)
    {
        game = owner;
        startPosition = transform.position;
    }

    public void ResetBird()
    {
        body.simulated = false;
        body.linearVelocity = Vector2.zero;
        body.position = startPosition;
        transform.position = startPosition;
        visual.localRotation = Quaternion.identity;
        tilt = 0;
        lastFlapFrame = -1;
        animator.speed = 1;
        animator.Play("Flap", 0, 0);
    }

    public void StartFlying()
    {
        body.position = startPosition;
        body.gravityScale = gravity;
        body.simulated = true;
    }

    public void Flap()
    {
        body.linearVelocity = Vector2.up * flapVelocity;
        tilt = 30;
        visual.localRotation = Quaternion.Euler(0, 0, tilt);
        lastFlapFrame = Time.frameCount;
    }

    public void StopFlying()
    {
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        animator.speed = 0;
    }

    private void LateUpdate()
    {
        if (game == null) return;
        if (game.State == GameManager.RoundState.Ready)
            transform.position = startPosition + Vector3.up * (Mathf.Sin(Time.time * 3) * .08f);
        else if (game.State == GameManager.RoundState.Playing && lastFlapFrame != Time.frameCount)
            UpdateTilt(Time.deltaTime);
    }

    private void UpdateTilt(float deltaTime)
    {
        tilt = Mathf.MoveTowards(tilt, -30, 180 * deltaTime);
        visual.localRotation = Quaternion.Euler(0, 0, tilt);
    }

    private void OnCollisionEnter2D(Collision2D collision) => game.EndRound();

    private void OnTriggerEnter2D(Collider2D other)
    {
        var pipe = other.GetComponentInParent<PipePair>();
        if (pipe != null) pipe.TryScore();
    }
}
