using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Controls : MonoBehaviour
{
    private Rigidbody2D rb;


    private Vector2 moveInput; // movement input

    
    [SerializeField] // movement speed Inspector
    private float moveSpeed = 5f;

    private void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
    }

    // Called by PlayerInput
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>(); // Store movement input
        // Debug.Log(moveInput); it prints so teh move is getting detectted i know that much
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed; // move using rb
    }
}

