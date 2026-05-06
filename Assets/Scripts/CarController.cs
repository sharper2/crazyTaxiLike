using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float accelerationForce = 1500f;
    [SerializeField] private float maxSpeed = 20f;

    [Header("Steering")]
    [SerializeField] private float maxSteerSpeed = 120f;
    [SerializeField] private float steerVelocityScale = 0.05f;

    private Rigidbody _rb;

    private float _throttleInput;
    private float _steerInput;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }


    private void Update()
    {
        // TEMP
        _throttleInput = Input.GetAxis("Vertical");
        _steerInput = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        ApplyThrottle();
        ApplySteer();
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
}
