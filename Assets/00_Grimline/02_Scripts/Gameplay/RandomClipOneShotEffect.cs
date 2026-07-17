using System;
using UnityEngine;

namespace Grimline.Gameplay
{
    public class RandomClipOneShotEffect : MonoBehaviour
    {
        [Serializable]
        private struct SpriteSequence
        {
            public Sprite[] frames;
            public float frameRate;
        }

        [SerializeField] private SpriteSequence[] sequences = new SpriteSequence[0];

        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            TryGetComponent<SpriteRenderer>(out spriteRenderer);
        }

        public void Play()
        {
            SpriteSequence sequence = sequences[UnityEngine.Random.Range(0, sequences.Length)];
            _ = PlayThenDestroyAsync(sequence);
        }

        private async Awaitable PlayThenDestroyAsync(SpriteSequence sequence)
        {
            float frameDuration = 1f / Mathf.Max(sequence.frameRate, 0.01f);

            for (int i = 0; i < sequence.frames.Length; i++)
            {
                spriteRenderer.sprite = sequence.frames[i];
                await WaitFrameAsync(frameDuration);
            }

            Destroy(gameObject);
        }

        private static async Awaitable WaitFrameAsync(float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
    }
}
