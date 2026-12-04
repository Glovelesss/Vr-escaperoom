using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleChecks : MonoBehaviour
{
    private RotationLock RotationLock;
    private WireSnap WireSnap;

    private float timer = 0f;
    void Update()
    {
        if (RotationLock.LockPuzzleCompleted && WireSnap.WirePuzzleCompleted)
        {
            Debug.Log("All puzzles completed!");
            timer += Time.deltaTime;

        }
        if (timer >= 3f)
        {
            Debug.Log("All puzzles completed for 3 seconds!");
            SceneManager.LoadScene("EndScene");
        }
    }
}
