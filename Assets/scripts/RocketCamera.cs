using UnityEngine;

public class RocketCamera : MonoBehaviour
{
    public Transform rocket;

    [Header("Position on the rocket")]
    public float forwardOffset = 0f;   // + moves toward tip, - moves toward tail
    public float heightOffset = 2f;    // + moves up, - moves down
    public float sideOffset = 0f;      // + moves right, - moves left

    [Header("Where camera looks")]
    public float lookAheadDistance = 5f; // how far ahead of rocket tip to look

    [Header("Smoothness")]
    public float positionSmooth = 8f;
    public float rotationSmooth = 8f;

    private Vector3 currentVelocity;

    void Start()
    {
        if (rocket == null)
        {
            GameObject found = GameObject.FindWithTag("Rocket");
            if (found != null) rocket = found.transform;
        }
    }

    void LateUpdate()
    {
        if (rocket == null) return;

        // Position relative to rocket in world space
        Vector3 desiredPos = rocket.position
                           + rocket.up * forwardOffset
                           + Vector3.up * heightOffset
                           + rocket.right * sideOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPos,
            ref currentVelocity,
            1f / positionSmooth
        );

        // Look toward the tip + ahead
        Vector3 lookTarget = rocket.position + rocket.up * lookAheadDistance;
        Quaternion desiredRot = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationSmooth * Time.deltaTime);
    }
}