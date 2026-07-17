using System.Collections.Generic;
using UnityEngine;

namespace Grimline.Gameplay
{
    public class Hitbox : MonoBehaviour
    {
        private const int PLAYER_LAYER = 6;
        private const int ENEMY_LAYER = 7;

        [SerializeField] private EntryTeam ownerTeam = EntryTeam.Player;
        [SerializeField] private LayerMask targetLayer = -1;
        [SerializeField] private bool hitOncePerTarget = true;
        [SerializeField, Min(0.02f)] private float lifetime = 0.15f;

        private readonly HashSet<Entry> hitTargets = new();
        private Collider2D hitCollider;
        private int damage = 1;
        private int hitDirection = 1;

        private void Awake()
        {
            TryGetComponent<Collider2D>(out hitCollider);
            hitCollider.isTrigger = true;
        }

        private void OnEnable()
        {
            hitTargets.Clear();
            _ = EndLifetimeAsync();
        }

        public void Configure(EntryTeam team, int hitDamage, int direction)
        {
            ownerTeam = team;
            targetLayer = GetOpponentLayer(team);
            damage = Mathf.Max(0, hitDamage);
            hitDirection = direction >= 0 ? 1 : -1;
            hitTargets.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryHit(other);
        }

        private void TryHit(Collider2D other)
        {
            if (!IsTargetLayer(other.gameObject.layer))
                return;

            if (!other.TryGetComponent<Entry>(out var target))
                return;

            if (target.Team == ownerTeam || !target.IsAlive)
                return;

            if (hitOncePerTarget && hitTargets.Contains(target))
                return;

            hitTargets.Add(target);
            Vector2 hitPoint = other.ClosestPoint(transform.position);
            target.TakeHit(new CombatHit(ownerTeam, damage, hitPoint, hitDirection));
        }

        private bool IsTargetLayer(int layer)
        {
            return (targetLayer.value & (1 << layer)) != 0;
        }

        private static LayerMask GetOpponentLayer(EntryTeam team)
        {
            return team == EntryTeam.Player ? 1 << ENEMY_LAYER : 1 << PLAYER_LAYER;
        }

        private async Awaitable EndLifetimeAsync()
        {
            float elapsed = 0f;

            while (elapsed < lifetime)
            {
                elapsed += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }

            hitCollider.enabled = false;

            if (!TryGetComponent<AnimatedOneShotEffect>(out _))
                Destroy(gameObject);
        }
    }
}
