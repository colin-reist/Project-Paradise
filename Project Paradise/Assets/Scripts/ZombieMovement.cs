using System;
using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private GameObject playerToFollow;
    [SerializeField] private bool playerIsRight;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private bool _isGrounded;
    private Rigidbody2D _rb;

    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate() {
        float playerXPosition = playerToFollow.transform.position.x; 
        playerIsRight = playerXPosition >= transform.position.x;
        _isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        float currentSpeed = playerIsRight ? moveSpeed : -moveSpeed;
        if (Math.Abs(playerXPosition - transform.position.x) <= 1) {
            currentSpeed = 0;
        }
        _rb.linearVelocity = new Vector2(currentSpeed, _rb.linearVelocity.y);
    }
}
