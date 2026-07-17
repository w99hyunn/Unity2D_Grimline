using System;
using UnityEngine;

namespace Grimline.Gameplay
{
    public enum EntryTeam
    {
        Player,
        Enemy
    }

    public readonly struct CombatHit
    {
        public CombatHit(EntryTeam sourceTeam, int damage, Vector2 point, int direction)
        {
            SourceTeam = sourceTeam;
            Damage = damage;
            Point = point;
            Direction = direction;
        }

        public EntryTeam SourceTeam { get; }
        public int Damage { get; }
        public Vector2 Point { get; }
        public int Direction { get; }
    }

    public abstract class EntryHitInterceptor : MonoBehaviour
    {
        public abstract bool TryInterceptHit(CombatHit hit);
    }

    [DisallowMultipleComponent]
    public class Entry : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private EntryTeam team;

        [Header("Hit Effect")]
        [SerializeField] private GameObject hitEffectPrefab;

        private int maxHealth = 1;
        private int currentHealth;

        public event Action<CombatHit> Damaged;
        public event Action Died;

        public EntryTeam Team => team;
        public int CurrentHealth => currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsAlive => currentHealth > 0;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        public void SetMaxHealth(int value)
        {
            maxHealth = Mathf.Max(1, value);
            currentHealth = maxHealth;
        }

        public void Heal(int amount)
        {
            if (!IsAlive)
                return;

            currentHealth = Mathf.Min(maxHealth, currentHealth + Mathf.Max(0, amount));
        }

        public void TakeHit(CombatHit hit)
        {
            if (!IsAlive)
                return;

            if (TryGetComponent<EntryHitInterceptor>(out var interceptor) && interceptor.TryInterceptHit(hit))
                return;

            currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(0, hit.Damage));
            PlayHitEffect(hit.Point);
            Damaged?.Invoke(hit);

            if (currentHealth <= 0)
                Died?.Invoke();
        }

        private void PlayHitEffect(Vector2 point)
        {
            GameObject instance = Instantiate(hitEffectPrefab, point, Quaternion.identity);
            instance.transform.SetParent(transform, true);

            if (instance.TryGetComponent<AnimatedOneShotEffect>(out var effect))
                effect.Play();
            else if (instance.TryGetComponent<RandomClipOneShotEffect>(out var randomEffect))
                randomEffect.Play();
        }
    }
}
