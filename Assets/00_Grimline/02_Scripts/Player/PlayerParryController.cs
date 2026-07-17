using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimline.Gameplay
{
    public class PlayerParryController : EntryHitInterceptor
    {
        [SerializeField] private PlayerEffectSpec parryEffect;
        [SerializeField, Min(0)] private int damage = 1;
        [SerializeField, Min(0f)] private float parryRecoverySeconds = 0.15f;

        private Entry entry;
        private PlayerEffectController effects;
        private PlayerSlowMotionController slowMotion;
        private float parryInputExpiresAt;
        private float nextParryTime;

        public event Action Parried;

        private void Awake()
        {
            TryGetComponent<Entry>(out entry);
            TryGetComponent<PlayerEffectController>(out effects);
            TryGetComponent<PlayerSlowMotionController>(out slowMotion);
        }

        private void OnParry(InputValue value)
        {
            if (!value.isPressed)
                return;

            slowMotion.ReleaseForAction();
            parryInputExpiresAt = Time.time + 0.12f;
        }

        public override bool TryInterceptHit(CombatHit hit)
        {
            if (hit.SourceTeam != EntryTeam.Enemy || !entry.IsAlive)
                return false;

            if (Time.time < nextParryTime || Time.time > parryInputExpiresAt)
                return false;

            int sourceDirection = hit.Direction >= 0 ? -1 : 1;
            effects.PlayAt(parryEffect, hit.Point, sourceDirection, EntryTeam.Player, damage);
            parryInputExpiresAt = 0f;
            nextParryTime = Time.time + parryRecoverySeconds;
            Parried?.Invoke();
            return true;
        }
    }
}
