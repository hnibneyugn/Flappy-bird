using UnityEngine;
using UnityEngine.UI;

public sealed class GameUI : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestText;
    [SerializeField] private GameObject roundPanel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text hintText;
    [SerializeField] private Button playButton;
    [SerializeField] private Text buttonText;
    private GameManager game;

    public void Initialize(GameManager owner)
    {
        game = owner;
        playButton.onClick.AddListener(game.PlayOrRestart);
    }

    public void ShowReady(int best)
    {
        SetScore(0);
        bestText.text = "KỶ LỤC  " + best;
        roundPanel.SetActive(true);
        titleText.text = "FLAPPY BIRD";
        hintText.text = "Bay qua các khe ống.\nNhấn Space hoặc chạm để bắt đầu.";
        buttonText.text = "CHƠI NGAY";
    }

    public void ShowPlaying() => roundPanel.SetActive(false);
    public void SetScore(int score) => scoreText.text = score.ToString();

    public void ShowGameOver(int score, int best)
    {
        bestText.text = "KỶ LỤC  " + best;
        roundPanel.SetActive(true);
        titleText.text = "GAME OVER";
        hintText.text = "Điểm: " + score + "    •    Kỷ lục: " + best + "\nThử thêm một lần nữa!";
        buttonText.text = "CHƠI LẠI";
    }

    private void OnDestroy()
    {
        if (game != null) playButton.onClick.RemoveListener(game.PlayOrRestart);
    }
}
