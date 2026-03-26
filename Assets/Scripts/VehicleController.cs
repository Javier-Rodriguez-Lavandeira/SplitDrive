using UnityEngine;

public class VehicleController : MonoBehaviour
{
    public Rigidbody rb;

    public Transform leftWheel;
    public Transform rightWheel;
    public Transform forwardDirection;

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



    void Start()
    {
        currentWidth = Vector3.Distance(leftWheel.localPosition, rightWheel.localPosition);
    }

    void FixedUpdate()
    {
        AlignToGround();
        //StabilizeUpright();
        HandleMovement();
        HandleExpansion();
        ApplySidewaysFriction();

    }

    void HandleMovement()
    {
        // Keyboard test inputs
        float leftInput = 0;
        float rightInput = 0;

        if (Input.GetKey(KeyCode.E)) rightInput = 1;
        if (Input.GetKey(KeyCode.D)) rightInput = -1;

        if (Input.GetKey(KeyCode.Q)) leftInput = 1;
        if (Input.GetKey(KeyCode.A)) leftInput = -1;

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

        if (Input.GetKey(KeyCode.Z)) expandInput = 1;
        if (Input.GetKey(KeyCode.X)) expandInput = -1;

        currentWidth += expandInput * expandSpeed * Time.fixedDeltaTime;
        currentWidth = Mathf.Clamp(currentWidth, minWidth, maxWidth);

        float halfWidth = currentWidth / 2f;

        // Move wheels
        leftWheel.localPosition = new Vector3(leftWheel.localPosition.x, -halfWidth, leftWheel.localPosition.z);
        rightWheel.localPosition = new Vector3(leftWheel.localPosition.x, halfWidth, rightWheel.localPosition.z);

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

        leftWheel.Rotate(-Vector3.up, leftRotation);
        rightWheel.Rotate(-Vector3.up, rightRotation);
    }

    void ApplySidewaysFriction()
    {
        Vector3 sidewaysVelocity = Vector3.Dot(rb.linearVelocity, transform.right) * transform.right;

        rb.AddForce(-sidewaysVelocity * 4f, ForceMode.Acceleration);
    }


    void AlignToGround()
    {
        RaycastHit hit;

        Vector3 targetNormal;

        if (Physics.Raycast(transform.position, -transform.right, out hit, groundRayDistance, groundLayer))
        {
            // Normal del suelo
            targetNormal = hit.normal;
        }
        else
        {
            //  Aquí está lo que quieres: alinearse con el mundo (caída)
            targetNormal = Vector3.down;
        }

        // Suavizado de la normal
        groundNormal = targetNormal;// Vector3.Lerp(groundNormal, targetNormal, alignmentSpeed * Time.fixedDeltaTime);

        // Proyectar forward sobre el plano de esa normal
        Vector3 projectedForward = Vector3.ProjectOnPlane(transform.forward, groundNormal).normalized;

        if (projectedForward != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(projectedForward, groundNormal);

            rb.MoveRotation(targetRotation);// Quaternion.Slerp(rb.rotation, targetRotation, alignmentSpeed * Time.fixedDeltaTime));
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 origin = transform.position;
        Vector3 direction = -transform.right * groundRayDistance;

        Gizmos.DrawLine(origin, origin + direction);

        // Dibujar esfera al final del raycast
        Gizmos.DrawSphere(origin + direction, 0.1f);    
    }




}