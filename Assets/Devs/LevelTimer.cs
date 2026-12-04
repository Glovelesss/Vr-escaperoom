using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [Tooltip("Time in seconds before the player is sent to the death scene.")]
    public float timeRemaining = 20f;

    [Header("Scene Transition")]
    [Tooltip("Exact name of your scene in Build Settings.")]
    public string SceneName = "";

    [Header("UI (Optional)")]
    [Tooltip("Drag your Timer TextMeshProUGUI here if you want to display it.")]
    public TextMeshProUGUI timerText;

    private bool timerIsRunning = true;

    void Update()
    {
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                TriggerDeathScene();
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        if (timerText == null) return;

        // Aangepast naar 60 voor normale minuten/seconden berekening
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        // Correcte string formatting ({0:00} en {1:00})
        timerText.text = string.Format("Time Left: {0:00}:{1:00}", minutes, seconds);
    }

    void TriggerDeathScene()
    {
        // Loads the death scene to teleport/transition the player out
        SceneManager.LoadScene(SceneName);
    }
}