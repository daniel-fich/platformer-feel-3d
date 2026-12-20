using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class Player : MonoBehaviour
{
    public Vector3 GroundPosition { get ; private set; }
    //public bool IsGrounded => _groundDetector.IsGrounded;
    public bool IsGrounded { get ; private set; }
    public Vector3 LookDirection { get; private set; }
    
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
    
    [Header("Ground traverse acceleration settings")]
    public float groundAcceleration = 20;
    public float groundDeceleration = 70;
    [Header("Aerial traverse acceleration settings")]
    public float jumpAcceleration = 5;
    public float aerialAcceleration = 5;
    public float aerialPassiveDeceleration = 50;
    public float aerialActiveDeceleration = 50;
    
    [Header("Traverse settings")]
    public float traverseSpeed = 7;
    public float traverseTurnSpeed = 2; // Amount of 360 deg rotations per sec
    //public float minTraverseRotationSpeed = 1000;
    //public float maxTraverseRotationSpeed = 1;
    
    [Header("Other settings")]
    public float modelLookTurnSpeed = 10f;
    public bool forceTraverseVelocity = true;
    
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
        LookDirection = transform.forward;
        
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
        print($"Top dist y: {transform.position.y - _jumpPosY} - Speed: {_rigidbody.linearVelocity.y} - Max reached: {topDistY <= jumpDistY}");
        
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
        
        print($"Max dist y: {_debugMaxJumpPosY - _jumpPosY}");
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
        LookDirection = lookDirection;
    }
    
    private float TraverseAxisTowards(float currentVelocity, float targetVelocity, float acceleration, float passiveDeceleration, float activeDeceleration)
    {
        bool isActiveDeceleration = false;
        if (currentVelocity != 0 && targetVelocity != 0 && !Utility.IsEqualSigns(currentVelocity, targetVelocity))
        {
            targetVelocity = 0;
            isActiveDeceleration = true;
        }

        if (Mathf.Abs(targetVelocity) < Mathf.Abs(currentVelocity))
        {
            acceleration = passiveDeceleration;
            if (isActiveDeceleration) acceleration = activeDeceleration;
            //print("active deceleration");
            //if (0.1f < Mathf.Abs(targetVelocity - currentVelocity))
            //else print("pasive deceleration");
        }
        
        return Mathf.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
    }

    private void UpdateCurrentHorizontalVelocity()
    {
        if (!forceTraverseVelocity) return;
        _currentHorizontalVelocity = _rigidbody.linearVelocity;
        _currentHorizontalVelocity.y = 0f;
    }

    private void ApplyCurrentHorizontalVelocity()
    {
        if (!forceTraverseVelocity) return;
        _rigidbody.linearVelocity = new Vector3(_currentHorizontalVelocity.x, _rigidbody.linearVelocity.y,
            _currentHorizontalVelocity.z);
    }
    
    // Linear velocity will accelerate/decelerate when turning. (Doesn't maintain linear velocity when turning.)
    private void HandleAerialTraverse(Vector3 inputDirection, float acceleration, float passiveDeceleration, float activeDeceleration)
    {
        ApplyCurrentHorizontalVelocity();
        Vector3 targetTraverseVelocity = inputDirection * traverseSpeed;

        Vector3 newVelocity =
            new Vector3(
                TraverseAxisTowards(_rigidbody.linearVelocity.x, targetTraverseVelocity.x, acceleration, passiveDeceleration, activeDeceleration),
                _rigidbody.linearVelocity.y,
                TraverseAxisTowards(_rigidbody.linearVelocity.z, targetTraverseVelocity.z, acceleration, passiveDeceleration, activeDeceleration));

        UpdateLookDirection(newVelocity);
        
        _rigidbody.linearVelocity = newVelocity;
        UpdateCurrentHorizontalVelocity();
    }
    
    private void HandleAerialTraverse(Vector3 inputDirection)
    {
        float acceleration = aerialAcceleration;
        if (_isJumpingUpward) acceleration = jumpAcceleration;
        
        HandleAerialTraverse(inputDirection, acceleration, aerialPassiveDeceleration, aerialActiveDeceleration);
    }
    
    // Maintains linear velocity when turning
    private void HandleGroundTraverse(Vector3 inputDirection, float acceleration, float deceleration)
    {
        ApplyCurrentHorizontalVelocity();
        
        Vector3 currentTraverseVelocity = _rigidbody.linearVelocity;
        currentTraverseVelocity.y = 0f;
        
        float currentVelocityMagnitude = currentTraverseVelocity.magnitude;
        Quaternion currentVelocityRotation = Quaternion.LookRotation(LookDirection);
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
            TraverseAxisTowards(currentVelocityMagnitude, targetVelocityMagnitude, acceleration, deceleration, deceleration);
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
        //HandleAerialTraverse(inputDirection);
    }

    private void UpdateGroundPosition()
    {
        IsGrounded = _groundDetector.IsColliding;

        if (!_groundDetector.IsColliding || _isJumpingUpward) return;

        GroundPosition = transform.position;
    }
    
    private void Update()
    {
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
        
        if (transform.position.y < -10) GameManager.Instance.Die();
    }
}
