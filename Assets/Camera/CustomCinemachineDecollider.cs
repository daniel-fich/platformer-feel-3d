using System;
using UnityEngine;
using Unity.Cinemachine;

public class CustomCinemachineDecollider : MonoBehaviour
{
    [Header("Required references")]
    public new Camera camera;
    public CollisionDetector collisionDetector;
    public float rayRadius = .45f;
    
    private CinemachineController _cinemachineController;

    private bool _isPullCameraForward = false;

    private const float MaxPossibleDistance = 15;
    
    private LayerMask _raycastMask;
    
    private void Awake()
    {
        _cinemachineController = GetComponent<CinemachineController>();
        _raycastMask = ~LayerMask.GetMask("Camera", "Player");
    }

    // If no collision: return float.PositiveInfinity and set _isPullCameraForward to false
    private float GetRayDistance() // TODO: make it a setter for better readability
    {
        Vector3 origin = _cinemachineController.trackingTarget.transform.position;
        Vector3 direction = transform.position - origin;
        
        if (!Physics.SphereCast(origin, rayRadius, direction, out RaycastHit hit, MaxPossibleDistance, _raycastMask))
        {
            _isPullCameraForward = false;
            return float.PositiveInfinity;
            //_cinemachineController.maxDistance = float.PositiveInfinity;
        }
        
        return hit.distance;
        //_cinemachineController.maxDistance = hit.distance;
    }
    
    private void Update()
    {
        if (collisionDetector.IsColliding) _isPullCameraForward = true;

        if (_isPullCameraForward)
        {
            _cinemachineController.currentMaxDistance = GetRayDistance();
        }
    }
    
    private void OnDrawGizmos()
    {
        if (_cinemachineController == null)
        {
            Awake();
        };

        Vector3 origin = _cinemachineController.trackingTarget.transform.position;
        Vector3 direction = transform.position - origin;
        
        Gizmos.DrawSphere(origin, rayRadius);
        
        if (!Physics.SphereCast(origin, rayRadius, direction, out RaycastHit hit, MaxPossibleDistance, _raycastMask)) return;
        
        //Gizmos.DrawSphere(hit.point, radius);
        Gizmos.DrawLine(origin, hit.point);
        Gizmos.DrawLine(origin, origin + direction.normalized * hit.distance);
        Gizmos.DrawSphere(origin + direction.normalized * hit.distance, rayRadius);
        Gizmos.DrawSphere(hit.point, 0.1f);
    }
}
