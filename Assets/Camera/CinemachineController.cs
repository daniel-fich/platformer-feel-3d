using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CinemachineController : MonoBehaviour
{
    [Header("Required references")]
    public CameraPlayerTrackingTarget trackingTarget;
    
    [Header("Settings")]
    public Vector2 lookSpeed = Vector2.one * 100;
    public Vector2 lookLerpSpeed = new Vector2(10, 5);
    public Vector2 lookMovementInfluence = new Vector2(350, 0);
    public float minDistance = 1.1f;
    public float pullBackLerpSpeed = 10f;

    [NonSerialized] public float currentMaxDistance = float.PositiveInfinity;
    
    private Vector2 _targetLookValue;
    private InputAction _lookAction;
    private CinemachineOrbitalFollow _orbitalFollow;
    private CinemachineCamera _cinemachineCamera;

    private void Awake()
    {
        _lookAction = InputSystem.actions.FindAction("Look");
        _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
        _targetLookValue = GetCurrentLookValue();
        Debug.Assert(_orbitalFollow != null, "No orbital follow.");
        _cinemachineCamera = GetComponent<CinemachineCamera>();
    }

    private Vector2 GetCurrentLookValue()
    {
        return new Vector2(_orbitalFollow.HorizontalAxis.Value, _orbitalFollow.VerticalAxis.Value);
    }

    private void TurnCameraLook(Vector2 lookDelta)
    {
        Vector2 verticalValueRange = _orbitalFollow.VerticalAxis.Range;
        
        _targetLookValue += lookDelta * Time.deltaTime;
        _targetLookValue.y = Mathf.Clamp(_targetLookValue.y, verticalValueRange.x, verticalValueRange.y);

        _orbitalFollow.HorizontalAxis.Value = Mathf.LerpAngle(_orbitalFollow.HorizontalAxis.Value, _targetLookValue.x,
            Time.deltaTime * lookLerpSpeed.x);
        _orbitalFollow.VerticalAxis.Value = Mathf.Lerp(_orbitalFollow.VerticalAxis.Value, _targetLookValue.y,
            Time.deltaTime * lookLerpSpeed.y);
    }

    // Turns the camera according to how the cameraPlayerTrackingTarget moves, perpendicular to the camera.
    // Since the cameraPlayerTrackingTarget follows the player it can also be understood as the player movement.
    private void UpdateCameraLook()
    {
        // It takes the position delta that cameraPlayerTrackingTarget has moved by in the last frame
        Vector3 delta = trackingTarget.transform.position - trackingTarget.PreviousFamePosition;
        // Aligns the delta with the camera (the x-axis is side to side, the y-axis is up and down,
        // the z-axis is ignored)
        Vector3 localDelta = transform.InverseTransformDirection(delta);
        Vector2 lookDelta = localDelta * lookMovementInfluence;
        TurnCameraLook(lookDelta);
    }
    
    // Hacky solution. It only clamps the distance approximately (and inefficiently)
    private void ClampDistance(float max)
    {
        max = Mathf.Clamp(max, minDistance, float.PositiveInfinity);

        float targetValue = 1f;
        
        float distance = Vector3.Distance(trackingTarget.transform.position, transform.position);
        distance /= _orbitalFollow.RadialAxis.Value;
        if (max < distance)
        {
            targetValue = Mathf.Clamp(max / distance, 0f, 1f);
        }

        _orbitalFollow.RadialAxis.Value = Utility.Lerp(_orbitalFollow.RadialAxis.Value, targetValue, 1f,
            Time.deltaTime * pullBackLerpSpeed);
    }
    
    private void Update()
    {
        Vector2 lookDelta = _lookAction.ReadValue<Vector2>() * lookSpeed;
        TurnCameraLook(lookDelta);
        UpdateCameraLook();
        ClampDistance(currentMaxDistance);
    }
}
