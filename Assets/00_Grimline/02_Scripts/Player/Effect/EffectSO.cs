using System;
using UnityEngine;

namespace Grimline.Gameplay
{
    public enum PlayerEffectCueEvent
    {
        RunStart,
        RunStop,
        Landing,
        DoubleJump,
        Dash
    }

    [Serializable]
    public struct PlayerEffectSpec
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private string anchorId;
        [SerializeField] private int sortingOrderOffset;
        [SerializeField] private bool useFacingDirection;
        [SerializeField, Range(0, 5)] private int cameraShakeStepCount;
        [SerializeField] private AudioClip soundClip;

        public GameObject Prefab => prefab;
        public string AnchorId => anchorId;
        public int SortingOrderOffset => sortingOrderOffset;
        public bool UseFacingDirection => useFacingDirection;
        public int CameraShakeStepCount => cameraShakeStepCount;
        public AudioClip SoundClip => soundClip;
    }

    [CreateAssetMenu(menuName = "Grimline/Gameplay/Player Effect Cue", fileName = "PlayerEffectCue")]
    public class EffectSO : ScriptableObject
    {
        [SerializeField] private PlayerEffectCueEvent cueEvent;
        [SerializeField] private PlayerEffectSpec effect;

        public PlayerEffectCueEvent CueEvent => cueEvent;
        public PlayerEffectSpec Effect => effect;
    }
}
