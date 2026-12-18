// ============================================================
// 機能: 状態が確定した後の効果音通知
// このファイルの役割: 最初に読む。Awake・RefreshFootsteps・PlayFootstepsで再生条件を確認。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerDamageSoundPlayer.cs
// 帰属行: 132 / 132（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が127/132（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using QFramework;
using QFrameworks.SE;
using UnityEngine;

namespace player
{
    public readonly struct PlayerJumpedEvent
    {
    }

    /// <summary>
    /// Plays player feedback sounds in response to confirmed player state changes.
    /// This component is created automatically so existing scenes and prefabs do not
    /// need to be modified.
    /// </summary>
    public sealed class PlayerDamageSoundPlayer : MonoBehaviour, IController
    {
        private const string DamageSoundId = "playerDamage";
        private const string WalkingSoundId = "player_walking";
        private const string JumpSoundId = "player_jump";
        private const float FootstepInterval = 0.4f;

        private IUnRegister _damageEventRegistration;
        private IUnRegister _jumpEventRegistration;
        private IUnRegister _movingRegistration;
        private IUnRegister _groundedRegistration;
        private Coroutine _footstepCoroutine;
        private bool _isMoving;
        private bool _isGrounded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateRuntimeInstance()
        {
            if (FindAnyObjectByType<PlayerDamageSoundPlayer>() != null)
            {
                return;
            }

            var instance = new GameObject(nameof(PlayerDamageSoundPlayer));
            DontDestroyOnLoad(instance);
            instance.AddComponent<PlayerDamageSoundPlayer>();
        }

        private void Awake()
        {
            _damageEventRegistration = this.RegisterEvent<PlayerDamagedEvent>(OnPlayerDamaged);
            _jumpEventRegistration = this.RegisterEvent<PlayerJumpedEvent>(OnPlayerJumped);

            PlayerModel playerModel = this.GetModel<PlayerModel>();
            _isMoving = playerModel.IsMoving.Value;
            _isGrounded = playerModel.IsGrounded.Value;
            _movingRegistration = playerModel.IsMoving.Register(OnMovingChanged);
            _groundedRegistration = playerModel.IsGrounded.Register(OnGroundedChanged);
            RefreshFootsteps();
        }

        private void OnDestroy()
        {
            _damageEventRegistration?.UnRegister();
            _damageEventRegistration = null;
            _jumpEventRegistration?.UnRegister();
            _jumpEventRegistration = null;
            _movingRegistration?.UnRegister();
            _movingRegistration = null;
            _groundedRegistration?.UnRegister();
            _groundedRegistration = null;
        }

        private void OnPlayerDamaged(PlayerDamagedEvent damageEvent)
        {
            PlaySound(DamageSoundId);
        }

        private void OnPlayerJumped(PlayerJumpedEvent jumpedEvent)
        {
            PlaySound(JumpSoundId);
        }

        private void OnMovingChanged(bool isMoving)
        {
            _isMoving = isMoving;
            RefreshFootsteps();
        }

        private void OnGroundedChanged(bool isGrounded)
        {
            _isGrounded = isGrounded;
            RefreshFootsteps();
        }

        private void RefreshFootsteps()
        {
            if (_isMoving && _isGrounded)
            {
                if (_footstepCoroutine == null)
                {
                    _footstepCoroutine = StartCoroutine(PlayFootsteps());
                }

                return;
            }

            if (_footstepCoroutine != null)
            {
                StopCoroutine(_footstepCoroutine);
                _footstepCoroutine = null;
            }
        }

        private IEnumerator PlayFootsteps()
        {
            while (_isMoving && _isGrounded)
            {
                PlaySound(WalkingSoundId);
                yield return new WaitForSeconds(FootstepInterval);
            }

            _footstepCoroutine = null;
        }

        private void PlaySound(string soundId)
        {
            this.SendCommand(new PlaySoundCommand(soundId));
        }

        public IArchitecture GetArchitecture()
        {
            return GameArchitecture.Interface;
        }
    }
}
