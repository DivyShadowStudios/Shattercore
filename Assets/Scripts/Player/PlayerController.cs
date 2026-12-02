using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float acceleration = 24f;
    [SerializeField] private float deceleration = 18f;
    [SerializeField] private float turnAcceleration = 30f;

    [Header("Movement Upgrades")]
    [SerializeField] private float moveSpeedMultiplier = 1f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 900f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 17f;
    [SerializeField] private float dashDuration = 0.32f;
    [SerializeField] private float dashCooldown = 0.8f;
    [SerializeField] private float dashSteering = 5f;
    [SerializeField] private float dashExitMomentum = 0.65f;

    [Header("Dash Upgrades")]
    [SerializeField] private float dashLengthMultiplier = 1f;

    [Header("Dash Protection")]
    [SerializeField] private bool invincibleDuringDash = true;

    [Header("Dash Visuals")]
    [SerializeField] private GameObject afterimagePrefab;
    [SerializeField] private Color afterimageColor = new Color(0.2f, 0.8f, 1f, 0.5f);
    [SerializeField] private float afterimageInterval = 0.035f;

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

    public float MoveSpeedMultiplier => moveSpeedMultiplier;
    public float DashLengthMultiplier => dashLengthMultiplier;

    private void Awake()
    {
        if (!rb)
            rb = GetComponent<Rigidbody2D>();

        if (!spriteRenderer)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement = Vector2.ClampMagnitude(movement, 1f);

        CalculateAim();

        if (Input.GetKeyDown(KeyCode.Space) && CanDash)
            StartDash();

        dashCooldownTimer -= Time.deltaTime;

        if (dashCooldownTimer < 0f)
            dashCooldownTimer = 0f;
    }

    private void FixedUpdate()
    {
        HandleRotation();

        if (isDashing)
            HandleDashMovement();
        else
            HandleNormalMovement();
    }

    private void HandleNormalMovement()
    {
        Vector2 targetVelocity = movement * moveSpeed * moveSpeedMultiplier;

        float rate = movement.sqrMagnitude > 0.01f
            ? acceleration
            : deceleration;

        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        rb.linearVelocity = currentVelocity;
    }

    private void CalculateAim()
    {
        if (!Camera.main)
            return;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (Vector2)mousePosition - rb.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        targetRotation = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
    }

    private void HandleRotation()
    {
        float newRotation = Mathf.MoveTowardsAngle(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(newRotation);
    }

    private void StartDash()
    {
        dashDirection = movement;

        if (dashDirection.sqrMagnitude < 0.01f && Camera.main)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            dashDirection = ((Vector2)mousePosition - rb.position).normalized;
        }

        if (dashDirection.sqrMagnitude < 0.01f)
            dashDirection = transform.up;

        dashDirection.Normalize();

        isDashing = true;

        dashTimer = dashDuration * dashLengthMultiplier;
        dashCooldownTimer = dashCooldown;

        currentVelocity = dashDirection * dashSpeed;

        rb.linearVelocity = currentVelocity;
        rb.angularVelocity = 0f;

        StartCoroutine(SpawnAfterimages());
    }

    private void HandleDashMovement()
    {
        if (movement.sqrMagnitude > 0.01f)
        {
            dashDirection = Vector2.Lerp(dashDirection, movement.normalized, dashSteering * Time.fixedDeltaTime).normalized;
        }

        rb.linearVelocity = dashDirection * dashSpeed;

        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
            StopDash();
    }

    private void StopDash()
    {
        isDashing = false;

        currentVelocity = rb.linearVelocity * dashExitMomentum;

        rb.linearVelocity = currentVelocity;

        dashDirection = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private IEnumerator SpawnAfterimages()
    {
        while (isDashing)
        {
            if (afterimagePrefab && spriteRenderer)
            {
                GameObject image = Instantiate(afterimagePrefab, transform.position, transform.rotation);

                DashAfterimage afterimage = image.GetComponent<DashAfterimage>();

                if (afterimage)
                    afterimage.Initialize(spriteRenderer.sprite, afterimageColor);
            }

            yield return new WaitForSeconds(afterimageInterval);
        }
    }

    private float GetUpgradeMultiplier(float value)
    {
        if (value <= 0f)
            return 1f;

        return value < 1f ? 1f + value : value;
    }

    public void AddSpeedUpgrade(float value)
    {
        moveSpeedMultiplier *= GetUpgradeMultiplier(value);

        Debug.Log("Speed upgrade collected! Movement speed: " + moveSpeedMultiplier + "x");
    }

    public void AddMoveSpeedMultiplier(float value)
    {
        AddSpeedUpgrade(value);
    }

    public void AddDashLengthMultiplier(float value)
    {
        dashLengthMultiplier *= GetUpgradeMultiplier(value);

        Debug.Log("Dash length multiplier: " + dashLengthMultiplier);
    }
}
