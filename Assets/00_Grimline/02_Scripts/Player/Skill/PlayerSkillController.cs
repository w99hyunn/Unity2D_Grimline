using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimline.Gameplay
{
    public class PlayerSkillController : MonoBehaviour
    {
        public event Action<int> SkillCooldownCompleted;

        private SkillSO[] skills;
        private PlayerCharacter player;
        private PlayerEffectController effects;
        private Entry entry;
        private Animator animator;
        private PlayerSlowMotionController slowMotion;
        private float[] skillReadyTimes;
        private bool[] cooldownPendingFlags;
        private int currentSkillIndex = -1;
        private int currentSkillStartedFrame = -1;
        private bool hasQueuedSkill;
        private int queuedSkillIndex = -1;

        private void Awake()
        {
            TryGetComponent<PlayerCharacter>(out player);
            TryGetComponent<PlayerEffectController>(out effects);
            TryGetComponent<Entry>(out entry);
            TryGetComponent<Animator>(out animator);
            TryGetComponent<PlayerSlowMotionController>(out slowMotion);

            skills = player.Skills;
            skillReadyTimes = new float[skills.Length];
            cooldownPendingFlags = new bool[skills.Length];
        }

        private void Update()
        {
            UpdateCooldownCompletion(Time.time);

            if (!entry.IsAlive)
                return;

            ProcessQueuedShortcut();
        }

        private void OnAttack1(InputValue value)
        {
            if (!value.isPressed)
                return;

            slowMotion.ReleaseForAction();
            ProcessShortcutInput(PlayerSkillInput.Attack1);
        }

        private void OnAttack2(InputValue value)
        {
            if (!value.isPressed)
                return;

            slowMotion.ReleaseForAction();
            ProcessShortcutInput(PlayerSkillInput.Attack2);
        }

        private void ProcessShortcutInput(PlayerSkillInput input)
        {
            if (!entry.IsAlive)
                return;

            for (int i = 0; i < skills.Length; i++)
            {
                if (skills[i].IsTriggeredBy(input, player))
                {
                    if (TryStartSkill(i))
                        return;

                    if (CanQueueSkill(i))
                    {
                        queuedSkillIndex = i;
                        hasQueuedSkill = true;
                        return;
                    }
                }
            }

            ProcessQueuedShortcut();
        }

        public bool TryGetCooldownDisplaySkillIndex(int displayIndex, out int skillIndex)
        {
            for (int i = 0; i < skills.Length; i++)
            {
                if (skills[i].ShowInCooldownUI && skills[i].CooldownDisplayOrder == displayIndex)
                {
                    skillIndex = i;
                    return true;
                }
            }

            skillIndex = -1;
            return false;
        }

        public float GetCooldownRemainingRatio(int skillIndex)
        {
            SkillSO skill = skills[skillIndex];
            if (skill.CooldownSeconds <= 0f)
                return 0f;

            float remaining = Mathf.Max(0f, skillReadyTimes[skillIndex] - Time.time);
            return remaining / skill.CooldownSeconds;
        }

        private void ProcessQueuedShortcut()
        {
            if (!hasQueuedSkill)
                return;

            if (TryStartSkill(queuedSkillIndex))
            {
                hasQueuedSkill = false;
                queuedSkillIndex = -1;
                return;
            }

            if (!TryGetActiveSkillIndex(out _))
            {
                hasQueuedSkill = false;
                queuedSkillIndex = -1;
            }
        }

        private bool TryStartSkill(int requestedSkillIndex)
        {
            float now = Time.time;
            if (!TrySelectSkill(requestedSkillIndex, now))
                return false;

            StartSkill(requestedSkillIndex, now);
            return true;
        }

        private bool TrySelectSkill(int requestedSkillIndex, float now)
        {
            SkillSO requestedSkill = skills[requestedSkillIndex];

            if (now < skillReadyTimes[requestedSkillIndex])
                return false;

            if (TryGetActiveSkillIndex(out int activeSkillIndex))
            {
                if (!IsInChainWindow(activeSkillIndex))
                    return false;

                return requestedSkill.CanChainFrom(skills[activeSkillIndex], player);
            }

            return requestedSkill.CanStartFromIdle(player);
        }

        private bool CanQueueSkill(int requestedSkillIndex)
        {
            if (!TryGetActiveSkillIndex(out int activeSkillIndex))
                return false;

            return skills[requestedSkillIndex].CanChainFrom(skills[activeSkillIndex], player);
        }

        private bool TryGetActiveSkillIndex(out int skillIndex)
        {
            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
            bool isInTransition = animator.IsInTransition(0);
            AnimatorStateInfo nextState = isInTransition
                ? animator.GetNextAnimatorStateInfo(0)
                : default;

            if (currentSkillIndex >= 0 && Time.frameCount == currentSkillStartedFrame)
            {
                skillIndex = currentSkillIndex;
                return true;
            }

            if (currentSkillIndex >= 0
                && IsSkillStateActive(currentSkillIndex, currentState, isInTransition, nextState))
            {
                skillIndex = currentSkillIndex;
                return true;
            }

            for (int i = 0; i < skills.Length; i++)
            {
                if (IsSkillStateActive(i, currentState, isInTransition, nextState))
                {
                    skillIndex = i;
                    return true;
                }
            }

            skillIndex = -1;
            return false;
        }

        private bool IsSkillStateActive(
            int skillIndex,
            AnimatorStateInfo currentState,
            bool isInTransition,
            AnimatorStateInfo nextState)
        {
            if (currentState.fullPathHash == skills[skillIndex].AnimationStateHash)
                return true;

            return isInTransition && nextState.fullPathHash == skills[skillIndex].AnimationStateHash;
        }

        private bool IsInChainWindow(int skillIndex)
        {
            AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
            return currentState.fullPathHash == skills[skillIndex].AnimationStateHash
                && currentState.normalizedTime >= skills[skillIndex].ChainStartTime;
        }

        private void StartSkill(int skillIndex, float now)
        {
            SkillSO skill = skills[skillIndex];
            skill.Execute(player, animator);
            skillReadyTimes[skillIndex] = now + skill.CooldownSeconds;
            cooldownPendingFlags[skillIndex] = skill.CooldownSeconds > 0f;
            currentSkillIndex = skillIndex;
            currentSkillStartedFrame = Time.frameCount;
        }

        public void AnimationHit()
        {
            if (currentSkillIndex < 0 || !entry.IsAlive)
                return;

            skills[currentSkillIndex].PlayHit(player, effects);
        }

        private void UpdateCooldownCompletion(float now)
        {
            for (int i = 0; i < skills.Length; i++)
            {
                if (!cooldownPendingFlags[i] || now < skillReadyTimes[i])
                    continue;

                cooldownPendingFlags[i] = false;
                SkillCooldownCompleted?.Invoke(i);
            }
        }
    }
}
