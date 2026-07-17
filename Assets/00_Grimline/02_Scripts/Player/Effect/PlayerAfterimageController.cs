using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Pool;

namespace Grimline.Gameplay
{
    public class PlayerAfterimageController : MonoBehaviour
    {
        [Header("공격시")]
        [SerializeField] private Color startColor = new(0.6f, 0.85f, 1f, 0.55f);
        [SerializeField] private Color endColor = new(0.6f, 0.85f, 1f, 0f);

        [Header("그 외")]
        [SerializeField] private Color movementStartColor = new(1f, 0.92f, 0.45f, 0.22f);
        [SerializeField] private Color movementEndColor = new(1f, 0.92f, 0.45f, 0f);

        [SerializeField] private int sortingOrderOffset = -1;

        [Header("스폰간격/지속시간")]
        [SerializeField, Min(0.01f)] private float spawnInterval = 0.045f;
        [SerializeField, Min(0.01f)] private float lifetime = 0.18f;

        private PlayerCharacter player;
        private SpriteRenderer sourceRenderer;
        private ObjectPool<SpriteRenderer> afterimagePool;
        private CancellationTokenSource fadeCancellation;
        private float spawnTimer;

        private void Awake()
        {
            TryGetComponent<PlayerCharacter>(out player);
            TryGetComponent<SpriteRenderer>(out sourceRenderer);
            fadeCancellation = new CancellationTokenSource();
            afterimagePool = new ObjectPool<SpriteRenderer>(
                CreateAfterimage,
                OnGetAfterimage,
                OnReleaseAfterimage,
                OnDestroyAfterimage,
                false,
                8,
                24);
        }

        private void OnDestroy()
        {
            fadeCancellation.Cancel();
            afterimagePool.Clear();
            fadeCancellation.Dispose();
        }

        private void LateUpdate()
        {
            if (!ShouldSpawn())
            {
                spawnTimer = 0f;
                return;
            }

            spawnTimer -= Time.deltaTime;

            if (spawnTimer > 0f)
                return;

            spawnTimer = spawnInterval;
            SpawnAfterimage();
        }

        private bool ShouldSpawn()
        {
            return player.IsAttackMotionActive || player.IsAfterimageMovementActive;
        }

        private void SpawnAfterimage()
        {
            SpriteRenderer renderer = afterimagePool.Get();
            GameObject afterimage = renderer.gameObject;
            afterimage.layer = gameObject.layer;
            afterimage.transform.SetPositionAndRotation(transform.position, transform.rotation);
            afterimage.transform.localScale = transform.lossyScale;

            renderer.sprite = sourceRenderer.sprite;
            renderer.sharedMaterial = sourceRenderer.sharedMaterial;
            renderer.flipX = sourceRenderer.flipX;
            renderer.flipY = sourceRenderer.flipY;
            renderer.drawMode = sourceRenderer.drawMode;
            renderer.size = sourceRenderer.size;
            renderer.maskInteraction = sourceRenderer.maskInteraction;
            renderer.sortingLayerID = sourceRenderer.sortingLayerID;
            renderer.sortingOrder = sourceRenderer.sortingOrder + sortingOrderOffset;

            Color fadeStart;
            Color fadeEnd;
            if (player.IsAttackMotionActive)
            {
                fadeStart = startColor;
                fadeEnd = endColor;
            }
            else
            {
                fadeStart = movementStartColor;
                fadeEnd = movementEndColor;
            }

            renderer.color = fadeStart;

            _ = FadeAndReleaseAsync(renderer, fadeStart, fadeEnd, fadeCancellation.Token);
        }

        private SpriteRenderer CreateAfterimage()
        {
            GameObject afterimage = new("Player Afterimage");
            afterimage.SetActive(false);
            return afterimage.AddComponent<SpriteRenderer>();
        }

        private void OnGetAfterimage(SpriteRenderer renderer)
        {
            renderer.gameObject.SetActive(true);
        }

        private void OnReleaseAfterimage(SpriteRenderer renderer)
        {
            renderer.gameObject.SetActive(false);
        }

        private void OnDestroyAfterimage(SpriteRenderer renderer)
        {
            if (!renderer)
                return;

            Destroy(renderer.gameObject);
        }

        private async Awaitable FadeAndReleaseAsync(SpriteRenderer renderer, Color fadeStart, Color fadeEnd, CancellationToken token)
        {
            float elapsed = 0f;

            try
            {
                while (elapsed < lifetime)
                {
                    token.ThrowIfCancellationRequested();

                    if (!renderer)
                        return;

                    elapsed += Time.deltaTime;
                    renderer.color = Color.Lerp(fadeStart, fadeEnd, elapsed / lifetime);
                    await Awaitable.NextFrameAsync(token);
                }

                if (renderer)
                    afterimagePool.Release(renderer);
            }
            catch (OperationCanceledException)
            {
                if (renderer)
                    Destroy(renderer.gameObject);
            }
        }
    }
}
