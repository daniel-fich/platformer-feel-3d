using System;
using Unity.VisualScripting;
using UnityEngine;

public class GroundDetector : CollisionDetector
{
    public float coyoteTime = .075f;

    private bool _coyoteTimerDisabled;
    
    private Timer _coyoteTimer;

    private void Awake()
    {
        _coyoteTimer = GetComponent<Timer>();
    }

    public bool IsJumpAllowed()
    {
        return IsColliding || !_coyoteTimer.IsStopped;
    }
    
    public void RegisterJump()
    {
        _coyoteTimerDisabled = true;
        _coyoteTimer.StopTimer();
        //print("disallow jump");
    }

    protected override void UpdateCollision()
    {
        bool wasColliding = IsColliding;
        base.UpdateCollision();
        if (IsColliding)
        {
            _coyoteTimer.StopTimer();
            _coyoteTimerDisabled = false;
            //print("allow jump");
            return;
        }
        
        if (wasColliding && !_coyoteTimerDisabled)
        {
            _coyoteTimer.StartTimer(coyoteTime, RegisterJump);
        }
    }
}
