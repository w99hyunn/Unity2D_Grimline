using UnityEngine;

namespace Grimline.UI
{
    [RequireComponent(typeof(SplashUIController))]
    public class SplashUIView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;

        public void Init()
        {
            canvasGroup.alpha = 0f;
        }

        public async Awaitable RunSplashFadeSequenceAsync()
        {
            await Awaitable.WaitForSecondsAsync(0.5f);
            await Utils.Utils.CanvasOpenAsync(canvasGroup, true, 1f);
            await Awaitable.WaitForSecondsAsync(1f);
            await Utils.Utils.CanvasCloseAsync(canvasGroup, true, 1f);
            await Awaitable.WaitForSecondsAsync(1f);
        }
    }
}
