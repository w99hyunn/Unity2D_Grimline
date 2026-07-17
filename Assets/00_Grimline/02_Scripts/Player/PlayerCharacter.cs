using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimline.Gameplay
{
    public class PlayerCharacter : MonoBehaviour
    {
        [SerializeField] private PlayerSO playerData;
        [SerializeField] private LayerMask groundLayer = -1;
        [SerializeField] private Vector2 groundCheckOffset = new(0f, -0.92f);
        [SerializeField, Min(0.02f)] private float groundCheckRadius = 0.22f;
        [SerializeField, Range(0f, 0.25f)] private float coyoteSeconds = 0.1f;

        private Rigidbody2D body;
        private Entry entry;
        private PlayerSkillController skillController;
        private PlayerSlowMotionController slowMotionController;

        private float moveInput;
        private float verticalInput;
        private bool jumpRequested;

        private bool isGrounded;
        private int jumpCount;
        private bool isFastFalling;
        private bool fastFallLandingArmed;
        private float lastGroundContactFixedTime = float.NegativeInfinity;

        private float attackMotionElapsed = float.MaxValue;
        private int attackMotionDirection = 1;

        private float dashElapsed = float.MaxValue;
        private float nextDashTime;
        private int dashDirection = 1;

        private int facingDirection = 1;

        private bool landingSmokePending;
        private Vector2 landingSmokePosition;
        private bool doubleJumpSmokePending;
        private bool dashSmokePending;

        public float MoveInput => moveInput;
        public float VerticalVelocity => body.linearVelocity.y;
        public int FacingDirection => facingDirection;
        public bool IsGrounded => isGrounded;
        public bool IsHoldingLeft => moveInput < -0.5f;
        public bool IsHoldingRight => moveInput > 0.5f;
        public bool IsHoldingDown => verticalInput < -0.5f;
        public bool IsHoldingUp => verticalInput > 0.5f;
        public bool IsFastFalling => isFastFalling;
        public Entry Entry => entry;
        public PlayerSkillController SkillController => skillController;
        public PlayerSlowMotionController SlowMotionController => slowMotionController;
        public SkillSO[] Skills => playerData.Skills;
        public EffectSO[] Effects => playerData.Effects;
        public bool IsRunMoving => isGrounded
            && Mathf.Abs(body.linearVelocity.x) > 0.08f
            && !IsAttackMotionActive
            && !IsDashActive;
        public bool IsAttackMotionActive => attackMotionElapsed < playerData.AttackMotionDuration;
        public bool IsDashActive => dashElapsed < playerData.DashDuration;

        public bool IsAfterimageMovementActive =>
            IsRunMoving
            || IsDashActive
            || (!isGrounded
                && (Mathf.Abs(body.linearVelocity.x) > 0.08f || Mathf.Abs(body.linearVelocity.y) > 0.35f));

        public bool ConsumeLandingSmoke(out Vector2 position)
        {
            position = landingSmokePosition;
            if (!landingSmokePending)
                return false;
            landingSmokePending = false;
            return true;
        }

        public bool ConsumeDoubleJumpSmoke() => TakePending(ref doubleJumpSmokePending);

        public bool ConsumeDashSmoke() => TakePending(ref dashSmokePending);

        public void StartAttackMovement()
        {
            attackMotionElapsed = 0f;
            attackMotionDirection = facingDirection;
            dashElapsed = float.MaxValue;
        }

        private void Awake()
        {
            TryGetComponent<Rigidbody2D>(out body);
            TryGetComponent<Entry>(out entry);
            TryGetComponent<PlayerSkillController>(out skillController);
            TryGetComponent<PlayerSlowMotionController>(out slowMotionController);
            entry.SetMaxHealth(playerData.MaxHealth);
            GameManager.Instance.RegisterPlayer(this);
        }

        private void FixedUpdate()
        {
            if (!entry.IsAlive)
            {
                body.linearVelocity = Vector2.zero;
                dashElapsed = float.MaxValue;
                isFastFalling = false;
                return;
            }

            Vector2 velocity = body.linearVelocity;
            isGrounded = FeetOverlapGround() || CoyoteGrounded();

            if (isGrounded && body.linearVelocity.y <= 0f)
                jumpCount = 0;

            UpdateFacingDirection();

            ApplyLocomotion(ref velocity, Time.fixedDeltaTime, isGrounded);
            isFastFalling = false;

            if (jumpRequested && jumpCount < playerData.MaxJumpCount)
            {
                if (!isGrounded && jumpCount > 0)
                    doubleJumpSmokePending = true;

                velocity.y = playerData.JumpPower;
                jumpCount++;
            }

            if (!isGrounded && verticalInput < -0.5f)
            {
                fastFallLandingArmed = true;

                if (velocity.y > -playerData.FastFallSpeed)
                    velocity.y = -playerData.FastFallSpeed;

                if (velocity.y <= -playerData.FastFallSpeed)
                    isFastFalling = true;
            }

            body.linearVelocity = velocity;
            jumpRequested = false;
        }

        private void OnCollisionEnter2D(Collision2D collision) => HandleGroundCollision(collision);

        private void OnCollisionStay2D(Collision2D collision) => HandleGroundCollision(collision);

        private void OnMove(InputValue value)
        {
            Vector2 input = value.Get<Vector2>();
            moveInput = input.x;
            verticalInput = input.y;
            UpdateFacingDirection();
        }

        private void OnJump(InputValue value)
        {
            if (value.isPressed)
                jumpRequested = true;
        }

        private void OnDash(InputValue value)
        {
            if (value.isPressed)
                TryStartDash();
        }

        private static bool TakePending(ref bool pending)
        {
            if (!pending)
                return false;
            pending = false;
            return true;
        }

        private bool FeetOverlapGround() =>
            Physics2D.OverlapCircle((Vector2)body.position + groundCheckOffset, groundCheckRadius, groundLayer) != null;

        private bool CoyoteGrounded()
        {
            return Time.fixedTime - lastGroundContactFixedTime <= coyoteSeconds;
        }

        private void HandleGroundCollision(Collision2D collision)
        {
            if ((groundLayer.value & (1 << collision.gameObject.layer)) == 0)
                return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y <= 0.5f)
                    continue;

                lastGroundContactFixedTime = Time.fixedTime;

                if (fastFallLandingArmed)
                {
                    landingSmokePosition = new Vector2(body.position.x, contact.point.y);
                    landingSmokePending = true;
                    fastFallLandingArmed = false;
                }

                return;
            }
        }

        private void ApplyLocomotion(ref Vector2 velocity, float deltaTime, bool groundedForMovement)
        {
            if (dashElapsed < playerData.DashDuration)
            {
                dashElapsed += deltaTime;
                if (dashElapsed <= playerData.DashDuration)
                    velocity.x = dashDirection * playerData.DashSpeed;
                return;
            }

            if (attackMotionElapsed < playerData.AttackMotionDuration)
            {
                attackMotionElapsed += deltaTime;
                if (attackMotionElapsed <= playerData.AttackLungeDuration)
                {
                    velocity.x = attackMotionDirection * Mathf.Max(
                        playerData.AttackForwardSpeed,
                        Mathf.Abs(velocity.x) * playerData.AttackCarrySpeedMultiplier);
                }
                else
                {
                    velocity.x = Mathf.MoveTowards(velocity.x, 0f, playerData.AttackBrakeSpeed * deltaTime);
                }

                return;
            }

            float targetVx = Mathf.Abs(moveInput) > 0.01f ? moveInput * playerData.MoveSpeed : 0f;
            velocity.x = Mathf.MoveTowards(
                velocity.x,
                targetVx,
                (Mathf.Abs(targetVx) > 0f
                    ? playerData.MoveAcceleration
                    : (groundedForMovement ? playerData.RunStopDeceleration : playerData.MoveDeceleration)) * deltaTime);
        }

        private void TryStartDash()
        {
            if (!entry.IsAlive || Time.time < nextDashTime || IsAttackMotionActive)
                return;

            dashElapsed = 0f;
            dashDirection = facingDirection;
            nextDashTime = Time.time + playerData.DashCooldown;
            dashSmokePending = true;
        }

        private void UpdateFacingDirection()
        {
            if (IsAttackMotionActive || IsDashActive)
                return;

            if (moveInput > 0.01f && facingDirection < 0)
                facingDirection = 1;
            else if (moveInput < -0.01f && facingDirection > 0)
                facingDirection = -1;
            else
                return;

            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * facingDirection,
                transform.localScale.y,
                transform.localScale.z);
        }
    }
}
