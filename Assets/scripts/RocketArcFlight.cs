using UnityEngine;

public class RocketArcFlight : MonoBehaviour
{
    public Transform target;
    public GameObject flameObject; // Cette ligne crée la case dans l'Inspector

    [Header("Heights")]
    private float flightHeight; 

    [Header("Speeds")]
    public float verticalSpeed = 30f;
    public float horizontalSpeed = 60f;
    public float landingSpeed = 20f;

    [Header("Rotation Speed")]
    public float rotationSpeed = 3f;

    private bool isFlying = false;
    private int phase = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartFlight();
        }

        if (!isFlying || target == null) return;

        switch (phase)
        {
            case 0: VerticalAscent(); break;
            case 1: RotateToHorizontal(); break;
            case 2: HorizontalMove(); break;
            case 3: RotateToVertical(); break;
            case 4: VerticalLanding(); break; 
        }
    }

    void StartFlight()
    {
        isFlying = true;
        phase = 0;
        flightHeight = target.position.y + 50f;

        // Active la flamme au décollage
        if (flameObject != null)
        {
            flameObject.SetActive(true);
        }
    }

    void VerticalAscent()
    {
        transform.position += Vector3.up * verticalSpeed * Time.deltaTime;
        if (transform.position.y >= flightHeight) phase = 1;
    }

    void RotateToHorizontal()
    {
        Quaternion targetRotation = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        if (Quaternion.Angle(transform.rotation, targetRotation) < 1f) phase = 2;
    }

    void HorizontalMove()
    {
        Vector3 targetHigh = new Vector3(target.position.x, flightHeight, target.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetHigh, horizontalSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, targetHigh) < 0.01f) phase = 3;
    }

    void RotateToVertical()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        if (Quaternion.Angle(transform.rotation, targetRotation) < 1f) phase = 4;
    }

    void VerticalLanding()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.position, landingSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            transform.position = target.position; 
            isFlying = false;

            // Désactive la flamme à l'atterrissage
            if (flameObject != null)
            {
                flameObject.SetActive(false);
            }
        }
    }
}