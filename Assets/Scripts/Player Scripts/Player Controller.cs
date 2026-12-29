using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJointTest : MonoBehaviour
{
    [Header("References")]
    public Camera cameraReference;
    public HingeJoint2D jointReference;
    [Header("Movement Settings")]
    [Tooltip("Target speed for the motor in degrees per second")]
    public float targetSpeed;
    [Tooltip("Maximum torque the motor can apply")]
    public float maxMotorTorque;
    public float strafeSpeed;
    [Header("Extras")]
    [Tooltip("Reference to the motor of the joint")]
    private JointMotor2D motorReference;
    
    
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
    }
    void Start()
    {
        UpdateMotor(motorReference, targetSpeed, maxMotorTorque);
    }
    public void UpdateMotor(JointMotor2D motorReference, float targetSpeed, float maxMotorTorque)
    {
        motorReference.motorSpeed = targetSpeed;
        motorReference.maxMotorTorque = maxMotorTorque;
        jointReference.motor = motorReference;
    }
    public void OnMotorLeft(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            UpdateMotor(motorReference, -targetSpeed, maxMotorTorque);
        }
        else if (context.canceled)
        {
            UpdateMotor(motorReference, 0, 0);
        }
    }
    public void OnMotorRight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            UpdateMotor(motorReference, targetSpeed, maxMotorTorque);
        }
        else if (context.canceled)
        {
            UpdateMotor(motorReference, 0, 0);
        }
    }
}
