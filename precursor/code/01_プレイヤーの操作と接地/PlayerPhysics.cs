// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: FixedUpdate・ApplyGravity・ClampFallSpeedで独自速度と重力を反映。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 47 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerPhysics.cs
// 帰属行: 151 / 198（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using Unity.VisualScripting;

namespace player
{
    public class PlayerPhysics : MonoBehaviour, IPlayerPhysics
    {
        [SerializeField]
        private Rigidbody2D _rigidbody;

        [Header("横移動速度")]
        [SerializeField]
        private float _moveSpeed = 5f;

        [Header("ジャンプの強さ")]
        [SerializeField]
        private float _jumpSpeed = 10f;

        [Header("重力の強さ")]
        [SerializeField]
        private float _gravity = 20f;

        [Header("減速率")]
        [SerializeField] private float _jumpDecelerationRate = 0.5f;

        [Header("最大落下速度")] [SerializeField] private float _maxFallSpeed = 20f;

        public Vector2 Velocity { get; private set; }
        public bool IsRising => Velocity.y > 0;
        
        private Vector2 _externalVelocity;
        
        private PlayerModel _playerModel;
        private bool _isJumpPadJump;

        public void Initialize()
        {
            _playerModel = GameArchitecture.Interface.GetModel<PlayerModel>();
        }

        private void FixedUpdate()
        {
            ApplyGravity();
            ClampFallSpeed();
            
            _rigidbody.linearVelocity = Velocity + _externalVelocity;
        }

        public void Move(int direction)
        {
            Velocity = new Vector2(
                direction * _moveSpeed,
                Velocity.y
            );

            if (direction == 1)
            {
                GameArchitecture.Interface.SendCommand(new ChangePlayerFacingCommand(Facing.Right));
            }
            else if (direction == -1)
            {
                GameArchitecture.Interface.SendCommand(new ChangePlayerFacingCommand(Facing.Left));
            }

            if (direction == 0)
            {
                GameArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(false));
            }
            else
            {
                GameArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(true));
            }
        }

        public void StopHorizontal()
        {
            Velocity = new Vector2(
                0f,
                Velocity.y
            );
            
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(false));
        }

        public void StopVertical()
        {
            _isJumpPadJump = false;
            Velocity = new Vector2(
                Velocity.x,
                0f
            );
        }

        public void Jump()
        {
            if (_isJumpPadJump) return;
            if (!_playerModel.IsGrounded.Value)
                return;

            Velocity = new Vector2(
                Velocity.x,
                _jumpSpeed
            );

            _playerModel.IsGrounded.Value = false;
            GameArchitecture.Interface.SendEvent(new PlayerJumpedEvent());
        }

        public bool LaunchFromJumpPad(float jumpSpeed)
        {
            if (!isActiveAndEnabled || Time.timeScale <= 0f || _playerModel == null ||
                _playerModel.IsLoading.Value || _playerModel.IsRespawning.Value ||
                _playerModel.CurrentHP.Value <= 0 || Velocity.y > 0f ||
                jumpSpeed <= 0f || float.IsNaN(jumpSpeed) || float.IsInfinity(jumpSpeed)) return false;
            if (_rigidbody == null) _rigidbody = GetComponent<Rigidbody2D>();
            if (_rigidbody == null || !_rigidbody.simulated) return false;

            // Rigidbodyだけへの加速は次のFixedUpdateで消えるため、独自速度も更新する。
            Velocity = new Vector2(Velocity.x, jumpSpeed);
            _rigidbody.linearVelocity = Velocity;
            _isJumpPadJump = true;
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsGroundCommand(false));
            GameArchitecture.Interface.SendEvent(new PlayerJumpedEvent());
            return true;
        }
        
        public void ResetAfterSpawn()
        {
            _isJumpPadJump = false;
            Velocity = Vector2.zero;
            if (_rigidbody == null) _rigidbody = GetComponent<Rigidbody2D>();
            if (_rigidbody != null)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                _rigidbody.angularVelocity = 0f;
            }
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(false));
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsGroundCommand(false));
        }
        
        public void VerticalDecelerate()
        {
            if (_isJumpPadJump) return;
            if (Velocity.y < 0f) return;

            Velocity = new Vector2(
                Velocity.x,
                Velocity.y * _jumpDecelerationRate
            );
        }

        public void StopRising()
        {
            if (IsRising)
            {
                StopVertical();
            }
        }

        public void SetExternalVelocity(Vector2 velocity)
        {
            _externalVelocity = velocity;
        }


        private void ApplyGravity()
        {
            if (_isJumpPadJump)
            {
                if (Velocity.y > 0f)
                {
                    GameArchitecture.Interface.SendCommand(new ChangePlayerIsGroundCommand(false));
                }
                else _isJumpPadJump = false;
            }
            if (_playerModel.IsGrounded.Value && Velocity.y <= 0f)
            {
                StopVertical();
                return;
            }

            Velocity += Vector2.down * _gravity * Time.fixedDeltaTime;
            if (Velocity.y <= 0f) _isJumpPadJump = false;
        }

        private void ClampFallSpeed()
        {
            Velocity = new Vector2(
                Velocity.x,
                Mathf.Max(Velocity.y, - _maxFallSpeed)
            );
        }
        
        
        
    }
}
