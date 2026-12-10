using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PreferencesController : MonoBehaviour
{
    [Header("UI Controls")]
    public TMP_InputField nameInputField;
    public Slider barrelSpeedSlider;
    public TMP_Text barrelSpeedValueText;
    public Slider barrelTimeSlider;
    public TMP_Text barrelTimeValueText;
    public TMP_Dropdown livesDropdown;

    private void Start()
    {
        // Initialize controls with defaults
        if (nameInputField != null && GameSettings.PlayerName != "Player")
        {
            nameInputField.text = GameSettings.PlayerName;
        }

        if (barrelSpeedSlider != null)
        {
            barrelSpeedSlider.minValue = 0.5f;
            barrelSpeedSlider.maxValue = 3f;
            barrelSpeedSlider.value = GameSettings.BarrelSpeed;
            UpdateBarrelSpeedText(barrelSpeedSlider.value);
            barrelSpeedSlider.onValueChanged.AddListener(UpdateBarrelSpeedText);
        }

        if (barrelTimeSlider != null)
        {
            barrelTimeSlider.minValue = 1f;
            barrelTimeSlider.maxValue = 6f;
            barrelTimeSlider.value = GameSettings.TimeBetweenBarrels;
            UpdateBarrelTimeText(barrelTimeSlider.value);
            barrelTimeSlider.onValueChanged.AddListener(UpdateBarrelTimeText);
        }

        if (livesDropdown != null)
        {
            // Options are "1", "2", "3", "4", "5" -> index 2 corresponds to 3 lives
            livesDropdown.value = Mathf.Clamp(GameSettings.StartingLives - 1, 0, livesDropdown.options.Count - 1);
            livesDropdown.RefreshShownValue();
        }
    }

    private void UpdateBarrelSpeedText(float value)
    {
        if (barrelSpeedValueText != null)
        {
            barrelSpeedValueText.text = value.ToString("F1");
        }
    }

    private void UpdateBarrelTimeText(float value)
    {
        if (barrelTimeValueText != null)
        {
            barrelTimeValueText.text = value.ToString("F1") + "s";
        }
    }

    public void SaveAndStartGame()
    {
        // Save Player Name
        if (nameInputField != null && !string.IsNullOrWhiteSpace(nameInputField.text))
        {
            GameSettings.PlayerName = nameInputField.text.Trim();
        }
        else
        {
            GameSettings.PlayerName = "Player";
        }

        // Save Barrel Speed & Spawn Time
        if (barrelSpeedSlider != null)
        {
            GameSettings.BarrelSpeed = barrelSpeedSlider.value;
        }

        if (barrelTimeSlider != null)
        {
            GameSettings.TimeBetweenBarrels = barrelTimeSlider.value;
        }

        // Save Starting Lives (parse selected dropdown text: "1" through "5")
        if (livesDropdown != null)
        {
            string selectedText = livesDropdown.options[livesDropdown.value].text;
            if (int.TryParse(selectedText, out int parsedLives))
            {
                GameSettings.StartingLives = parsedLives;
            }
        }

        // Reset play time before starting Level 1
        GameSettings.PlayTime = 0f;

        SceneManager.LoadScene("Level1");
    }
}