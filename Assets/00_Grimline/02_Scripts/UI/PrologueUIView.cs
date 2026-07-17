using System;
using Grimline.Utils;
using TMPro;
using UnityEngine;

namespace Grimline.UI
{
    [RequireComponent(typeof(PrologueUIController))]
    public class PrologueUIView : MonoBehaviour
    {
        [SerializeField] private RectTransform topBar;
        [SerializeField] private RectTransform bottomBar;
        [SerializeField] private CanvasGroup backgroundCanvasGroup;
        [SerializeField] private TMP_Text dialogueText;

        private Vector2 _topStart;
        private Vector2 _bottomStart;

        public void Init()
        {
            _topStart = topBar.anchoredPosition;
            _bottomStart = bottomBar.anchoredPosition;
            dialogueText.text = "";
        }

        public async Awaitable RunPresentationAsync(string dialogueLine1, string dialogueLine2)
        {
            Vector2 topA = _topStart + new Vector2(0f, 100f);
            Vector2 bottomA = _bottomStart + new Vector2(0f, -100f);
            await MoveBarsAsync(_topStart, topA, _bottomStart, bottomA, 0.55f, t => t);

            await Grimline.Utils.Utils.TypewriterAsync(dialogueText, dialogueLine1);
            await Awaitable.WaitForSecondsAsync(2f);

            await Grimline.Utils.Utils.TypewriterAsync(dialogueText, dialogueLine2);
            await Awaitable.WaitForSecondsAsync(2f);

            Vector2 topB = topA + new Vector2(0f, 600f);
            Vector2 bottomB = bottomA + new Vector2(0f, -600f);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            await MoveBarsAsync(topA, topB, bottomA, bottomB, 0.95f, EaseOutBack, true, Color.white);
#else
            await MoveBarsAsync(topA, topB, bottomA, bottomB, 0.95f, EaseOutBack);
#endif
        }

        public async Awaitable CloseBackgroundAsync()
        {
            await Grimline.Utils.Utils.CanvasCloseAsync(backgroundCanvasGroup, true, 1f);
        }

        private async Awaitable MoveBarsAsync(
            Vector2 topFrom,
            Vector2 topTo,
            Vector2 bottomFrom,
            Vector2 bottomTo,
            float duration,
            Func<float, float> ease,
            bool applyTitleColorOnTopPassedTarget = false,
            Color titleColor = default)
        {
            bool titleColorApplied = !applyTitleColorOnTopPassedTarget;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float raw = Mathf.Clamp01(t / duration);
                float u = ease(raw);
                topBar.anchoredPosition = Vector2.LerpUnclamped(topFrom, topTo, u);
                bottomBar.anchoredPosition = Vector2.LerpUnclamped(bottomFrom, bottomTo, u);

                if (!titleColorApplied && topBar.anchoredPosition.y > topTo.y)
                {
                    titleColorApplied = true;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
                    WinTitle.TryApplyWindowsTitleBarColor(titleColor);
#endif
                }

                await Awaitable.NextFrameAsync();
            }

            topBar.anchoredPosition = topTo;
            bottomBar.anchoredPosition = bottomTo;
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 2.1f;
            const float c3 = c1 + 1f;
            float t1 = t - 1f;
            return 1f + c3 * (t1 * t1 * t1) + c1 * (t1 * t1);
        }
    }
}
