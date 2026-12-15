using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CinemachineController : MonoBehaviour
{
    public Vector2 lookSpeed = Vector2.one * 100;
    public Vector2 lookLerpSpeed = new Vector2(10, 5);

    private Vector2 _targetLookValue;
    private InputAction _lookAction;
    private CinemachineOrbitalFollow _orbitalFollow;

    private void Awake()
    {
        _lookAction = InputSystem.actions.FindAction("Look");
        _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
        _targetLookValue = GetCurrentLookValue();
        Debug.Assert(_orbitalFollow != null, "No orbital follow.");
    }

    private Vector2 GetCurrentLookValue()
    {
        return new Vector2(_orbitalFollow.HorizontalAxis.Value, _orbitalFollow.VerticalAxis.Value);
    }
    
    private void Update()
    {
        Vector2 lookDelta = _lookAction.ReadValue<Vector2>() * lookSpeed;

        Vector2 verticalValueRange = _orbitalFollow.VerticalAxis.Range;
        
        _targetLookValue += lookDelta * Time.deltaTime;
        _targetLookValue.y = Mathf.Clamp(_targetLookValue.y, verticalValueRange.x, verticalValueRange.y);
        //Vector2 currentLookValue = GetCurrentLookValue();
        //Vector2 newLookValue = Vector2.Lerp(currentLookValue, _targetLookValue, Time.deltaTime * lookLerpSpeed);

        _orbitalFollow.HorizontalAxis.Value = Mathf.LerpAngle(_orbitalFollow.HorizontalAxis.Value, _targetLookValue.x,
            Time.deltaTime * lookLerpSpeed.x);
        _orbitalFollow.VerticalAxis.Value = Mathf.Lerp(_orbitalFollow.VerticalAxis.Value, _targetLookValue.y,
            Time.deltaTime * lookLerpSpeed.y);
    }
}
