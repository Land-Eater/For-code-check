// ============================================================
// 機能: 過去：直接入力を読む初期プレイヤー制御
// このファイルの役割: FixedUpdate・Jump・ApplyGravityで当時の物理処理。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerPhysics.cs
// 帰属行: 87 / 87（空行・コメント含む）
// 対象版: 過去の実装 8fff99c442c2848deec812ffa2ff4fa3a4c51f2a
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerPhysics : MonoBehaviour
    {
        [SerializeField]
        private Rigidbody2D _rigidbody;

        [SerializeField]
        private float _moveSpeed = 5f;

        [SerializeField]
        private float _jumpSpeed = 10f;

        [SerializeField]
        private float _gravity = 20f;

        public Vector2 Velocity { get; private set; }
        
        private PlayerModel _playerModel;

        public void Initialize()
        {
            _playerModel = PlayerArchitecture.Interface.GetModel<PlayerModel>();
        }

        private void FixedUpdate()
        {
            ApplyGravity();

            _rigidbody.linearVelocity = Velocity;
        }

        public void Move(float direction)
        {
            Velocity = new Vector2(
                direction * _moveSpeed,
                Velocity.y
            );

            if (direction == 1)
            {
                PlayerArchitecture.Interface.SendCommand(new ChangePlayerFacingCommand(Facing.Right));
            }
            else
            {
                PlayerArchitecture.Interface.SendCommand(new ChangePlayerFacingCommand(Facing.Left));
            }
            
            PlayerArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(true));
        }

        public void StopHorizontal()
        {
            Velocity = new Vector2(
                0f,
                Velocity.y
            );
            
            PlayerArchitecture.Interface.SendCommand(new ChangePlayerIsMovingCommand(false));
        }

        public void Jump()
        {
            if (!_playerModel.IsGrounded.Value)
                return;

            Velocity = new Vector2(
                Velocity.x,
                _jumpSpeed
            );

            _playerModel.IsGrounded.Value = false;
        }
        

        private void ApplyGravity()
        {
            if (!_playerModel.IsGrounded.Value)
            {
                Velocity += Vector2.down * _gravity * Time.fixedDeltaTime;
            }
        }
    }
}