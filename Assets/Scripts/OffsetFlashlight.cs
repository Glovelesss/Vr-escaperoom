using UnityEngine;
using UnityEngine.InputSystem;

public class OffsetFlashlight : MonoBehaviour
{
    [SerializeField] private GameObject flashlight;
    [SerializeField] private GameObject directionalLight;
    [SerializeField] private InputActionProperty triggerAction;
    [SerializeField] private Transform rayOrigin;
    [SerializeField] private float maxDistance = 10f;

    private void OnEnable()
    {
        if (triggerAction.action != null)
            triggerAction.action.Enable();
    }

    private void OnDisable()
    {
        if (triggerAction.action != null)
            triggerAction.action.Disable();
    }

    private void Start()
    {
        SetFlashlightState(false);
    }

    private void Update()
    {
        Transform originTransform = rayOrigin != null ? rayOrigin : transform;

        Vector3 origin = originTransform.position;
        Vector3 direction = originTransform.forward;

        Debug.DrawRay(origin, direction * maxDistance, Color.blue);

        if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance))
        {
            Debug.Log($"Hit {hit.collider.gameObject.name} at {hit.point}");
        }

        if (triggerAction.action != null && triggerAction.action.WasPressedThisFrame())
        {
            Debug.Log("XR trigger pressed");
            if (flashlight != null)
            {
                SetFlashlightState(!flashlight.activeSelf);
            }
        }
    }

    private void SetFlashlightState(bool isOn)
    {
        if (flashlight != null)
            flashlight.SetActive(isOn);

        if (directionalLight != null)
            directionalLight.SetActive(isOn);
    }
}