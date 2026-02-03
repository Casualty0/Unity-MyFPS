using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movespeed")]
    public float speed = 5f;
    public float gravity = -9.81f;

    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;

    [Header("Jump")]
    public float jumpHeight = 2f;

    private CharacterController controller;
    private float DashTime ;
    private bool isDashing ;
    private bool isGrounded;

    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // keeps player grounded
        }

        // --- Movement input ---
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // --- Dash ---
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing)
        {
            isDashing = true;
            DashTime = dashDuration;

            // If player is moving, dash in that direction
            if (move.magnitude > 0.1f)
                move = move.normalized;
        }

        if (isDashing)
        {
            controller.Move(move * dashSpeed * Time.deltaTime);
            DashTime -= Time.deltaTime;

            if (DashTime <= 0f)
                isDashing = false;
        }
        else
        {
            controller.Move(move * speed * Time.deltaTime);
        }

        // --- Jump ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // --- Gravity ---
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}