using System;
using Unity.VisualScripting;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Settings")]
    public float rotationSpeed = 200f;
    
    private GameObject _model;
    
    private void Awake()
    {
        _model = transform.Find("Model").gameObject;
        Debug.Assert(_model != null, "No coin model.");
    }

    private void Start()
    {
        Debug.Assert(GameManager.Instance != null, "There is no game manager instance yet.");
        GameManager.Instance.RegisterCoin(this);
    }

    private void UpdateRotation()
    {
        Vector3 rotationEuler = _model.transform.rotation.eulerAngles;

        _model.transform.rotation = Quaternion.Euler(rotationEuler.x, rotationEuler.y + Time.deltaTime * rotationSpeed,
            rotationEuler.z);
    }
    
    private void Update()
    {
        UpdateRotation();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() == null && other.GetComponentInParent<Player>() == null) return;
        
        GameManager.Instance.RegisterCollected(this);
        
        Destroy(gameObject);
    }
}
