using TMPro;
using UnityEngine;

namespace Grimline.Utils
{
    public static class Utils
    {
        private const float TYPEWRITER_CHARACTER_SECONDS = 0.07f;

        public static void CanvasOpen(CanvasGroup canvasGroup, bool isFade = true, float duration = 0.5f)
        {
            _ = CanvasOpenAsync(canvasGroup, isFade, duration);
        }

        public static async Awaitable CanvasOpenAsync(CanvasGroup canvasGroup, bool isFade, float duration)
        {
            if (!isFade)
            {
                canvasGroup.alpha = 1f;
                return;
            }

            canvasGroup.alpha = 0f;

            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, t / duration);
                await Awaitable.NextFrameAsync();
            }

            canvasGroup.alpha = 1f;
        }

        public static void CanvasClose(CanvasGroup canvasGroup, bool isFade = true, float duration = 0.5f)
        {
            _ = CanvasCloseAsync(canvasGroup, isFade, duration);
        }

        public static async Awaitable CanvasCloseAsync(CanvasGroup canvasGroup, bool isFade, float duration)
        {
            if (!isFade)
            {
                canvasGroup.alpha = 0f;
                return;
            }

            canvasGroup.alpha = 1f;

            float t = 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / duration);
                await Awaitable.NextFrameAsync();
            }

            canvasGroup.alpha = 0f;
        }

        public static async Awaitable TypewriterAsync(TMP_Text text, string line, bool useUnscaledTime = false)
        {
            text.text = line;
            text.maxVisibleCharacters = 0;
            text.ForceMeshUpdate(true, true);
            await Awaitable.NextFrameAsync();

            int total = text.textInfo.characterCount;
            if (total <= 0)
            {
                text.maxVisibleCharacters = int.MaxValue;
                return;
            }

            for (int shown = 1; shown <= total; shown++)
            {
                text.maxVisibleCharacters = shown;
                if (useUnscaledTime)
                {
                    float w = 0f;
                    while (w < TYPEWRITER_CHARACTER_SECONDS)
                    {
                        w += Time.unscaledDeltaTime;
                        await Awaitable.NextFrameAsync();
                    }
                }
                else
                    await Awaitable.WaitForSecondsAsync(TYPEWRITER_CHARACTER_SECONDS);
            }

            text.maxVisibleCharacters = int.MaxValue;
        }

    }
}