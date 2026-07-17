using UnityEngine;

namespace Grimline.Gameplay
{
    public class AnimatedOneShotEffect : MonoBehaviour
    {
        private Animator animator;
        private int playbackVersion;

        private void Awake()
        {
            TryGetComponent<Animator>(out animator);
        }

        public void Play()
        {
            playbackVersion++;
            animator.enabled = true;
            animator.Update(0f);
            AnimatorStateInfo start = animator.GetCurrentAnimatorStateInfo(0);
            animator.Play(start.fullPathHash, 0, 0f);
            _ = RunThenDestroyAsync(playbackVersion);
        }

        private async Awaitable RunThenDestroyAsync(int version)
        {
            await Awaitable.NextFrameAsync();

            if (version != playbackVersion)
                return;

            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            float duration = 0f;
            if (info.length > 0f)
            {
                float speed = Mathf.Max(Mathf.Abs(info.speed), 0.0001f) * Mathf.Max(Mathf.Abs(animator.speed), 0.0001f);
                duration = info.length / speed;
            }
            else
            {
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.length > duration)
                        duration = clip.length;
                }

                duration /= Mathf.Max(Mathf.Abs(animator.speed), 0.0001f);
            }

            if (duration > 0f)
                await WaitAsync(duration, version);

            if (version == playbackVersion)
                Destroy(gameObject);
        }

        private async Awaitable WaitAsync(float duration, int version)
        {
            float elapsed = 0f;
            while (elapsed < duration && version == playbackVersion)
            {
                elapsed += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
        }
    }
}
