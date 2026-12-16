using System;
using UnityEngine;

public class CameraPlayerTrackingTarget : MonoBehaviour
{
    [Header("Required references")]
    public Player player;

    [Header("Settings")]
    public Vector3 playerOffset;
    public float verticalLerpSpeed = 10;

    public float verticalRangeMin;
    public float verticalRangeMax;
    
    //private float _currentHorizontalTarget;
    private float _currentVerticalTarget;
    
    private void Awake()
    {
        Debug.Assert(player != null, "No player.");
    }

    private Vector3 GetHorizontalPosition()
    {
        Vector3 horizontalPosition = player.transform.position + playerOffset;
        horizontalPosition.y = 0f;
        return horizontalPosition;
    }

    private void UpdateCurrentVerticalTarget()
    {
        float minPosY = player.GroundPosition.y + verticalRangeMin;
        float maxPosY = player.GroundPosition.y + verticalRangeMax;
        
        if (player.IsGrounded)
        {
            _currentVerticalTarget = player.GroundPosition.y;
        }
        else if (player.transform.position.y <= minPosY)
        {
            float delta = player.transform.position.y - minPosY;
            _currentVerticalTarget = player.GroundPosition.y + delta;
        }
        else if (maxPosY <= player.transform.position.y)
        {
            float delta = player.transform.position.y - maxPosY;
            _currentVerticalTarget = player.GroundPosition.y + delta;
        }
    }
    private Vector3 GetVerticalPosition()
    {
        UpdateCurrentVerticalTarget();
        
        float targetPositionY = _currentVerticalTarget + playerOffset.y;
        
        float verticalPositionY = Mathf.Lerp(transform.position.y, targetPositionY,
            Time.deltaTime * verticalLerpSpeed);
        
        return new Vector3(0f, verticalPositionY, 0f);
    }
    
    private void LateUpdate()
    {
        Vector3 targetPosition = GetHorizontalPosition() + GetVerticalPosition();

        transform.position = targetPosition;
    }
}
