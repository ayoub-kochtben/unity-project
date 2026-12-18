using UnityEngine;

public class RocketController : MonoBehaviour
{
    [Header("Thrust")]
    public float thrustForce = 50f;
    public float maxSpeed = 80f;
    public float drag = 0.98f;

    [Header("Rotation")]
    public float pitchTorque = 15f;   // up/down tilt
    public float yawTorque = 15f;     // left/right tilt
    public float rotationDamping = 0.92f;

    [Header("Autopilot")]
    public Transform[] planets;
    public float autopilotSpeed = 40f;
    public float arrivalDistance = 20f;
    public float autopilotRotateSpeed = 2f;
    public KeyCode autopilotKey = KeyCode.Tab;

    private Rigidbody rb;
    private bool autopilotOn = false;
    private int currentPlanetIndex = 0;
    private bool tourComplete = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(autopilotKey))
        {
            autopilotOn = !autopilotOn;
            tourComplete = false;
        }
    }

    void FixedUpdate()
    {
        if (autopilotOn)
            HandleAutopilot();
        else
            HandleManualFlight();

        // Smooth drag on velocity
        rb.linearVelocity *= drag;

        // Smooth damping on rotation
        rb.angularVelocity *= rotationDamping;
    }

    void HandleManualFlight()
    {
        // Space = thrust forward along rocket's own forward axis
        if (Input.GetKey(KeyCode.Space))
            rb.AddForce(transform.up * thrustForce);

        // Up/Down arrows = pitch (tilt nose up or down)
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            rb.AddTorque(transform.right * pitchTorque);

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            rb.AddTorque(-transform.right * pitchTorque);

        // Left/Right arrows = yaw (tilt left or right)
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            rb.AddTorque(transform.forward * yawTorque);

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            rb.AddTorque(-transform.forward * yawTorque);

        // Speed cap
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    void HandleAutopilot()
    {
        if (planets.Length == 0 || tourComplete) return;

        Transform target = planets[currentPlanetIndex];
        Vector3 direction = (target.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, target.position);

        Quaternion targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
        rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, autopilotRotateSpeed * Time.fixedDeltaTime));

        rb.AddForce(direction * autopilotSpeed);

        rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, 0.1f);

        if (rb.linearVelocity.magnitude > autopilotSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * autopilotSpeed;

        if (distance < arrivalDistance)
        {
            currentPlanetIndex++;
            if (currentPlanetIndex >= planets.Length)
            {
                tourComplete = true;
                autopilotOn = false;
            }
        }
    }
}