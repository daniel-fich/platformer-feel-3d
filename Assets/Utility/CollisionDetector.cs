using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public bool IsColliding { get; private set; } = false;

    private int _collisionCount;
    
    protected virtual void UpdateCollision()
    {
        IsColliding = _collisionCount != 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        _collisionCount++;
        UpdateCollision();
    }
    
    private void OnTriggerExit(Collider other)
    {
        _collisionCount--;
        UpdateCollision();
    }
}
