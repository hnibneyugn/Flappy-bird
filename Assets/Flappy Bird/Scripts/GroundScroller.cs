using UnityEngine;

public sealed class GroundScroller : MonoBehaviour
{
    [SerializeField] private Transform[] tiles;
    [SerializeField] private float tileWidth = 7.5f;
    [SerializeField] private float speed = 2.6f;
    private Vector3[] initialPositions;
    private GameManager game;
    private float originalTileWidth;

    public void Initialize(GameManager owner)
    {
        game = owner;
        originalTileWidth = tileWidth;
        initialPositions = new Vector3[tiles.Length];
        for (var i = 0; i < tiles.Length; i++) initialPositions[i] = tiles[i].localPosition;
    }

    public void ResetGround()
    {
        for (var i = 0; i < tiles.Length; i++) tiles[i].localPosition = initialPositions[i];
    }

    public void FitToWidth(float visibleWidth)
    {
        var width = Mathf.Max(originalTileWidth, visibleWidth * .5f + .5f);
        if (Mathf.Approximately(width, tileWidth)) return;
        var ratio = width / tileWidth;
        for (var i = 0; i < tiles.Length; i++)
        {
            var scale = tiles[i].localScale;
            scale.x *= ratio;
            tiles[i].localScale = scale;
            var position = tiles[i].localPosition;
            position.x *= ratio;
            tiles[i].localPosition = position;
            initialPositions[i].x *= ratio;
        }
        tileWidth = width;
    }

    private void Update() => Scroll(Time.deltaTime);

    private void Scroll(float deltaTime)
    {
        if (game == null || game.State != GameManager.RoundState.Playing) return;
        foreach (var tile in tiles)
        {
            tile.localPosition += Vector3.left * (speed * deltaTime);
            if (tile.localPosition.x < -tileWidth * 1.5f)
                tile.localPosition += Vector3.right * (tileWidth * tiles.Length);
        }
    }
}
