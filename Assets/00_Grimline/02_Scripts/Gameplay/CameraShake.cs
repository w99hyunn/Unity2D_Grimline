using UnityEngine;

namespace Grimline.Gameplay
{
    public class CameraShake : MonoBehaviour
    {
        [System.Serializable]
        private struct ShakeStep
        {
            public float duration;
            public float strength;
        }

        [SerializeField]
        private ShakeStep[] steps =
        {
            new ShakeStep { duration = 0.045f, strength = 0.28f },
            new ShakeStep { duration = 0.04f,  strength = 0.22f },
            new ShakeStep { duration = 0.035f, strength = 0.17f },
            new ShakeStep { duration = 0.03f,  strength = 0.14f },
            new ShakeStep { duration = 0.08f,  strength = 0.10f }
        };

        private Transform cameraTransform;
        private Vector3 baseLocalPosition;
        private int shakeVersion;

        private void Awake()
        {
            cameraTransform = transform;
            baseLocalPosition = cameraTransform.localPosition;
        }

        private void OnDisable()
        {
            shakeVersion++;
            cameraTransform.localPosition = baseLocalPosition;
        }

        public void Play(int level)
        {
            if (level <= 0)
                return;

            shakeVersion++;
            int clampedLevel = Mathf.Min(level, steps.Length);
            int startIndex = steps.Length - clampedLevel;
            _ = ShakeAsync(shakeVersion, startIndex);
        }

        private async Awaitable ShakeAsync(int version, int startIndex)
        {
            for (int i = startIndex; i < steps.Length && version == shakeVersion; i++)
            {
                await PlayStepAsync(steps[i], version);
            }

            if (version == shakeVersion)
                cameraTransform.localPosition = baseLocalPosition;
        }

        private async Awaitable PlayStepAsync(ShakeStep step, int version)
        {
            float elapsed = 0f;

            while (elapsed < step.duration && version == shakeVersion)
            {
                elapsed += Time.deltaTime;
                Vector2 offset = Random.insideUnitCircle * step.strength;
                cameraTransform.localPosition = baseLocalPosition + new Vector3(offset.x, offset.y, 0f);

                await Awaitable.NextFrameAsync();
            }
        }
    }
}
