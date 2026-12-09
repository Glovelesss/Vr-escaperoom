using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class PlayButton : MonoBehaviour
{
    public void OnPlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
}