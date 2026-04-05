using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 movementVector;
    PlayerInput inputActions;
    float moveInput;
    float speed = 15f;

    void Awake()
    {
        inputActions = new PlayerInput();
    }

    void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;
    }

    void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;
        inputActions.Player.Disable();
    }
    void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /*void Update()
    {
        movementVector = new Vector2(0, Input.GetAxis("Vertical"));
    }*/

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f, moveInput * speed);
        // rb.transform.position += (Vector3)movementVector * speed * Time.fixedDeltaTime;
    }
}
