using UnityEngine;

public class WireSnap : MonoBehaviour
{
    public PuzzleChecks wireCheck;
    [SerializeField] private GameObject middle;
    [SerializeField] private GameObject end;

    [SerializeField] private float snapDistance = 0.1f;
    
    private bool hasSnapped = false;
    void Update()
    {
        if (middle != null && end != null)
        {
            float distance = Vector3.Distance(middle.transform.position, end.transform.position);
            if (distance < snapDistance)
            {
                middle.transform.position = end.transform.position;
                if (!hasSnapped)
                {
                    OnSnap();
                    hasSnapped = true;
                }
            }
        }
    }

    void OnSnap()
    {
        wireCheck.WirePuzzleCompletedInt++;
    }
}