using System;
using UnityEngine;

namespace Grimline.Gameplay
{
    public enum PlayerSkillInput
    {
        Attack1,
        Attack2
    }

    [Flags]
    public enum PlayerSkillContext
    {
        None = 0,
        Grounded = 1 << 0,
        Airborne = 1 << 1,
        FastFalling = 1 << 2,
        DownHeld = 1 << 3,
        UpHeld = 1 << 4,
        LeftHeld = 1 << 5,
        RightHeld = 1 << 6
    }

    [CreateAssetMenu(menuName = "Grimline/Gameplay/Player Skill", fileName = "PlayerSkill")]
    public class SkillSO : ScriptableObject
    {
        [Header("Input")]
        [SerializeField] private PlayerSkillInput inputAction = PlayerSkillInput.Attack1;
        [SerializeField] private bool canStartFromIdle = true;
        [SerializeField] private SkillSO[] chainFromSkills = Array.Empty<SkillSO>();
        [SerializeField] private PlayerSkillContext requiredContext;

        [Header("Animation")]
        [SerializeField] private string animationTriggerName = "Attack1";
        [SerializeField] private string animationStateName = "Base Layer.Attack1";
        [SerializeField, Range(0f, 1f)] private float chainStartTime = 0.75f;
        [SerializeField] private bool useAttackMovement = true;

        [Header("Cost")]
        [SerializeField] private float cooldownSeconds = 1f;
        [SerializeField] private bool showInCooldownUI;
        [SerializeField, Min(0)] private int cooldownDisplayOrder;

        [Header("Combat")]
        [SerializeField, Min(0)] private int damage = 1;

        [Header("Effect")]
        [SerializeField] private PlayerEffectSpec effect;

        private int animationTriggerHash;
        private int animationStateHash;
        public int AnimationStateHash => animationStateHash;
        public float ChainStartTime => chainStartTime;
        public float CooldownSeconds => cooldownSeconds;
        public bool ShowInCooldownUI => showInCooldownUI;
        public int CooldownDisplayOrder => cooldownDisplayOrder;

        private void OnEnable()
        {
            RefreshAnimationHashes();
        }

        public bool IsTriggeredBy(PlayerSkillInput input, PlayerCharacter player)
        {
            return inputAction == input
                && HasRequiredContext(player);
        }

        public bool CanStartFromIdle(PlayerCharacter player)
        {
            return canStartFromIdle && HasRequiredContext(player);
        }

        public bool CanChainFrom(SkillSO activeSkill, PlayerCharacter player)
        {
            if (!HasRequiredContext(player))
                return false;

            for (int i = 0; i < chainFromSkills.Length; i++)
            {
                if (chainFromSkills[i] == activeSkill)
                    return true;
            }

            return false;
        }

        public void Execute(PlayerCharacter player, Animator animator)
        {
            animator.SetTrigger(animationTriggerHash);

            if (useAttackMovement)
                player.StartAttackMovement();
        }

        public void PlayHit(PlayerCharacter player, PlayerEffectController effects)
        {
            effects.Play(effect, player.FacingDirection, EntryTeam.Player, damage);
        }

        private void RefreshAnimationHashes()
        {
            animationTriggerHash = Animator.StringToHash(animationTriggerName);
            animationStateHash = Animator.StringToHash(animationStateName);
        }

        private bool HasRequiredContext(PlayerCharacter player)
        {
            PlayerSkillContext currentContext = PlayerSkillContext.None;

            if (player.IsGrounded)
                currentContext |= PlayerSkillContext.Grounded;

            if (!player.IsGrounded)
                currentContext |= PlayerSkillContext.Airborne;

            if (player.IsFastFalling)
                currentContext |= PlayerSkillContext.FastFalling;

            if (player.IsHoldingDown)
                currentContext |= PlayerSkillContext.DownHeld;

            if (player.IsHoldingUp)
                currentContext |= PlayerSkillContext.UpHeld;

            if (player.IsHoldingLeft)
                currentContext |= PlayerSkillContext.LeftHeld;

            if (player.IsHoldingRight)
                currentContext |= PlayerSkillContext.RightHeld;

            return (currentContext & requiredContext) == requiredContext;
        }
    }
}
