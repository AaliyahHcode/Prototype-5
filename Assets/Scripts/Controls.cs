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
    private void Update()
    {
        moveInput = Vector2.zero;
        if (Keyboard.current == null) return;
        if (CompareTag("Player1"))
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y = 1;
            if (Keyboard.current.sKey.isPressed) moveInput.y = -1;
            if (Keyboard.current.aKey.isPressed) moveInput.x = -1;
            if (Keyboard.current.dKey.isPressed) moveInput.x = 1;
        }
        if (CompareTag("Player2"))
        {
            if (Keyboard.current.upArrowKey.isPressed) moveInput.y = 1;
            if (Keyboard.current.downArrowKey.isPressed) moveInput.y = -1;
            if (Keyboard.current.leftArrowKey.isPressed) moveInput.x = -1;
            if (Keyboard.current.rightArrowKey.isPressed) moveInput.x = 1;
        }
    }
   

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed; // move using rb
    }
}

