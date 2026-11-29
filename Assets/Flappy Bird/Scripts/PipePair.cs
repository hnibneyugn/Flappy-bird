using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PipePair : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField, Min(.1f)] private float speed = 2.6f;
    [SerializeField] private float despawnX = -5.5f;
    private GameManager game;
    private Camera gameCamera;
    private bool scored;
    public bool HasScored => scored;

    public void Initialize(GameManager owner)
    {
        game = owner;
        gameCamera = Camera.main;
        scored = false;
        body.position = transform.position;
        StopMotion();
    }

    private void FixedUpdate()
    {
        if (game == null || game.State != GameManager.RoundState.Playing) return;
        body.MovePosition(body.position + Vector2.left * (speed * Time.fixedDeltaTime));
        var leftEdge = gameCamera.ViewportToWorldPoint(Vector3.zero).x - 1.05f;
        if (body.position.x < Mathf.Min(despawnX, leftEdge)) gameObject.SetActive(false);
    }

    public void TryScore()
    {
        if (scored || game == null || game.State != GameManager.RoundState.Playing) return;
        scored = true;
        game.AddScore();
    }

    public void StopMotion() => body.linearVelocity = Vector2.zero;
}
