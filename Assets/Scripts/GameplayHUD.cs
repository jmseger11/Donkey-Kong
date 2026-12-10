using UnityEngine;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    public TMP_Text playerNameText;
    public TMP_Text statsText;
    public GameObject pausedBanner;

    private void Update()
    {
        if (playerNameText != null)
        {
            playerNameText.text = $"Player: {GameSettings.PlayerName}";
        }

        if (statsText != null && GameManager.Instance != null)
        {
            statsText.text = $"Score: {GameManager.Instance.score}  |  Level: {GameManager.Instance.level}  |  Lives: {GameManager.Instance.lives}  |  Time: {GameSettings.PlayTime:F1}s";
        }

        if (pausedBanner != null && GameManager.Instance != null)
        {
            pausedBanner.SetActive(GameManager.Instance.isPaused);
        }
    }

    public void OnStopButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StopGameEarly();
        }
    }
}