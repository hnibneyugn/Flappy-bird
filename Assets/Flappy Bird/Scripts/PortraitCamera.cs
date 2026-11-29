using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class PortraitCamera : MonoBehaviour
{
    [SerializeField] private Camera gameCamera;
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private GroundScroller ground;
    private int previousWidth;
    private int previousHeight;

    private void Start() => Resize();
    private void Update()
    {
        if (Screen.width != previousWidth || Screen.height != previousHeight) Resize();
    }

    private void Resize()
    {
        previousWidth = Screen.width;
        previousHeight = Screen.height;
        gameCamera.rect = new Rect(0, 0, 1, 1);
        var width = gameCamera.orthographicSize * 2 * gameCamera.aspect;
        var scale = background.transform.localScale;
        scale.x = width / background.sprite.bounds.size.x;
        background.transform.localScale = scale;
        ground.FitToWidth(width);
    }
}
