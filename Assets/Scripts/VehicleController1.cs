using UnityEngine;

public class VehicleController1 : MonoBehaviour
{
    public ArduinoController serialInput;
    public Rigidbody rb;

    public Transform leftWheel;
    public Transform rightWheel;
    //public Transform forwardDirection;

    [Header("Motor Settings")]
    public float motorPower = 15f;

    [Header("Speed Limit")]
    public float maxSpeed = 10f;

    [Header("Acceleration")]
    public float acceleration = 3f;
    public float deceleration = 6f;

    private float leftCurrentTorque = 0f;
    private float rightCurrentTorque = 0f;

    [Header("Expansion System")]
    public Transform axleCylinder;

    public float minWidth = 1.2f;
    public float maxWidth = 3f;

    public float expandSpeed = 2f;

    private float currentWidth;

    [Header("Ground Alignment")]
    public LayerMask groundLayer;
    public float groundRayDistance = 1.5f;
    public float alignmentSpeed = 5f;

    private Vector3 groundNormal = Vector3.up;

    [Header("Wheel Visuals")]
    public float wheelRotationSpeed = 200f;

    public bool playing = false;

    void Start()
    {
        currentWidth = Vector3.Distance(leftWheel.localPosition, rightWheel.localPosition);
    }

    void FixedUpdate()
    {
        if (!playing) return;

        AlignToGround();
        //StabilizeUpright();
        HandleMovement();
        HandleExpansion();
        ApplySidewaysFriction();

    }

    void HandleMovement()
    {
        // Keyboard test inputs
        //float leftInput = 0;
        //float rightInput = 0;

        //if (Input.GetKey(KeyCode.E)) rightInput = 1;
        //if (Input.GetKey(KeyCode.D)) rightInput = -1;

        //if (Input.GetKey(KeyCode.Q)) leftInput = 1;
        //if (Input.GetKey(KeyCode.A)) leftInput = -1;

        float leftInput = serialInput.leftInput;
        float rightInput = serialInput.rightInput;

        if (leftInput == 0 && rightInput == 0)
        {
            rb.linearDamping = 2f;
        }
        else
        {
            rb.linearDamping = 0.5f;
        }


        float accelRateLeft = (leftInput != 0) ? acceleration : deceleration;
        float accelRateRight = (rightInput != 0) ? acceleration : deceleration;

        leftCurrentTorque = Mathf.MoveTowards(
            leftCurrentTorque,
            leftInput,
            accelRateLeft * Time.fixedDeltaTime
        );

        rightCurrentTorque = Mathf.MoveTowards(
            rightCurrentTorque,
            rightInput,
            accelRateRight * Time.fixedDeltaTime
        );

        Vector3 leftForce = transform.forward * leftCurrentTorque * motorPower;
        Vector3 rightForce = transform.forward * rightCurrentTorque * motorPower;

        if (leftCurrentTorque > 0 && rightCurrentTorque > 0)
        {
            leftForce *= 1.2f;
            rightForce *= 1.2f;
        }

        rb.AddForceAtPosition(leftForce, leftWheel.position);
        rb.AddForceAtPosition(rightForce, rightWheel.position);

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        AnimateWheels(leftCurrentTorque, rightCurrentTorque);
    }

    void HandleExpansion()
    {
        float expandInput = 0;

        //if (Input.GetKey(KeyCode.Z)) expandInput = 1;
        //if (Input.GetKey(KeyCode.X)) expandInput = -1;

        if (serialInput.button1) expandInput = 1;
        if (serialInput.button2) expandInput = -1;

        currentWidth += expandInput * expandSpeed * Time.fixedDeltaTime;
        currentWidth = Mathf.Clamp(currentWidth, minWidth, maxWidth);

        float halfWidth = currentWidth / 2f;

        // Move wheels
        leftWheel.localPosition = new Vector3(-halfWidth, leftWheel.localPosition.y, leftWheel.localPosition.z);
        rightWheel.localPosition = new Vector3(halfWidth, leftWheel.localPosition.y, rightWheel.localPosition.z);

        // Stretch the axle
        Vector3 scale = axleCylinder.localScale;
        scale.y = currentWidth/2;
        axleCylinder.localScale = scale;

        float stability = Mathf.InverseLerp(minWidth, maxWidth, currentWidth);
        rb.angularDamping = Mathf.Lerp(1f, 2f, stability);
    }

    void AnimateWheels(float leftTorque, float rightTorque)
    {
        float speed = rb.linearVelocity.magnitude;
        //Debug.Log(speed);
        if (speed <= 1.5f && speed > 0)
        {
            speed = 4;
        }
        float leftRotation = leftTorque * wheelRotationSpeed * speed * Time.fixedDeltaTime;
        float rightRotation = rightTorque * wheelRotationSpeed * speed * Time.fixedDeltaTime;

        leftWheel.Rotate(Vector3.right, leftRotation);
        rightWheel.Rotate(Vector3.right, rightRotation);
    }

    void ApplySidewaysFriction()
    {
        Vector3 sidewaysVelocity = Vector3.Dot(rb.linearVelocity, transform.forward) * transform.forward;

        rb.AddForce(-sidewaysVelocity * 4f, ForceMode.Acceleration);
    }


    


    void AlignToGround()
    {
        RaycastHit hit;

        Vector3 targetNormal;


        //Debug.DrawLine(transform.position, transform.position + Vector3.down * groundRayDistance, Color.red, 5f);

        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundRayDistance, groundLayer))
        {
            // Normal del suelo
            targetNormal = hit.normal;
            
        }
        else
        {
            //  Aquí está lo que quieres: alinearse con el mundo (caída)
            //targetNormal = Vector3.down;
            targetNormal = Vector3.up;
        }
        //Debug.DrawLine(hit.point, hit.point + hit.normal * 2f, Color.green, 5f);

        //Vector3 forwardCorrected = Vector3.Cross(targetNormal, -transform.right);
        //Debug.DrawLine(transform.position, transform.position + forwardCorrected * 1f, Color.blue, 5f);

        //Quaternion targetRotation = Quaternion.LookRotation(forwardCorrected, groundNormal);
        Vector3 forwardProjected = Vector3.ProjectOnPlane(transform.forward, targetNormal).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(forwardProjected, targetNormal);

        if (forwardProjected == Vector3.zero)
            forwardProjected = transform.forward;
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, alignmentSpeed * Time.fixedDeltaTime));
        

    }

    
}