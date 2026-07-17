using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Grimline.Gameplay
{
    public class PlayerSlowMotionController : MonoBehaviour
    {
        [SerializeField, Range(0.05f, 1f)] private float slowMotionScale = 0.25f;
        [SerializeField, Min(0.1f)] private float slowMotionSeconds = 5f;
        [SerializeField, Min(0.1f)] private float rechargeSeconds = 10f;

        private float defaultFixedDeltaTime;
        private float remainingSeconds;
        private bool isActive;

        public event Action<float> ResourceChanged;
        public event Action Started;
        public event Action Stopped;

        public float ResourceRatio => Mathf.Clamp01(remainingSeconds / slowMotionSeconds);

        private void Awake()
        {
            defaultFixedDeltaTime = Time.fixedDeltaTime;
            remainingSeconds = slowMotionSeconds;
        }

        private void Update()
        {
            if (Time.timeScale == 0f)
                return;

            if (!isActive)
            {
                SetRemainingSeconds(Mathf.Min(slowMotionSeconds, remainingSeconds + slowMotionSeconds / rechargeSeconds * Time.unscaledDeltaTime));
                return;
            }

            Time.timeScale = slowMotionScale;
            Time.fixedDeltaTime = defaultFixedDeltaTime * slowMotionScale;
            SetRemainingSeconds(Mathf.Max(0f, remainingSeconds - Time.unscaledDeltaTime));

            if (remainingSeconds <= 0f)
                StopSlowMotion();
        }

        private void OnDisable()
        {
            if (isActive)
                StopSlowMotion();
        }

        private void OnSlowMotion(InputValue value)
        {
            if (!value.isPressed)
                return;

            if (isActive)
            {
                StopSlowMotion();
                return;
            }

            StartSlowMotion();
        }

        public void ReleaseForAction()
        {
            if (isActive)
                StopSlowMotion();
        }

        private void StartSlowMotion()
        {
            if (Time.timeScale == 0f)
                return;

            if (remainingSeconds < slowMotionSeconds)
                return;

            isActive = true;
            Time.timeScale = slowMotionScale;
            Time.fixedDeltaTime = defaultFixedDeltaTime * slowMotionScale;
            Started?.Invoke();
        }

        private void StopSlowMotion()
        {
            isActive = false;
            if (Time.timeScale != 0f)
                Time.timeScale = 1f;

            Time.fixedDeltaTime = defaultFixedDeltaTime;
            Stopped?.Invoke();
        }

        private void SetRemainingSeconds(float value)
        {
            if (Mathf.Approximately(remainingSeconds, value))
                return;

            remainingSeconds = value;
            ResourceChanged?.Invoke(ResourceRatio);
        }
    }
}
