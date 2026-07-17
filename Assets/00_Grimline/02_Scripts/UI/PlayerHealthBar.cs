using Grimline.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Grimline.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private Sprite[] healthSprites;

        private Image image;
        private Entry entry;

        private void Awake()
        {
            TryGetComponent<Image>(out image);
        }

        private void Start()
        {
            entry = GameManager.Instance.Player.Entry;
            entry.Damaged += HandleHealthChanged;
            entry.Died += HandleDied;
            UpdateSprite();
        }

        private void OnDestroy()
        {
            entry.Damaged -= HandleHealthChanged;
            entry.Died -= HandleDied;
        }

        private void HandleHealthChanged(CombatHit hit)
        {
            UpdateSprite();
        }

        private void HandleDied()
        {
            UpdateSprite();
        }

        private void UpdateSprite()
        {
            float healthRatio = (float)entry.CurrentHealth / entry.MaxHealth;
            int spriteIndex = Mathf.Clamp(Mathf.FloorToInt((1f - healthRatio) * healthSprites.Length), 0, healthSprites.Length - 1);
            image.sprite = healthSprites[spriteIndex];
        }
    }
}
