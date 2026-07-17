using UnityEngine;

namespace Grimline.Gameplay
{
    [CreateAssetMenu(menuName = "Grimline/Gameplay/Player", fileName = "Player")]
    public class PlayerSO : ScriptableObject
    {
        [Header("Stats")]
        [SerializeField, Min(1)] private int maxHealth = 10;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 7f;
        [SerializeField, Min(0f)] private float moveAcceleration = 70f;
        [SerializeField, Min(0f)] private float moveDeceleration = 85f;
        [SerializeField, Min(0f)] private float runStopDeceleration = 40f;
        [SerializeField, Min(0f)] private float jumpPower = 14f;
        [SerializeField, Min(0f)] private float fastFallSpeed = 20f;
        [SerializeField, Min(1)] private int maxJumpCount = 2;
        [SerializeField, Min(0f)] private float dashSpeed = 18f;
        [SerializeField, Min(0f)] private float dashDuration = 0.12f;
        [SerializeField, Min(0f)] private float dashCooldown = 0.35f;

        [Header("Combat Movement")]
        [SerializeField, Min(0f)] private float attackMotionDuration = 0.44f;
        [SerializeField, Min(0f)] private float attackLungeDuration = 0.11f;
        [SerializeField, Min(0f)] private float attackForwardSpeed = 5.8f;
        [SerializeField, Min(0f)] private float attackCarrySpeedMultiplier = 0.85f;
        [SerializeField, Min(0f)] private float attackBrakeSpeed = 34f;

        [Header("Skills")]
        [SerializeField] private SkillSO[] skills = new SkillSO[0];

        [Header("Effects")]
        [SerializeField] private EffectSO[] effects = new EffectSO[0];

        public int MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float MoveAcceleration => moveAcceleration;
        public float MoveDeceleration => moveDeceleration;
        public float RunStopDeceleration => runStopDeceleration;
        public float JumpPower => jumpPower;
        public float FastFallSpeed => fastFallSpeed;
        public int MaxJumpCount => maxJumpCount;
        public float DashSpeed => dashSpeed;
        public float DashDuration => dashDuration;
        public float DashCooldown => dashCooldown;
        public float AttackMotionDuration => attackMotionDuration;
        public float AttackLungeDuration => attackLungeDuration;
        public float AttackForwardSpeed => attackForwardSpeed;
        public float AttackCarrySpeedMultiplier => attackCarrySpeedMultiplier;
        public float AttackBrakeSpeed => attackBrakeSpeed;
        public SkillSO[] Skills => skills;
        public EffectSO[] Effects => effects;
    }
}
