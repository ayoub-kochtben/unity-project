using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public Animator anim;

    public float speed = 12f;
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("Flight")]
    public bool canFly = false;
    public float flySpeed = 10f;
    public float verticalFlySpeed = 8f;

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        if (canFly)
        {
            HandleFlyMovement();
            return;
        }

        HandleNormalMovement();
    }

    void HandleNormalMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // DEBUG — remove once fixed
        if (Mathf.Abs(x) > 0.01f || Mathf.Abs(z) > 0.01f)
            Debug.Log($"[Movement] x={x:F3}  z={z:F3}  mouse=({Input.GetAxis("Mouse X"):F3}, {Input.GetAxis("Mouse Y"):F3})");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (anim != null)
        {
            anim.SetBool("isFlying", false);
            float movementAmount = new Vector2(x, z).magnitude;
            anim.SetFloat("speed", movementAmount);
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleFlyMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        float yMove = 0f;

        if (Input.GetKey(KeyCode.V))
            yMove = verticalFlySpeed;
        else if (Input.GetKey(KeyCode.LeftControl))
            yMove = -verticalFlySpeed;

        Vector3 flyMove = new Vector3(move.x, yMove, move.z);
        controller.Move(flyMove * flySpeed * Time.deltaTime);

        if (anim != null)
        {
            anim.SetFloat("speed", 0f);
            anim.SetBool("isFlying", true);
        }

        velocity.y = 0f;
    }
}