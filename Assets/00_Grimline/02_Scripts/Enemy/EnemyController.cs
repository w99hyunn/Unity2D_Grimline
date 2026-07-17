using UnityEngine;

namespace Grimline.Gameplay
{
    public class EnemyController : MonoBehaviour
    {
        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
        private static readonly int Attack2Hash = Animator.StringToHash("Attack2");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int DeathHash = Animator.StringToHash("Death");

        private enum EnemyState
        {
            Idle,
            Chase,
            Attack,
            Hurt,
            Dead
        }

        [SerializeField] private EnemySO enemy;
        [SerializeField] private Transform attackAnchor;
        [SerializeField] private LayerMask targetLayer = 1 << 6;

        private Transform target;
        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private Entry entry;
        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private EnemyState state;
        private float nextAttackTime;
        private float hurtEndTime;
        private int facingDirection = 1;
        private int pendingAttackDirection = 1;
        private bool useAttack2Next;
        private bool isFacingLocked;
        private bool isAttackPending;

        public bool HasMoved { get; private set; }

        private void Awake()
        {
            TryGetComponent<Rigidbody2D>(out body);
            TryGetComponent<Collider2D>(out bodyCollider);
            TryGetComponent<Entry>(out entry);
            TryGetComponent<SpriteRenderer>(out spriteRenderer);
            TryGetComponent<Animator>(out animator);

            entry.SetMaxHealth(enemy.MaxHealth);
            entry.Damaged += HandleDamaged;
            entry.Died += HandleDied;

            GameManager.Instance.WaveCompleted += SelfDestroy;
        }

        private void OnDestroy()
        {
            entry.Damaged -= HandleDamaged;
            entry.Died -= HandleDied;
            if (GameManager.Instance != null)
                GameManager.Instance.WaveCompleted -= SelfDestroy;
        }

        private void SelfDestroy(int waveIndex)
        {
            if (!entry.IsAlive)
            {
                _ = DestoryDelay();
            }
        }

        private async Awaitable DestoryDelay()
        {
            await Awaitable.WaitForSecondsAsync(3f);
            Destroy(gameObject);
        }

        private void Update()
        {
            animator.SetFloat(MoveSpeedHash, Mathf.Abs(body.linearVelocity.x));
            animator.SetBool(IsGroundedHash, true);

            if (GameManager.Instance.IsPlayerDefeated && state != EnemyState.Dead)
            {
                StopAction();
                return;
            }

            switch (state)
            {
                case EnemyState.Idle:
                    TickIdle();
                    break;
                case EnemyState.Chase:
                    TickChase();
                    break;
                case EnemyState.Attack:
                    TickAttack();
                    break;
                case EnemyState.Hurt:
                    TickHurt();
                    break;
            }
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance.IsPlayerDefeated && state != EnemyState.Dead)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                return;
            }

