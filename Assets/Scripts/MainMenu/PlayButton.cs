using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class PlayButton : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainScene";
    public void OnPlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}