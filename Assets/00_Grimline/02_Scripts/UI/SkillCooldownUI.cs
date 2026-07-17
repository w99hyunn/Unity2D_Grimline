using Grimline.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Grimline.UI
{
    public class SkillCooldownUI : MonoBehaviour
    {
        [SerializeField] private float readyFrameSeconds = 0.08f;
        [SerializeField] private RuntimeSkillSlot[] skillSlots;

        private PlayerSkillController skillController;

        private void Awake()
        {
            for (int i = 0; i < skillSlots.Length; i++)
            {
                skillSlots[i].SetDisplayIndex(i);
                skillSlots[i].ResetVisual();
            }
        }

        private void Start()
        {
            skillController = GameManager.Instance.Player.SkillController;
            skillController.SkillCooldownCompleted += HandleSkillCooldownCompleted;
            RefreshAllSlots();
        }

        private void OnDisable()
        {
            skillController.SkillCooldownCompleted -= HandleSkillCooldownCompleted;
        }

        private void Update()
        {
            RefreshAllSlots();
        }

        private void RefreshAllSlots()
        {
            for (int i = 0; i < skillSlots.Length; i++)
                RefreshSlot(skillSlots[i]);
        }

        private void RefreshSlot(RuntimeSkillSlot slot)
        {
            if (!skillController.TryGetCooldownDisplaySkillIndex(slot.DisplayIndex, out int skillIndex))
            {
                slot.CooldownOverlay.fillAmount = 0f;
                slot.BorderImage.sprite = slot.IdleBorderSprite;
                return;
            }

            float remainingRatio = skillController.GetCooldownRemainingRatio(skillIndex);
            slot.CooldownOverlay.fillAmount = remainingRatio;

            if (remainingRatio > 0f)
            {
                if (!slot.IsCoolingDown)
                    slot.AnimationVersion++;

                slot.IsCoolingDown = true;
                slot.BorderImage.sprite = slot.IdleBorderSprite;
                return;
            }

            slot.IsCoolingDown = false;
        }

        private void HandleSkillCooldownCompleted(int skillIndex)
        {
            for (int i = 0; i < skillSlots.Length; i++)
            {
                if (!skillController.TryGetCooldownDisplaySkillIndex(skillSlots[i].DisplayIndex, out int displaySkillIndex)
                    || displaySkillIndex != skillIndex)
                    continue;

                skillSlots[i].AnimationVersion++;
                _ = PlayReadyAnimationAsync(skillSlots[i], skillSlots[i].AnimationVersion);
                return;
            }
        }

        private async Awaitable PlayReadyAnimationAsync(RuntimeSkillSlot slot, int animationVersion)
        {
            for (int i = 0; i < slot.ReadyCycleSprites.Length; i++)
            {
                if (slot.AnimationVersion != animationVersion)
                    return;

                slot.BorderImage.sprite = slot.ReadyCycleSprites[i];
                await Awaitable.WaitForSecondsAsync(readyFrameSeconds);
            }

            if (slot.AnimationVersion == animationVersion)
                slot.BorderImage.sprite = slot.IdleBorderSprite;
        }

        [System.Serializable]
        private sealed class RuntimeSkillSlot
        {
            [SerializeField] private Sprite idleBorderSprite;
            [SerializeField] private Sprite[] readyCycleSprites;
            [SerializeField] private Image borderImage;
            [SerializeField] private Image cooldownOverlay;

            private int displayIndex;

            public int DisplayIndex => displayIndex;
            public Sprite IdleBorderSprite => idleBorderSprite;
            public Sprite[] ReadyCycleSprites => readyCycleSprites;
            public Image BorderImage => borderImage;
            public Image CooldownOverlay => cooldownOverlay;
            public int AnimationVersion { get; set; }
            public bool IsCoolingDown { get; set; }

            public void SetDisplayIndex(int value)
            {
                displayIndex = value;
            }

            public void ResetVisual()
            {
                borderImage.sprite = idleBorderSprite;
                cooldownOverlay.fillAmount = 0f;
            }
        }
    }
}
