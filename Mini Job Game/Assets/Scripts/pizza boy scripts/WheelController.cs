using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelController : MonoBehaviour
{
private Rigidbody rb;

public WheelCollider frontRight;
public WheelCollider frontLeft;
public WheelCollider backRight;
public WheelCollider backLeft;

public float acceleration = 1.0f;
public float breakingForce = 100000.0f;
public float maxTurnAngle = 50.0f;
public float tiltAngle = 1f;

private float currentAcceleration = 0.0f;
private float currentBreakForce = 0.0f;
private float currentTurnAngle = 0.0f;
private float maxAcceleration = 400.0f;



// Start is called before the first frame update
void Start()
{
    rb = GetComponent<Rigidbody>();
}


// Update is called once per frame
void FixedUpdate()
{
    // Get Forward/reverse acceleration from the vertical axis (W and S keys)
    if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))
    {
        currentAcceleration += acceleration * Input.GetAxis("Vertical");

    }
    if (currentAcceleration >= maxAcceleration)
    {
        currentAcceleration = maxAcceleration;
    }
    if (currentAcceleration <= -maxAcceleration)
    {
        currentAcceleration = -maxAcceleration;
    }


    // If we're pressing space, give currentbreakingforce a value
    if (Input.GetKey(KeyCode.Space))
    {
        currentBreakForce = breakingForce * 100;
        currentAcceleration = 0;
    }
    else
    {
        currentBreakForce = 0.0f;
    }

    // Apply acceleration to front wheels
    backRight.motorTorque = currentAcceleration * 50000;
    backLeft.motorTorque = currentAcceleration * 50000;
    frontRight.motorTorque = currentAcceleration * 50000;
    frontLeft.motorTorque = currentAcceleration * 50000;


    frontRight.brakeTorque = currentBreakForce;
    frontLeft.brakeTorque = currentBreakForce;
    backLeft.brakeTorque = currentBreakForce;
    backRight.brakeTorque = currentBreakForce;

    // Take care of the steering
    currentTurnAngle = maxTurnAngle * Input.GetAxis("Horizontal");
    frontLeft.steerAngle = currentTurnAngle;
    frontRight.steerAngle = currentTurnAngle;


}
void Update()
{
    
    
    
}
}
