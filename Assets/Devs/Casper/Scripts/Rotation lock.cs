using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class RotationLock : MonoBehaviour
{
    public XRGrabInteractable keyInteractable;
    public Rigidbody keyRigidbody;
    public Transform keyPivot;
    public Transform keyObjectToSnap;
    public Transform targetSnapPoint;

    public float targetAngle = 90f;
    public float unlockTolerance = 3f;
    public bool springBackOnRelease = true;
    public float springReturnSpeed = 180f;
    public bool parentToTargetOnSnap = true;

    public UnityEvent onUnlocked;

    private Transform _grabbingHand;
    private Vector3 _lastHandUp;
    private float _currentAngle;
    private bool _isUnlocked;
    private Transform _lockedObject;
    private Transform _lockedDestination;

    public bool LockPuzzleCompleted = false;

    private void Awake()
    {
        if (keyRigidbody == null && keyInteractable != null)
        {
            keyRigidbody = keyInteractable.GetComponent<Rigidbody>();
        }
    }

    private void OnEnable()
    {
        if (keyInteractable == null)
        {
            return;
        }

        keyInteractable.selectEntered.AddListener(HandleGrab);
        keyInteractable.selectExited.AddListener(HandleRelease);
    }

    private void OnDisable()
    {
        if (keyInteractable == null) return;
        keyInteractable.selectEntered.RemoveListener(HandleGrab);
        keyInteractable.selectExited.RemoveListener(HandleRelease);
    }

    private void HandleGrab(SelectEnterEventArgs args)
    {
        if (_isUnlocked) return;

        keyInteractable.trackPosition = true;
        keyInteractable.trackRotation = true;

        _grabbingHand = args.interactorObject.transform;
        _lastHandUp = GetProjectedHandUp(_grabbingHand);

    }

    private void HandleRelease(SelectExitEventArgs args)
    {
        _grabbingHand = null;
    }

    private void Update()
    {
        if (_isUnlocked || keyPivot == null) return;

        if (_grabbingHand != null)
        {
            UpdateTwistAngle();
        }
        else if (springBackOnRelease && Mathf.Abs(_currentAngle) > 0.01f)
        {
            _currentAngle = Mathf.MoveTowards(_currentAngle, 0f, springReturnSpeed * Time.deltaTime);
            keyPivot.localRotation = Quaternion.Euler(0f, 0f, _currentAngle);
        }
    }

    private void LateUpdate()
    {
        if (_isUnlocked && _lockedObject != null && _lockedDestination != null)
        {
            _lockedObject.SetPositionAndRotation(_lockedDestination.position, _lockedDestination.rotation);
        }
    }

    private void UpdateTwistAngle()
    {
        Vector3 currentHandUp = GetProjectedHandUp(_grabbingHand);

        if (currentHandUp.sqrMagnitude > 0.001f && _lastHandUp.sqrMagnitude > 0.001f)
        {
            float delta = Vector3.SignedAngle(_lastHandUp, currentHandUp, transform.forward);
            float minLimit = Mathf.Min(0f, targetAngle) - Mathf.Abs(unlockTolerance);
            float maxLimit = Mathf.Max(0f, targetAngle) + Mathf.Abs(unlockTolerance);

            _currentAngle = Mathf.Clamp(_currentAngle + delta, minLimit, maxLimit);
            _lastHandUp = currentHandUp;
        }

        keyPivot.localRotation = Quaternion.Euler(0f, 0f, _currentAngle);
       

        if (Mathf.Abs(_currentAngle - targetAngle) <= Mathf.Abs(unlockTolerance))
        {
            SnapKeyIntoLock();
        }
    }

    private void SnapKeyIntoLock()
    {
        _isUnlocked = true;
        _grabbingHand = null;
        _currentAngle = targetAngle;

        keyPivot.localRotation = Quaternion.Euler(0f, 0f, targetAngle);

        Transform snapDestination = targetSnapPoint != null ? targetSnapPoint : transform;
        Transform objectToMove = keyObjectToSnap != null
            ? keyObjectToSnap
            : (keyInteractable != null ? keyInteractable.transform : null);

        if (keyInteractable != null)
        {
            if (keyInteractable.interactionManager != null)
            {
                var interactors = new List<IXRSelectInteractor>(keyInteractable.interactorsSelecting);
                foreach (var interactor in interactors)
                {
                    keyInteractable.interactionManager.SelectExit(interactor, keyInteractable);
                }
            }

            keyInteractable.enabled = false;
        }

        if (objectToMove != null)
        {
            Rigidbody targetBody = keyRigidbody != null
                ? keyRigidbody
                : objectToMove.GetComponentInChildren<Rigidbody>();

            if (targetBody != null)
            {
                if (!targetBody.isKinematic)
                {
                    targetBody.linearVelocity = Vector3.zero;
                    targetBody.angularVelocity = Vector3.zero;
                }
                targetBody.isKinematic = true;
             
            }

            if (parentToTargetOnSnap)
            {
                objectToMove.SetParent(snapDestination, worldPositionStays: false);
                objectToMove.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
            else
            {
                objectToMove.SetPositionAndRotation(snapDestination.position, snapDestination.rotation);
            }

            _lockedObject = objectToMove;
            _lockedDestination = snapDestination;

        }

        onUnlocked?.Invoke();
        Debug.Log("Puzzle completed.");
        LockPuzzleCompleted = true;
    }

    private Vector3 GetProjectedHandUp(Transform hand)
    {
        return Vector3.ProjectOnPlane(hand.up, transform.forward).normalized;
    }
}