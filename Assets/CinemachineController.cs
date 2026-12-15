using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CinemachineController : MonoBehaviour
{
    public Vector2 lookSpeed = Vector2.one * 100;
    
    private InputAction _lookAction;
    private CinemachineOrbitalFollow _orbitalFollow;

    private void Awake()
    {
        _lookAction = InputSystem.actions.FindAction("Look");
        _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
        print(_orbitalFollow);
    }

    private void Update()
    {
        Vector2 lookDelta = _lookAction.ReadValue<Vector2>() * lookSpeed;
        
        //print($"{lookDelta}");
        
        _orbitalFollow.HorizontalAxis.Value += lookDelta.x * Time.deltaTime;
        _orbitalFollow.VerticalAxis.Value += lookDelta.y * Time.deltaTime;
    }
}
