using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Grimline.Gameplay
{
    public class PlayerCharacterAnimator : MonoBehaviour
    {
        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int DeathHash = Animator.StringToHash("Death");

        [Header("Damage vignette")]
        [SerializeField] private Volume vignetteVolume;
        [SerializeField] private Color damageVignetteColor = Color.red;
        [SerializeField] private Color parryVignetteColor;

        private PlayerCharacter player;
        private Entry entry;
        private PlayerParryController parry;
        private PlayerSlowMotionController slowMotion;
        private Animator animator;
        private Vignette damageVignette;
        private ColorAdjustments slowMotionColorAdjustments;
        private CancellationTokenSource vignettePulseCancellation;

        private void Awake()
        {
            TryGetComponent<PlayerCharacter>(out player);
            TryGetComponent<Animator>(out animator);
            TryGetComponent<PlayerParryController>(out parry);
            TryGetComponent<PlayerSlowMotionController>(out slowMotion);
        }

        private void Start()
        {
            entry = player.Entry;
            entry.Damaged += HandleDamaged;
            entry.Died += HandleDied;
            parry.Parried += HandleParried;
            slowMotion.Started += HandleSlowMotionStarted;
            slowMotion.Stopped += HandleSlowMotionStopped;

            VolumeProfile profile = vignetteVolume.profile;
            profile.TryGet(out damageVignette);
            profile.TryGet(out slowMotionColorAdjustments);
            damageVignette.color.overrideState = true;
            damageVignette.color.value = damageVignetteColor;
            damageVignette.intensity.overrideState = true;
            damageVignette.intensity.value = 0f;
            slowMotionColorAdjustments.active = false;
        }

        private void OnDestroy()
        {
            entry.Damaged -= HandleDamaged;
            entry.Died -= HandleDied;
            parry.Parried -= HandleParried;
            slowMotion.Started -= HandleSlowMotionStarted;
            slowMotion.Stopped -= HandleSlowMotionStopped;
            CancelVignettePulse();
        }

        private void Update()
        {
            animator.SetFloat(MoveSpeedHash, Mathf.Abs(player.MoveInput));
            animator.SetFloat(VerticalVelocityHash, player.VerticalVelocity);
            animator.SetBool(IsGroundedHash, player.IsGrounded);
        }

        private void HandleDamaged(CombatHit hit)
        {
            animator.SetTrigger(HitHash);
            PulseDamageVignette(damageVignetteColor);
        }

        private void HandleParried()
        {
            PulseDamageVignette(parryVignetteColor);
        }

        private void HandleSlowMotionStarted()
        {
            slowMotionColorAdjustments.active = true;
        }

        private void HandleSlowMotionStopped()
        {
            slowMotionColorAdjustments.active = false;
        }

        private void PulseDamageVignette(Color color)
        {
            CancelVignettePulse();
            vignettePulseCancellation = new CancellationTokenSource();
            _ = PlayVignettePulseAsync(color, vignettePulseCancellation);
        }

        private async Awaitable PlayVignettePulseAsync(Color color, CancellationTokenSource cancellation)
        {
            CancellationToken token = cancellation.Token;
            damageVignette.color.value = color;
            damageVignette.intensity.value = 0.5f;

            float displayIntensity = 0.5f;
            float intensityVelocity = 0f;

            try
            {
                while (displayIntensity > 0.001f)
                {
                    token.ThrowIfCancellationRequested();
                    displayIntensity = Mathf.SmoothDamp(displayIntensity, 0f, ref intensityVelocity, 1f);
                    damageVignette.intensity.value = displayIntensity;
                    await Awaitable.NextFrameAsync(token);
                }

                damageVignette.intensity.value = 0f;
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (vignettePulseCancellation == cancellation)
                    vignettePulseCancellation = null;

                cancellation.Dispose();
            }
        }

        private void CancelVignettePulse()
        {
            if (vignettePulseCancellation != null)
                vignettePulseCancellation.Cancel();
        }

        private void HandleDied()
        {
            animator.ResetTrigger(HitHash);
            animator.SetTrigger(DeathHash);
        }
    }
}
