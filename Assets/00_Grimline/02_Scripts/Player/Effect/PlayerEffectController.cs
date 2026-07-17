using UnityEngine;

namespace Grimline.Gameplay
{
    public class PlayerEffectController : MonoBehaviour
    {
        [System.Serializable]
        private struct AnchorBinding
        {
            public string id;
            public Transform point;
        }
        [SerializeField] private AnchorBinding[] anchors;

        private PlayerCharacter player;
        private SpriteRenderer playerRenderer;
        private bool runSmokeReady = true;
        private bool wasRunMoving;

        private void Awake()
        {
            TryGetComponent<PlayerCharacter>(out player);
            TryGetComponent<SpriteRenderer>(out playerRenderer);
        }

        private void LateUpdate()
        {
            bool hasMoveInput = Mathf.Abs(player.MoveInput) > 0.01f;
            bool isRunMoving = player.IsRunMoving;

            if (!isRunMoving)
                runSmokeReady = true;

            if (hasMoveInput && isRunMoving && runSmokeReady)
            {
                PlayCue(PlayerEffectCueEvent.RunStart, GetMoveDirection());
                runSmokeReady = false;
            }

            if (player.ConsumeLandingSmoke(out var landingPosition))
                PlayCue(PlayerEffectCueEvent.Landing, landingPosition);

            if (player.ConsumeDoubleJumpSmoke())
                PlayCue(PlayerEffectCueEvent.DoubleJump, player.FacingDirection);

            if (player.ConsumeDashSmoke())
                PlayCue(PlayerEffectCueEvent.Dash, player.FacingDirection);

            if (wasRunMoving && !isRunMoving && player.IsGrounded && !hasMoveInput)
                PlayCue(PlayerEffectCueEvent.RunStop, -GetMoveDirection());

            wasRunMoving = isRunMoving;
        }

        private void PlayCue(PlayerEffectCueEvent cueEvent, int facingDirection)
        {
            EffectSO cue = GetCue(cueEvent);
            EffectManager.Instance.PlayOneShot(
                cue.Effect,
                GetAnchor(cue.Effect.AnchorId),
                playerRenderer,
                facingDirection);
        }

        private void PlayCue(PlayerEffectCueEvent cueEvent, Vector2 position)
        {
            EffectSO cue = GetCue(cueEvent);
            Transform anchor = GetAnchor(cue.Effect.AnchorId);
            EffectManager.Instance.PlayOneShot(
                cue.Effect,
                new Vector3(position.x, position.y, anchor.position.z),
                anchor.localScale,
                playerRenderer);
        }

        private EffectSO GetCue(PlayerEffectCueEvent cueEvent)
        {
            for (int i = 0; i < player.Effects.Length; i++)
            {
                if (player.Effects[i].CueEvent == cueEvent)
                    return player.Effects[i];
            }

            return player.Effects[0];
        }

        public void Play(PlayerEffectSpec effect, int facingDirection, EntryTeam ownerTeam, int damage)
        {
            EffectManager.Instance.PlayOneShot(
                effect,
                GetAnchor(effect.AnchorId),
                playerRenderer,
                facingDirection,
                ownerTeam,
                damage);
        }

        public void PlayAt(PlayerEffectSpec effect, Vector2 position, int facingDirection, EntryTeam ownerTeam, int damage)
        {
            Transform anchor = GetAnchor(effect.AnchorId);
            EffectManager.Instance.PlayOneShot(
                effect,
                new Vector3(position.x, position.y, anchor.position.z),
                anchor.localScale,
                playerRenderer,
                facingDirection,
                ownerTeam,
                damage);
        }

        private Transform GetAnchor(string anchorId)
        {
            for (int i = 0; i < anchors.Length; i++)
            {
                if (anchors[i].id == anchorId)
                    return anchors[i].point;
            }

            return transform;
        }

        private int GetMoveDirection()
        {
            if (player.MoveInput > 0f)
                return 1;

            if (player.MoveInput < 0f)
                return -1;

            return player.FacingDirection;
        }
    }
}
