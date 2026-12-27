using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.16f;
    [SerializeField] private float dashCooldown = 0.9f;

    public bool IsDashing => isDashing;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool isDashing;
    private float nextDashTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    // Dipanggil oleh Player Input -> Events -> Player -> Move
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        if (moveInput.sqrMagnitude > 1f)
            moveInput.Normalize();
    }

    // Dipanggil oleh Player Input -> Events -> Player -> Dash
    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (Time.timeScale == 0f || isDashing || Time.time < nextDashTime) return;

        StartCoroutine(DashRoutine());
    }

    private void FixedUpdate()
    {
        if (isDashing) return;
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        nextDashTime = Time.time + dashCooldown;

        Vector2 dashDir = moveInput.sqrMagnitude > 0.01f
            ? moveInput.normalized
            : (Vector2)transform.right;

        AudioManager.Instance?.PlayDash();
        rb.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
    }

    public void AddMoveSpeed(float amount)
    {
        moveSpeed += amount;
    }
}