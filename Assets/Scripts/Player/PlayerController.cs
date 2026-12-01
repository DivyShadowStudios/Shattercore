
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Dash Protection")]
    [SerializeField] private bool invincibleDuringDash = true;

    [Header("Dash Visuals")]
    [SerializeField] private GameObject afterimagePrefab;
    [SerializeField] private Color afterimageColor = new Color(0.2f, 0.8f, 1f, 0.5f);
    [SerializeField] private float afterimageInterval = 0.04f;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 movement;
    private Vector2 dashDirection;
    private Vector2 currentVelocity;

    private float targetRotation;
    private float dashTimer;
    private float dashCooldownTimer;

    private bool isDashing;

    public bool IsDashing => isDashing;
    public bool IsDashInvincible => isDashing && invincibleDuringDash;
    public bool CanDash => dashCooldownTimer <= 0f && !isDashing;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        HandleMovementInput();
        CalculateAim();
        HandleDashInput();

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        HandleRotation();

        if (isDashing)
        {
            HandleDashMovement();
            return;
        }

        HandleNormalMovement();
    }

    private void HandleMovementInput()
    {
        if (isDashing)
            return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;
    }

    private void HandleNormalMovement()
    {
        Vector2 targetVelocity = movement * moveSpeed;

        float rate = movement.sqrMagnitude > 0f
            ? acceleration
            : deceleration;

        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        rb.linearVelocity = currentVelocity;
    }

    private void CalculateAim()
    {
        if (Camera.main == null)
            return;

        Vector3 mousePosition =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (Vector2)mousePosition - rb.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        float angle = Mathf.Atan2(direction.y, direction.x)
                    * Mathf.Rad2Deg;

        targetRotation = angle - 90f;
    }

    private void HandleRotation()
    {
        float currentRotation = rb.rotation;

        float newRotation = Mathf.MoveTowardsAngle(currentRotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(newRotation);
    }

    private void HandleDashInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && CanDash)
        {
            StartDash();
        }
    }

    private void StartDash()
    {
        dashDirection = movement;

        if (dashDirection.sqrMagnitude < 0.01f)
        {
            if (Camera.main != null)
            {
                Vector3 mousePosition =
                    Camera.main.ScreenToWorldPoint(Input.mousePosition);

                dashDirection =
                    ((Vector2)mousePosition - rb.position).normalized;
            }
        }

        if (dashDirection.sqrMagnitude < 0.01f)
            dashDirection = Vector2.up;

        dashDirection.Normalize();

        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        currentVelocity = Vector2.zero;

        rb.angularVelocity = 0f;
        rb.linearVelocity = dashDirection * dashSpeed;

        StartCoroutine(SpawnAfterimages());
    }

    private void HandleDashMovement()
    {
        rb.linearVelocity = dashDirection * dashSpeed;

        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
            StopDash();
    }

    private void StopDash()
    {
        isDashing = false;

        rb.linearVelocity = Vector2.zero;
        currentVelocity = Vector2.zero;
        dashDirection = Vector2.zero;

        rb.angularVelocity = 0f;
    }

    private IEnumerator SpawnAfterimages()
    {
        while (isDashing)
        {
            if (afterimagePrefab != null && spriteRenderer != null)
            {
                GameObject image = Instantiate(afterimagePrefab, transform.position, transform.rotation);

                DashAfterimage afterimage =
                    image.GetComponent<DashAfterimage>();

                if (afterimage != null)
                {
                    afterimage.Initialize(spriteRenderer.sprite, afterimageColor);
                }
            }

            yield return new WaitForSeconds(afterimageInterval);
        }
    }
}
