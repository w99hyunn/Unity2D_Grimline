using Grimline.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Grimline.UI
{
    public class PlayerSlowMotionBar : MonoBehaviour
    {
        [SerializeField] private Sprite[] slowMotionSprites;

        private Image image;
        private PlayerSlowMotionController slowMotion;

        private void Awake()
        {
            TryGetComponent<Image>(out image);
        }

        private void Start()
        {
            slowMotion = GameManager.Instance.Player.SlowMotionController;
            slowMotion.ResourceChanged += HandleResourceChanged;
            UpdateSprite(slowMotion.ResourceRatio);
        }

        private void OnDestroy()
        {
            slowMotion.ResourceChanged -= HandleResourceChanged;
        }

        private void HandleResourceChanged(float resourceRatio)
        {
            UpdateSprite(resourceRatio);
        }

        private void UpdateSprite(float resourceRatio)
        {
            int spriteIndex = Mathf.Clamp(Mathf.FloorToInt((1f - resourceRatio) * slowMotionSprites.Length), 0, slowMotionSprites.Length - 1);
            image.sprite = slowMotionSprites[spriteIndex];
        }
    }
}
