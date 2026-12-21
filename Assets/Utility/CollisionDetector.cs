using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public bool IsColliding { get; private set; } = false;

    private readonly HashSet<Collider> _colliders = new();
    
    
    protected virtual void UpdateCollision()
    {
        IsColliding = _colliders.Count != 0;
        if (transform.parent != null) print($"{transform.parent.name}/{name}: {_colliders.Count}");
        else print($"{name}: {_colliders.Count}");
    }

    private void OnTriggerEnter(Collider other)
    {
        _colliders.Add(other);
        UpdateCollision();
        
    }
    
    private void OnTriggerExit(Collider other)
    {
        _colliders.Remove(other);
        UpdateCollision();
    }
}
