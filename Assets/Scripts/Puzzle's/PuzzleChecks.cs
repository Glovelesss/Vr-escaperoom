using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleChecks : MonoBehaviour
{
    [SerializeField] private RotationLock rotationLock;

    public int WirePuzzleCompletedInt = 0;
    private bool wirePuzzleCompleted = false;
    private bool loading = false;
    private float timer = 0f;

    void Update()
    {
        if (!wirePuzzleCompleted && WirePuzzleCompletedInt >= 2)
        {
            Debug.Log("Wire puzzle completed!");
            wirePuzzleCompleted = true;
        }

        if (rotationLock.LockPuzzleCompleted && wirePuzzleCompleted && !loading)
        {
            timer += Time.deltaTime;

            if (timer >= 3f)
            {
                loading = true;
                Debug.Log("All puzzles completed, loading end scene.");
                SceneManager.LoadScene("EndScene");
            }
        }
    }
}