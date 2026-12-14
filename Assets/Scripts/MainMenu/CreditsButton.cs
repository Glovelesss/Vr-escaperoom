using UnityEngine;

public class CreditsButton : MonoBehaviour
{
    [SerializeField] private string sceneName = "CreditScene";
    public void OnCreditButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
