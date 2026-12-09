using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class SettingsButton: MonoBehaviour
{
    public SnapTurnProvider snap;
    public ContinuousTurnProvider smooth;

    public void Toggle()
    {
        snap.enabled = !snap.enabled;
        smooth.enabled = !snap.enabled;
    }
}