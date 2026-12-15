using System;
using UnityEngine;

public class CameraPlayerTrackingTarget : MonoBehaviour
{
    [Header("Required references")]
    public Player player;

    [Header("Settings")]
    public Vector3 playerOffset;
    public float verticalLerpSpeed = 10;
    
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
    private Vector3 GetVerticalPosition()
    {
        float verticalPositionY = Mathf.Lerp(transform.position.y, player.GroundPosition.y + playerOffset.y,
            Time.deltaTime * verticalLerpSpeed);
        
        return new Vector3(0f, verticalPositionY, 0f);
    }
    
    private void LateUpdate()
    {
        Vector3 targetPosition = GetHorizontalPosition() + GetVerticalPosition();

        transform.position = targetPosition;
    }
}
