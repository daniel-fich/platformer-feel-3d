using System;
using Unity.VisualScripting;
using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    public float coyoteTime = .075f;
    public bool IsGrounded { get; private set; }

    private bool _coyoteTimerDisabled;
    
    private int _collisionCount;
    private Timer _coyoteTimer;

    private void Awake()
    {
        _coyoteTimer = GetComponent<Timer>();
    }

    public bool IsJumpAllowed()
    {
        return IsGrounded || !_coyoteTimer.IsStopped;
    }
    
    public void RegisterJump()
    {
        _coyoteTimerDisabled = true;
        _coyoteTimer.StopTimer();
        //print("disallow jump");
    }
    
    private void UpdateGroundedState()
    {
        bool wasGrounded = IsGrounded;
        IsGrounded = _collisionCount != 0;
        if (IsGrounded)
        {
            _coyoteTimer.StopTimer();
            _coyoteTimerDisabled = false;
            //print("allow jump");
            return;
        }
        
        if (wasGrounded && !_coyoteTimerDisabled)
        {
            _coyoteTimer.StartTimer(coyoteTime, RegisterJump);
        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        _collisionCount++;
        UpdateGroundedState();
    }

    private void OnTriggerExit(Collider other)
    {
        _collisionCount--;
        if (_collisionCount < 0)
        {
            throw new InvalidOperationException(
                $"Ground collision count became negative after exiting '{other.name}'. " +
                "Check that trigger enter/exit events are being tracked consistently.");
        }
        UpdateGroundedState();
    }
    

}
