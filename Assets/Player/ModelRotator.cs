using System;
using UnityEngine;

public class ModelRotator : MonoBehaviour
{
    [Header("Settings")]
    public float modelLookTurnSpeed = 15f;

    private Player _player;

    private Quaternion _lookRotation;
    //private Quaternion _tiltRotation;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
        _lookRotation = transform.rotation;
        Debug.Assert(_player != null, "No player.");
    }

    private void UpdateLookRotation()
    {
        if (_player.LookDirection.sqrMagnitude < 0.01f) return;
        
        Quaternion targetLookRotation = Quaternion.LookRotation(_player.LookDirection);
        _lookRotation = Quaternion.Slerp(_lookRotation, targetLookRotation, modelLookTurnSpeed * Time.deltaTime);
    }

    /*
    private void UpdateTiltRotation()
    {
        //_tiltRotation = Quaternion.Euler(_tiltRotation.eulerAngles.x, _tiltRotation.eulerAngles.y,
        //    _tiltRotation.eulerAngles.z + Time.deltaTime * 100);
    }
    */
    
    private void Update()
    {
        UpdateLookRotation();
        //UpdateTiltRotation();
        
        transform.rotation = _lookRotation;
    }
}
