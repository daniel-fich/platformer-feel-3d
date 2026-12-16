using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class Player : MonoBehaviour
{
    public Vector3 GroundPosition { get ; private set; }
    //public bool IsGrounded => _groundDetector.IsGrounded;
    public bool IsGrounded { get ; private set; }
    
    [Header("Jump physics")]
    public float upwardGravityMultiplier = 1f;
    public float jumpSpeed = 7f;
    public float topGravityMultiplier = .5f;
    public float topSpeed = 1f;
    public float downwardGravityMultiplier = 1.5f;
    public float downwardSpeed = -5f;
    [Header("Other jump settings")]
    public float minTopDistY = .5f;
    public float topDistY = 3f;
    
    public float jumpInputBufferTime = .1f;
    
    [Header("Traverse acceleration settings")]
    public float groundAcceleration = 20;
    public float groundDeceleration = 70;
    public float aerialAcceleration = 5;
    public float aerialDeceleration = 50;
    
    [Header("Traverse settings")]
    public float traverseSpeed = 7;
    public float traverseTurnSpeed = 2; // Amount of 360 deg rotations per sec
    //public float minTraverseRotationSpeed = 1000;
    //public float maxTraverseRotationSpeed = 1;
    
    [Header("Other settings")]
    public float modelLookTurnSpeed = 10f;
    
    private const float MinTraverseSpeed = .01f;
    
    private InputAction _traverseAction, _jumpAction, _resetCameraAction;
    private Rigidbody _rigidbody;

    private GroundDetector _groundDetector;
    private GameObject _model;
    private Timer _jumpBufferTimer;
    private Camera _camera;

    private float _gravityMultiplier;
    private bool _isJumping;
    private bool _isJumpingUpward;

    private float _jumpPosY;
    private float _debugMaxJumpPosY;

    private Vector3 _currentHorizontalVelocity;
    private Vector3 _modelTargetLookDirection;
    private Vector3 _lookDirection;
    
    private void Awake()
    {
        _traverseAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _resetCameraAction = InputSystem.actions.FindAction("Reset Camera");
        _rigidbody = GetComponent<Rigidbody>();

        _groundDetector = GetComponentInChildren<GroundDetector>();
        _model = transform.Find("Model").gameObject;
        _jumpBufferTimer = GetComponent<Timer>();
        _camera = Camera.main;
        Debug.Assert(_groundDetector != null, "No ground detector.");
        Debug.Assert(_model != null, "No player model.");
        Debug.Assert(_jumpBufferTimer != null, "No jump buffer timer.");
        Debug.Assert(_camera != null, "No camera.");

        _currentHorizontalVelocity = _rigidbody.linearVelocity;
        _gravityMultiplier = downwardGravityMultiplier;
        _lookDirection = transform.forward;
        
        Debug.Assert(!_rigidbody.useGravity, "Use gravity should be false");
    }
    
    
    
    private void HandleJumpInput()
    {
        float jumpDistY = transform.position.y - _jumpPosY;
        
        if (_jumpAction.WasPressedThisFrame())
        {
            _jumpBufferTimer.StartTimer(jumpInputBufferTime);
        }
        
        if (_groundDetector.IsJumpAllowed() && !_jumpBufferTimer.IsStopped)
        {
            EnterJump();
        }

        if (_isJumpingUpward && !_jumpAction.IsPressed() && minTopDistY <= jumpDistY)
        {
            EnterJumpTop();
        }
    }

    private void SetYVelocity(float yVelocity)
    {
        Vector3 newLinearVelocity = _rigidbody.linearVelocity;
        newLinearVelocity.y = yVelocity;
        _rigidbody.linearVelocity = newLinearVelocity;
    }

    private void EnterJump()
    {
        SetYVelocity(jumpSpeed);
        _gravityMultiplier = upwardGravityMultiplier;
        _groundDetector.RegisterJump();
        _jumpBufferTimer.StopTimer();
        _isJumping = true;
        _isJumpingUpward = true;

        _jumpPosY = _debugMaxJumpPosY = transform.position.y;
    }

    private void EnterJumpTop()
    {
        float jumpDistY = transform.position.y - _jumpPosY;
        //print($"Top dist y: {transform.position.y - _jumpPosY} - Speed: {_rigidbody.linearVelocity.y} - Max reached: {topDistY <= jumpDistY}");
        
        SetYVelocity(topSpeed);
        _gravityMultiplier = topGravityMultiplier;
        _isJumping = true;
        _isJumpingUpward = false;
        
    }

    private void ExitJump()
    {
        SetYVelocity(downwardSpeed);
        _gravityMultiplier = downwardGravityMultiplier;
        _isJumping = false;
        _isJumpingUpward = false;
        
        //print($"Max dist y: {_debugMaxJumpPosY - _jumpPosY}");
    }

    private Vector3 GetInputDirection()
    {
        Vector2 inputDirectionVector2 = _traverseAction.ReadValue<Vector2>();

        Vector3 inputDirection = new Vector3(inputDirectionVector2.x, 0f, inputDirectionVector2.y);
        
        float cameraYaw = _camera.transform.eulerAngles.y;

        return Quaternion.Euler(0f, cameraYaw, 0f) * inputDirection;
    }

    private void UpdateLookDirection(Vector3 lookDirection)
    {
        lookDirection.y = 0f;
        _modelTargetLookDirection = lookDirection;
        
        //if (lookDirection.sqrMagnitude < 0.01f) return;
        if (lookDirection.magnitude < 0.01f) return;
        _lookDirection = lookDirection;
    }
    
    private void HandleModelLook()
    {
        if (_modelTargetLookDirection.sqrMagnitude < 0.01f) return;
        
        Quaternion targetRotation = Quaternion.LookRotation(_modelTargetLookDirection);
        _model.transform.rotation = Quaternion.Slerp(
            _model.transform.rotation,
            targetRotation,
            modelLookTurnSpeed * Time.deltaTime
        );
    }
    
    private float TraverseAxisTowards(float currentVelocity, float targetVelocity, float acceleration, float deceleration)
    {
        if (currentVelocity != 0 && targetVelocity != 0 && !Utility.IsEqualSigns(currentVelocity, targetVelocity))
        {
            targetVelocity = 0;
        }

        if (Mathf.Abs(targetVelocity) < Mathf.Abs(currentVelocity))
        {
            acceleration = deceleration;
        }
        
        return Mathf.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
    }

    private void UpdateCurrentHorizontalVelocity()
    {
        _currentHorizontalVelocity = _rigidbody.linearVelocity;
        _currentHorizontalVelocity.y = 0f;
    }

    private void ApplyCurrentHorizontalVelocity()
    {
        _rigidbody.linearVelocity = new Vector3(_currentHorizontalVelocity.x, _rigidbody.linearVelocity.y,
            _currentHorizontalVelocity.z);
    }
    
    // Linear velocity will accelerate/decelerate when turning. (Doesn't maintain linear velocity when turning.)
    private void HandleAerialTraverse(Vector3 inputDirection, float acceleration, float deceleration)
    {
        ApplyCurrentHorizontalVelocity();
        Vector3 targetTraverseVelocity = inputDirection * traverseSpeed;

        Vector3 newVelocity =
            new Vector3(
                TraverseAxisTowards(_rigidbody.linearVelocity.x, targetTraverseVelocity.x, acceleration, deceleration),
                _rigidbody.linearVelocity.y,
                TraverseAxisTowards(_rigidbody.linearVelocity.z, targetTraverseVelocity.z, acceleration, deceleration));

        UpdateLookDirection(newVelocity);
        
        _rigidbody.linearVelocity = newVelocity;
        UpdateCurrentHorizontalVelocity();
    }
    
    private void HandleAerialTraverse(Vector3 inputDirection)
    {
        HandleAerialTraverse(inputDirection, aerialAcceleration, aerialDeceleration);
    }
    
    // Maintains linear velocity when turning
    private void HandleGroundTraverse(Vector3 inputDirection, float acceleration, float deceleration)
    {
        ApplyCurrentHorizontalVelocity();
        
        Vector3 currentTraverseVelocity = _rigidbody.linearVelocity;
        currentTraverseVelocity.y = 0f;
        
        float currentVelocityMagnitude = currentTraverseVelocity.magnitude;
        Quaternion currentVelocityRotation = Quaternion.LookRotation(_lookDirection);
        if (MinTraverseSpeed < currentVelocityMagnitude)
        {
            currentVelocityRotation = Quaternion.LookRotation(currentTraverseVelocity);
        }
        
        float targetVelocityMagnitude = inputDirection.magnitude * traverseSpeed;
        Quaternion targetVelocityRotation = currentVelocityRotation;
        if (MinTraverseSpeed < targetVelocityMagnitude)
        {
            targetVelocityRotation = Quaternion.LookRotation(inputDirection);
        }
        if (currentVelocityMagnitude < MinTraverseSpeed && MinTraverseSpeed < targetVelocityMagnitude)
        {
            currentVelocityRotation = targetVelocityRotation;
        }

        float newVelocityMagnitude =
            TraverseAxisTowards(currentVelocityMagnitude, targetVelocityMagnitude, acceleration, deceleration);
        Quaternion newVelocityRotation = Quaternion.RotateTowards(currentVelocityRotation, targetVelocityRotation,
            traverseTurnSpeed * 360 * Time.fixedDeltaTime);

        Vector3 newVelocity = newVelocityRotation * transform.forward * newVelocityMagnitude;
        UpdateLookDirection(newVelocity);
        newVelocity.y = _rigidbody.linearVelocity.y;

        _rigidbody.linearVelocity = newVelocity;
        UpdateCurrentHorizontalVelocity();
    }

    private void HandleGroundTraverse(Vector3 inputDirection)
    {
        HandleGroundTraverse(inputDirection, groundAcceleration, groundDeceleration);
    }

    private void UpdateGroundPosition()
    {
        IsGrounded = _groundDetector.IsGrounded;

        if (!_groundDetector.IsGrounded || _isJumpingUpward) return;

        GroundPosition = transform.position;
    }
    
    private void Update()
    {
        HandleModelLook();
        
        HandleJumpInput();

        if (_resetCameraAction.WasPressedThisFrame())
        {
            //Debug.Log("Reset camera");
        }
    }

    private void FixedUpdate()
    {
        UpdateGroundPosition();
        
        Vector3 inputDirection = GetInputDirection();
        if (IsGrounded)
        {
            HandleGroundTraverse(inputDirection);
        }
        else
        {
            HandleAerialTraverse(inputDirection);
        }
        //_modelTargetLookDirection = inputDirection;
        
        float jumpDistY = transform.position.y - _jumpPosY;
        if (_isJumpingUpward && (_rigidbody.linearVelocity.y < topSpeed || topDistY <= jumpDistY))
        {
            EnterJumpTop();
            //if (topDistY <= jumpDistY) print("Max reached");
        }
        if (_isJumping && _rigidbody.linearVelocity.y < -topSpeed)
        {
            ExitJump();
        }
        
        _rigidbody.AddForce(Physics.gravity * _gravityMultiplier);

        _debugMaxJumpPosY = Mathf.Max(_debugMaxJumpPosY, transform.position.y);
    }
}
