using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJointTest : MonoBehaviour
{
    [Header("References")]
    public Camera cameraReference;
    public HingeJoint2D jointReference;
    public GameObject connectedBody;
    [Header("Movement Settings")]
    [Tooltip("Target speed for the motor in degrees per second")]
    public float targetSpeed;
    [Tooltip("Maximum torque the motor can apply")]
    public float maxMotorTorque;
    public float strafeSpeed;
    [Header("Extras")]
    [Tooltip("Reference to the motor of the joint")]
    private JointMotor2D motorReference;

    private Rigidbody2D rb;
    private Rigidbody2D connectedBodyRb;
    private float strafeInput;
    private float motorInput;
    
    
    void Awake()
    {
        if (jointReference == null)
        {
            jointReference = GetComponent<HingeJoint2D>();
            Debug.Log("Joint Reference was null, assigned from GetComponent.");
        }
        Debug.Log("Joint Reference: " + jointReference);
        motorReference = jointReference.motor;
        Debug.Log("Motor Reference: " + motorReference);
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("Rigidbody Reference: " + rb);
        if (connectedBody != null)
        {
            connectedBodyRb = connectedBody.GetComponent<Rigidbody2D>();
            Debug.Log("Connected Body Rigidbody Reference: " + connectedBodyRb);
        }
    }
    void Start()
    {
        UpdateMotor(motorReference, targetSpeed, maxMotorTorque);
    }
    void FixedUpdate()
    {
        UpdateStrafe(strafeInput);
        UpdateMotor(motorReference, -targetSpeed * motorInput, motorInput != 0? maxMotorTorque : 0);
    }
    public void UpdateMotor(JointMotor2D motorReference, float targetSpeed, float maxMotorTorque)
    {
        motorReference.motorSpeed = targetSpeed;
        motorReference.maxMotorTorque = maxMotorTorque;
        jointReference.motor = motorReference;
    }
    public void UpdateStrafe(float strafeInput)
    {
        Vector2 targetVelocity = new Vector2(strafeSpeed * strafeInput, rb.linearVelocity.y);
        Vector2 velocityChange = targetVelocity - rb.linearVelocity;
        rb.AddForce(velocityChange, ForceMode2D.Impulse);
    }
    public void OnStrafe(InputAction.CallbackContext context)
    {

        strafeInput = context.ReadValue<float>();

    }
    public void OnMotor(InputAction.CallbackContext context)
    {
        motorInput = context.ReadValue<float>();
    }
}