            if (isFacingLocked)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                return;
            }

            if (state != EnemyState.Chase)
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                return;
            }

            Vector2 targetOffset = TargetOffset();
            if (!IsTargetInDetectRange(targetOffset))
            {
                body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
                state = EnemyState.Idle;
                return;
            }

            FaceTarget(targetOffset.x);
            float horizontalVelocity = Mathf.Abs(targetOffset.x) > enemy.StopDistance
                ? facingDirection * enemy.MoveSpeed
                : 0f;
            if (horizontalVelocity != 0f)
                HasMoved = true;
            body.linearVelocity = new Vector2(horizontalVelocity, body.linearVelocity.y);
        }

        private void TickIdle()
        {
            if (TryAcquireTarget())
                state = EnemyState.Chase;
        }

        private void TickChase()
        {
            Vector2 targetOffset = TargetOffset();

            if (!IsTargetInDetectRange(targetOffset))
            {
                state = EnemyState.Idle;
                return;
            }

            if (IsTargetInAttackRange(targetOffset) && Time.time >= nextAttackTime)
                state = EnemyState.Attack;
        }

        private void TickAttack()
        {
            if (isAttackPending)
                return;

            Vector2 targetOffset = TargetOffset();
            if (!IsTargetInAttackRange(targetOffset))
            {
                state = IsTargetInDetectRange(targetOffset) ? EnemyState.Chase : EnemyState.Idle;
                return;
            }

            FaceTarget(targetOffset.x);
            if (enemy.AttackType == EnemyAttackType.Ranged)
            {
                animator.SetTrigger(Attack1Hash);
                isFacingLocked = true;
                isAttackPending = true;
                pendingAttackDirection = facingDirection;
                return;
            }

            animator.SetTrigger(useAttack2Next ? Attack2Hash : Attack1Hash);
            useAttack2Next = !useAttack2Next;
            isAttackPending = true;
            pendingAttackDirection = facingDirection;
        }

        public void AnimationHit()
        {
            if (!isAttackPending || state == EnemyState.Dead || GameManager.Instance.IsPlayerDefeated)
                return;

            if (enemy.AttackType == EnemyAttackType.Ranged)
            {
                FireProjectile(pendingAttackDirection);
                isFacingLocked = false;
                CompleteAttack();
                return;
            }

            EffectManager.Instance.PlayOneShot(
                enemy.AttackEffect,
                attackAnchor,
                spriteRenderer,
                pendingAttackDirection,
                EntryTeam.Enemy,
                enemy.AttackDamage);

            CompleteAttack();
        }

        private void CompleteAttack()
        {
            isAttackPending = false;
            nextAttackTime = Time.time + enemy.AttackCooldown;
            state = TryAcquireTarget() ? EnemyState.Chase : EnemyState.Idle;
        }

        private void FireProjectile(int launchDirection)
        {
            EnemyProjectile projectile = Instantiate(
                enemy.ProjectilePrefab,
                attackAnchor.position,
                Quaternion.identity);

            projectile.Init(
                EntryTeam.Enemy,
                enemy.AttackDamage,
                launchDirection,
                enemy.ProjectileSpeed,
                enemy.ProjectileLifetime);
        }

        private void TickHurt()
        {
            if (Time.time >= hurtEndTime)
                state = TryAcquireTarget() ? EnemyState.Chase : EnemyState.Idle;
        }

        private void HandleDamaged(CombatHit hit)
        {
            if (state == EnemyState.Dead)
                return;

            hurtEndTime = Time.time + enemy.HurtDuration;
            isAttackPending = false;
            isFacingLocked = false;
            animator.SetTrigger(HitHash);
            state = EnemyState.Hurt;
        }

        private void HandleDied()
        {
            isAttackPending = false;
            isFacingLocked = false;
            state = EnemyState.Dead;
            body.linearVelocity = Vector2.zero;
            body.bodyType = RigidbodyType2D.Kinematic;
            animator.ResetTrigger(HitHash);
            animator.SetTrigger(DeathHash);
            bodyCollider.enabled = false;
        }

        private void StopAction()
        {
            isAttackPending = false;
            isFacingLocked = false;
            target = null;
            state = EnemyState.Idle;
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
            animator.ResetTrigger(Attack1Hash);
            animator.ResetTrigger(Attack2Hash);
            animator.SetFloat(MoveSpeedHash, 0f);
        }

        private Vector2 TargetOffset()
        {
            return target.position - transform.position;
        }

        private bool IsTargetInDetectRange(Vector2 targetOffset)
        {
            return targetOffset.sqrMagnitude <= enemy.DetectRange * enemy.DetectRange;
        }

        private bool IsTargetInAttackRange(Vector2 targetOffset)
        {
            return Mathf.Abs(targetOffset.x) <= enemy.AttackRange
                && Mathf.Abs(targetOffset.y) <= enemy.VerticalStopDistance;
        }

        private bool TryAcquireTarget()
        {
            Collider2D targetCollider = Physics2D.OverlapCircle(transform.position, enemy.DetectRange, targetLayer);

            if (!targetCollider)
                return false;

            if (!targetCollider.TryGetComponent<Entry>(out var candidate))
                return false;

            if (candidate.Team != EntryTeam.Player || !candidate.IsAlive)
                return false;

            target = candidate.transform;
            return true;
        }

        private void FaceTarget(float xOffset)
        {
            if (isFacingLocked)
                return;

            if (Mathf.Abs(xOffset) <= 0.01f)
                return;

            int direction = xOffset > 0f ? 1 : -1;

            if (direction == facingDirection)
                return;

            facingDirection = direction;
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * facingDirection,
                transform.localScale.y,
                transform.localScale.z);
        }
    }
}
