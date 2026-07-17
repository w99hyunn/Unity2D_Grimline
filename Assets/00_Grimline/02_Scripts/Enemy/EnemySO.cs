using UnityEngine;

namespace Grimline.Gameplay
{
    public enum EnemyAttackType
    {
        Melee,
        Ranged
    }

    [CreateAssetMenu(menuName = "Grimline/Gameplay/Enemy", fileName = "Enemy")]
    public class EnemySO : ScriptableObject
    {
        [Header("Stats")]
        [SerializeField, Min(1)] private int maxHealth = 10;
        [SerializeField, Min(0f)] private float moveSpeed = 2.5f;

        [Header("AI")]
        [SerializeField, Min(0f)] private float detectRange = 7f;
        [SerializeField, Min(0f)] private float stopDistance = 0.8f;
        [SerializeField, Min(0f)] private float verticalStopDistance = 1.2f;
        [SerializeField, Min(0f)] private float attackRange = 1.2f;
        [SerializeField, Min(0f)] private float attackCooldown = 1.2f;
        [SerializeField, Min(0f)] private float hurtDuration = 0.18f;

        [Header("Attack")]
        [SerializeField] private EnemyAttackType attackType = EnemyAttackType.Melee;
        [SerializeField, Min(0)] private int attackDamage = 1;
        [SerializeField] private PlayerEffectSpec attackEffect;
        [SerializeField] private EnemyProjectile projectilePrefab;
        [SerializeField, Min(0f)] private float projectileSpeed = 6f;
        [SerializeField, Min(0.1f)] private float projectileLifetime = 3f;

        public int MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float DetectRange => detectRange;
        public float StopDistance => stopDistance;
        public float VerticalStopDistance => verticalStopDistance;
        public float AttackRange => attackRange;
        public float AttackCooldown => attackCooldown;
        public float HurtDuration => hurtDuration;
        public EnemyAttackType AttackType => attackType;
        public int AttackDamage => attackDamage;
        public PlayerEffectSpec AttackEffect => attackEffect;
        public EnemyProjectile ProjectilePrefab => projectilePrefab;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileLifetime => projectileLifetime;
    }
}
