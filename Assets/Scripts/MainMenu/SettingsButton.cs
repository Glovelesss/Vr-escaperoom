using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class SettingsButton: MonoBehaviour
{
    [SerializeField] private SnapTurnProvider snap;
    [SerializeField] private ContinuousTurnProvider smooth;

    public void Toggle()
    {
        snap.enabled = !snap.enabled;
        smooth.enabled = !snap.enabled;
    }
}