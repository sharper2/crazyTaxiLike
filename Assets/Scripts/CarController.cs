using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float accelerationForce = 1500f;
    [SerializeField] private float maxSpeed = 20f;

    [Header("Steering")]
    [SerializeField] private float maxSteerSpeed = 120f;
    [SerializeField] private float steerVelocityScale = 0.05f;

    [Header("Lateral Drag")] [SerializeField]
    private float lateralDragCoefficient = 0.9f;

    [Header("Ground Detection")] 
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private float groundCheckDistance = 0.6f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Airborne")] [SerializeField] private float gravityMultiplier = 3f;
    
    [Header("Orientation")]
    [SerializeField] private float orientationSnapSpeed = 15f;
    
    private bool _isGrounded;
    private RaycastHit _groundHit;
    
    private bool _wasGrounded;

    private Rigidbody _rb;

    private float _throttleInput;
    private float _steerInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
    }

    private void Update()
    {
        // TEMP
        _throttleInput = Input.GetAxis("Vertical");
        _steerInput = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        CheckGrounded();
        HandleLandingSnap();
        ApplyThrottle();
        ApplyGravity();

        if (_isGrounded)
        {
            ApplySteer();
            ApplyLateralDrag();
        }
    }

    private void ApplyThrottle()
    {
        if (_rb.linearVelocity.magnitude > maxSpeed) return;
        
        Vector3 force = transform.forward * (_throttleInput * accelerationForce);
        _rb.AddForce(force, ForceMode.Force);
    }

    private void ApplySteer()
    {
        // steering scales based on speed
        float velocityFactor = Mathf.Clamp01(_rb.linearVelocity.magnitude * steerVelocityScale);
        float steerThisFrame = _steerInput * maxSteerSpeed * velocityFactor * Time.fixedDeltaTime;
        
        transform.Rotate(0f, steerThisFrame, 0f);
    }

    private void ApplyLateralDrag()
    {
        Vector3 lateralVelocity = Vector3.Dot(_rb.linearVelocity, transform.right) * transform.right;
        _rb.linearVelocity -= lateralVelocity * lateralDragCoefficient;
    }

    private void CheckGrounded()
    {
        _isGrounded = Physics.SphereCast(
            transform.position, 
            groundCheckRadius, 
            Vector3.down, 
            out _groundHit,
            groundCheckDistance, 
            groundLayer
        );
    }

    private void HandleLandingSnap()
    {
        if (_isGrounded && !_wasGrounded)
        {
            Vector3 euler = transform.eulerAngles;
            transform.eulerAngles = new Vector3(0f, euler.y, 0f);
        }
        _wasGrounded = _isGrounded;
    }

    private void ApplyGravity()
    {
        if (!_isGrounded)
            _rb.AddForce(Vector3.down * (Physics.gravity.magnitude * (gravityMultiplier - 1) * _rb.mass));
    }
    
    //DEBUG
    private void OnDrawGizmos()
    {
        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.down * groundCheckDistance, groundCheckRadius);
    }
}
