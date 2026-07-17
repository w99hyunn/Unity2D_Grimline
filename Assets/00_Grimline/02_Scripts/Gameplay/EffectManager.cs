using UnityEngine;

namespace Grimline.Gameplay
{
    public class EffectManager : MonoBehaviour
    {
        [SerializeField] private CameraShake cameraShake;
        public static EffectManager Instance { get; private set; }

        private AudioSource audioSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            TryGetComponent<AudioSource>(out audioSource);
        }

        public void PlayOneShot(
            PlayerEffectSpec effect,
            Transform spawnPoint,
            SpriteRenderer sortingSource,
            int facingDirection)
        {
            GameObject effectInstance = SpawnEffect(effect, sortingSource);
            int visualDirection = effect.UseFacingDirection ? facingDirection : 1;
            ApplySpriteSpawnTransform(effectInstance, spawnPoint, visualDirection);
            RunOneShotEffect(effectInstance);
        }

        public void PlayOneShot(
            PlayerEffectSpec effect,
            Transform spawnPoint,
            SpriteRenderer sortingSource,
            int facingDirection,
            EntryTeam ownerTeam,
            int damage)
        {
            GameObject effectInstance = SpawnEffect(effect, sortingSource);
            int visualDirection = effect.UseFacingDirection ? facingDirection : 1;
            ApplySpriteSpawnTransform(effectInstance, spawnPoint, visualDirection);

            if (effectInstance.TryGetComponent<Hitbox>(out var hitbox))
                hitbox.Configure(ownerTeam, damage, facingDirection);

            RunOneShotEffect(effectInstance);
        }

        public void PlayOneShot(
            PlayerEffectSpec effect,
            Vector3 position,
            Vector3 scaleMultiplier,
            SpriteRenderer sortingSource)
        {
            GameObject effectInstance = SpawnEffect(effect, sortingSource);
            effectInstance.transform.SetPositionAndRotation(position, Quaternion.identity);
            effectInstance.transform.localScale = Vector3.Scale(effectInstance.transform.localScale, scaleMultiplier);
            RunOneShotEffect(effectInstance);
        }

        public void PlayOneShot(
            PlayerEffectSpec effect,
            Vector3 position,
            Vector3 scaleMultiplier,
            SpriteRenderer sortingSource,
            int facingDirection,
            EntryTeam ownerTeam,
            int damage)
        {
            GameObject effectInstance = SpawnEffect(effect, sortingSource);
            int visualDirection = effect.UseFacingDirection ? facingDirection : 1;
            ApplyPositionSpawnTransform(effectInstance, position, scaleMultiplier, visualDirection);

            if (effectInstance.TryGetComponent<Hitbox>(out var hitbox))
                hitbox.Configure(ownerTeam, damage, facingDirection);

            RunOneShotEffect(effectInstance);
        }

        private GameObject SpawnEffect(
            PlayerEffectSpec effect,
            SpriteRenderer sortingSource)
        {
            cameraShake.Play(effect.CameraShakeStepCount);
            PlaySound(effect);

            GameObject effectInstance = Instantiate(effect.Prefab);
            ApplySorting(effectInstance, sortingSource, effect.SortingOrderOffset);
            return effectInstance;
        }

        private void PlaySound(PlayerEffectSpec effect)
        {
            if (effect.SoundClip == null)
                return;

            audioSource.PlayOneShot(effect.SoundClip);
        }

        private static void ApplySorting(
            GameObject effectInstance,
            SpriteRenderer sortingSource,
            int sortingOrderOffset)
        {
            effectInstance.TryGetComponent<SpriteRenderer>(out var effectRenderer);
            effectRenderer.sortingLayerID = sortingSource.sortingLayerID;
            effectRenderer.sortingOrder = sortingSource.sortingOrder + sortingOrderOffset;
        }

        private static void ApplySpriteSpawnTransform(GameObject effectInstance, Transform spawnPoint, int facingDirection)
        {
            Vector3 spawnPosition = spawnPoint.position;
            effectInstance.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);
            Vector3 scale = Vector3.Scale(effectInstance.transform.localScale, spawnPoint.localScale);
            effectInstance.transform.localScale = new Vector3(
                scale.x * facingDirection,
                scale.y,
                scale.z);
            effectInstance.transform.position = spawnPosition;
        }

        private static void ApplyPositionSpawnTransform(
            GameObject effectInstance,
            Vector3 position,
            Vector3 scaleMultiplier,
            int facingDirection)
        {
            effectInstance.transform.SetPositionAndRotation(position, Quaternion.identity);
            Vector3 scale = Vector3.Scale(effectInstance.transform.localScale, scaleMultiplier);
            effectInstance.transform.localScale = new Vector3(
                scale.x * facingDirection,
                scale.y,
                scale.z);
        }

        private static void RunOneShotEffect(GameObject effectInstance)
        {
            if (effectInstance.TryGetComponent<AnimatedOneShotEffect>(out var playback))
                playback.Play();
            else if (effectInstance.TryGetComponent<Hitbox>(out _))
                return;
            else
                Destroy(effectInstance);
        }
    }
}
