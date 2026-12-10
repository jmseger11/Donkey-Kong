using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    public void GoToPreferences()
    {
        SceneManager.LoadScene("Preferences");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Level1");
    }
}