using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const int NUM_LEVELS = 2;

    public int level { get; private set; } = 1;
    public int lives { get; private set; } = 3;
    public int score { get; private set; } = 0;
    public bool isPaused { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            lives = GameSettings.StartingLives;
            score = 0;
            GameSettings.PlayTime = 0f;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        SyncLevelFromScene();
    }

    private void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName != "Level1" && sceneName != "Level2")
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (!isPaused)
        {
            GameSettings.PlayTime += Time.deltaTime;
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void StopGameEarly()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene("Exit");
    }

    private void SyncLevelFromScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Level1") level = 1;
        else if (sceneName == "Level2") level = 2;
    }

    public void ResetForReplay()
    {
        Time.timeScale = 1f;
        isPaused = false;
        lives = GameSettings.StartingLives;
        score = 0;
        level = 1;
        GameSettings.PlayTime = 0f;
    }

    private void LoadLevel(int nextLevel)
    {
        level = nextLevel;

        if (level > NUM_LEVELS)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Exit");
            return;
        }

        Camera camera = Camera.main;
        if (camera != null)
        {
            camera.cullingMask = 0;
        }

        Invoke(nameof(LoadScene), 1f);
    }

    private void LoadScene()
    {
        SceneManager.LoadScene($"Level{level}");
    }

    public void LevelComplete()
    {
        score += 1;
        LoadLevel(level + 1);
    }

    public void LevelFailed()
    {
        lives--;

        if (lives <= 0)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Exit");
        }
        else
        {
            LoadLevel(level);
        }
    }
}