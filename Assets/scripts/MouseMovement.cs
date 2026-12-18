using UnityEngine;
using UnityEngine.EventSystems;

public class MouseMovement : MonoBehaviour
{
    public static MouseMovement Instance;

    public float mouseSensitivity = 100f;

    float xRotation = 0f;
    float yRotation = 0f;

    private bool isLocked = true;

    // false = camera can rotate
    // true = camera is paused (inventory open)
    public bool updatingRotation = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        updatingRotation = false;
        LockCursor();
    }

    void Update()
    {
        // Stop camera rotation when inventory is open
        if (updatingRotation) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            else
            {
                LockCursor();
            }
        }

        if (isLocked)
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            yRotation += mouseX;

            transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isLocked = true;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isLocked = false;
    }
}