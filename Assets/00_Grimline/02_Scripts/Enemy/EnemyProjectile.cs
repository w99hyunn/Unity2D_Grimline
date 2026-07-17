using UnityEngine;

namespace Grimline.Gameplay
{
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private AudioClip flyingSoundClip;

        private const string MOVING_STATE_NAME = "Moving";
        private const string EXPLODE_STATE_NAME = "Explode";

        private Animator animator;
        private Collider2D hitCollider;
        private AudioSource flyingAudioSource;
        private LayerMask targetLayer;
        private EntryTeam ownerTeam;
        private int damage;
        private int direction = 1;
        private float speed;
        private bool exploding;
        private int playbackVersion;

        private void Awake()
        {
            TryGetComponent<Animator>(out animator);
            TryGetComponent<Collider2D>(out hitCollider);
            TryGetComponent<AudioSource>(out flyingAudioSource);
            hitCollider.isTrigger = true;
        }

        private void Update()
        {
            if (exploding)
                return;

            transform.position += new Vector3(direction * speed * Time.deltaTime, 0f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryHit(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryHit(other);
        }

        public void Init(EntryTeam team, int hitDamage, int facingDirection, float projectileSpeed, float lifetime)
        {
            ownerTeam = team;
            targetLayer = GetOpponentLayer(team);
            damage = Mathf.Max(0, hitDamage);
            direction = facingDirection >= 0 ? 1 : -1;
            speed = projectileSpeed;
            exploding = false;
            hitCollider.enabled = true;
            flyingAudioSource.clip = flyingSoundClip;
            flyingAudioSource.Play();
            animator.Play(MOVING_STATE_NAME, 0, 0f);
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x) * direction,
                transform.localScale.y,
                transform.localScale.z);
            _ = EndLifetimeAsync(lifetime, ++playbackVersion);
        }

        private void TryHit(Collider2D other)
        {
            if (exploding)
                return;

            if (!IsTargetLayer(other.gameObject.layer))
                return;

            if (!other.TryGetComponent<Entry>(out var target))
                return;

            if (target.Team == ownerTeam || !target.IsAlive)
                return;

            Vector2 hitPoint = other.ClosestPoint(transform.position);
            target.TakeHit(new CombatHit(ownerTeam, damage, hitPoint, direction));
            _ = ExplodeAsync(++playbackVersion);
        }

        private bool IsTargetLayer(int layer)
        {
            return (targetLayer.value & (1 << layer)) != 0;
        }

        private static LayerMask GetOpponentLayer(EntryTeam team)
        {
            return team == EntryTeam.Player ? 1 << 7 : 1 << 6;
        }

        private async Awaitable EndLifetimeAsync(float lifetime, int version)
        {
            float elapsed = 0f;

            while (elapsed < lifetime && version == playbackVersion)
            {
                elapsed += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }

            if (version == playbackVersion)
                _ = ExplodeAsync(++playbackVersion);
        }

        private async Awaitable ExplodeAsync(int version)
        {
            exploding = true;
            hitCollider.enabled = false;
            flyingAudioSource.Stop();
            animator.Play(EXPLODE_STATE_NAME, 0, 0f);
            animator.Update(0f);
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            await WaitAsync(info.length, version);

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
