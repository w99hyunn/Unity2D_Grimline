using Grimline.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;
using Grimline.Utils;

namespace Grimline.UI
{
    [RequireComponent(typeof(DungeonUIView))]
    public class DungeonUIController : MonoBehaviour
    {
        private enum MessageFooterButtons
        {
            Hidden,
            GameOver,
            Pause,
        }

        private DungeonUIView view;
        private GameManager gameManager;
        private Entry entry;
        private int messageAnimationVersion;
        private bool isPaused;

        private void Awake()
        {
            gameManager = GameManager.Instance;
            TryGetComponent<DungeonUIView>(out view);
            view.Init();
        }

        private void OnEnable()
        {
            gameManager.WaveStarted += HandleWaveStarted;
            gameManager.WaveCompleted += HandleWaveCompleted;
            gameManager.WaveFailed += HandleWaveFailed;
            gameManager.AllWavesCompleted += HandleAllWavesCompleted;

            RefreshRoundImage();
            RefreshTimerText();
        }

        private void Start()
        {
            entry = gameManager.Player.Entry;
            entry.Died += HandlePlayerDied;
        }

        private void OnDisable()
        {
            gameManager.WaveStarted -= HandleWaveStarted;
            gameManager.WaveCompleted -= HandleWaveCompleted;
            gameManager.WaveFailed -= HandleWaveFailed;
            gameManager.AllWavesCompleted -= HandleAllWavesCompleted;

            if (isPaused)
            {
                Time.timeScale = 1f;
                isPaused = false;
            }
        }

        private void OnDestroy()
        {
            entry.Died -= HandlePlayerDied;
        }

        private void Update()
        {
            RefreshTimerText();
        }

        public void OnRestartDungeonButtonClicked()
        {
            SceneManager.LoadScene("Dungeon", LoadSceneMode.Single);
        }

        public void OnReturnToMainButtonClicked()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            WinTitle.TryApplyWindowsTitleBarColor(Color.black);
#endif
            SceneManager.LoadScene("Main", LoadSceneMode.Single);
        }

        public void OnPauseCloseButtonClicked()
        {
            if (!isPaused)
                return;

            isPaused = false;
            Time.timeScale = 1f;
            messageAnimationVersion++;
            view.Init();
        }

        public void OnPauseButtonClicked()
        {
            if (isPaused)
                return;

            if (view.IsMessageOverlayVisible)
                return;

            if (gameManager.IsPlayerDefeated)
                return;

            isPaused = true;
            Time.timeScale = 0f;
            PlayMessage("일시정지", "", 600, false, MessageFooterButtons.Pause, true);
        }

        private void HandleWaveStarted(int waveIndex)
        {
            RefreshRoundImage();
            RefreshTimerText();
        }

        private void HandleAllWavesCompleted()
        {
            view.SetTimerDisplay("00:00", false);
            PlayMessage("CONGRATULATIONS!", "모든 웨이브를 클리어했습니다.", 600, false, MessageFooterButtons.GameOver);
        }

        private void HandleWaveCompleted(int waveIndex)
        {
            if (waveIndex + 1 >= gameManager.TotalWaveStages)
                return;

            PlayMessage("CLEAR!", "다음 웨이브를 준비하세요.", 170f, true, MessageFooterButtons.Hidden);
        }

        private void HandleWaveFailed(int waveIndex)
        {
            view.SetTimerDisplay("00:00", false);
            PlayMessage("TIME OVER", "제한 시간 내에 목표된 적을 처치하지 못했습니다.", 600, false, MessageFooterButtons.GameOver);
        }

        private void HandlePlayerDied()
        {
            PlayMessage("YOU DIED", "다시 도전하세요.", 600, false, MessageFooterButtons.GameOver);
        }

        private void RefreshRoundImage()
        {
            view.UpdateRoundDisplay(gameManager.CurrentWaveIndex, gameManager.CurrentStageNumber.ToString());
        }

        private void RefreshTimerText()
        {
            bool isWaitingForNextWave = gameManager.IsWaitingForNextWave;
            float remainingTime = isWaitingForNextWave
                ? gameManager.NextWaveRemainingSeconds
                : gameManager.CurrentWaveRemainingSeconds;
            int remainingSeconds = Mathf.CeilToInt(remainingTime);
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;
            view.SetTimerDisplay($"{minutes:00}:{seconds:00}", isWaitingForNextWave);
        }

        private void PlayMessage(
            string mainMessage,
            string subMessage,
            float targetHeight,
            bool autoClose,
            MessageFooterButtons footerButtons,
            bool useUnscaledTypewriter = false)
        {
            messageAnimationVersion++;
            _ = PlayMessageAsync(
                messageAnimationVersion,
                mainMessage,
                subMessage,
                targetHeight,
                autoClose,
                footerButtons,
                useUnscaledTypewriter);
        }

        private async Awaitable PlayMessageAsync(
            int version,
            string mainMessage,
            string subMessage,
            float targetHeight,
            bool autoClose,
            MessageFooterButtons footerButtons,
            bool useUnscaledTypewriter)
        {
            view.PrepareMessage();
            ApplyFooterButtons(footerButtons);

            await OpenMessageAsync(version, targetHeight);
            if (messageAnimationVersion != version)
                return;

            await view.TypewriterMainAsync(mainMessage, useUnscaledTypewriter);
            if (messageAnimationVersion != version)
                return;

            await view.TypewriterSubAsync(subMessage, useUnscaledTypewriter);
            if (messageAnimationVersion != version)
                return;

            if (!autoClose)
                return;

            await Awaitable.WaitForSecondsAsync(5f);
            if (messageAnimationVersion != version)
                return;

            await FadeOutMessageAsync(version);
        }

        private void ApplyFooterButtons(MessageFooterButtons mode)
        {
            switch (mode)
            {
                case MessageFooterButtons.Hidden:
                    view.HideAllFooterButtons();
                    break;
                case MessageFooterButtons.GameOver:
                    view.SetFooterGameOver();
                    break;
                case MessageFooterButtons.Pause:
                    view.SetFooterPause();
                    break;
            }
        }

        private async Awaitable OpenMessageAsync(int version, float targetHeight)
        {
            float t = 0f;

            while (t < 0.35f)
            {
                if (messageAnimationVersion != version)
                    return;

                t += Time.unscaledDeltaTime;
                float ratio = Mathf.Clamp01(t / 0.35f);
                view.SetMessageCanvasAlpha(ratio);
                view.SetMessagePanelHeight(Mathf.Lerp(0f, targetHeight, ratio));
                await Awaitable.NextFrameAsync();
            }

            view.SetMessageCanvasAlpha(1f);
            view.SetMessagePanelHeight(targetHeight);
        }

        private async Awaitable FadeOutMessageAsync(int version)
        {
            float t = 0f;

            while (t < 0.35f)
            {
                if (messageAnimationVersion != version)
                    return;

                t += Time.unscaledDeltaTime;
                view.SetMessageCanvasAlpha(Mathf.Lerp(1f, 0f, Mathf.Clamp01(t / 0.35f)));
                await Awaitable.NextFrameAsync();
            }

            view.Init();
        }
    }
}
