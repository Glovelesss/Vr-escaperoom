using UnityEngine;

public class WireSnap : MonoBehaviour
{
    [SerializeField] private GameObject middle;
    [SerializeField] private GameObject end;

    [SerializeField] private float snapDistance = 0.1f;
    
    private int WirePuzzleCompletedInt = 0;
    private bool hasSnapped = false;
    public bool WirePuzzleCompleted = false;
    void Update()
    {
        if (middle != null && end != null)
        {
            float distance = Vector3.Distance(middle.transform.position, end.transform.position);
            if (distance < snapDistance && !hasSnapped)
            {
                middle.transform.position = end.transform.position;
                OnSnap();
                hasSnapped = true;
            }
        }
    }

    void OnSnap()
    {
        WirePuzzleCompletedInt++;
        if (WirePuzzleCompletedInt == 5)
        {
            Debug.Log("Wire puzzle completed!");
            WirePuzzleCompleted = true;
        }
    }
}