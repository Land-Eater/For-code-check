// ============================================================
// 機能: 状態に応じた表示と遅延追従
// このファイルの役割: Initialize・SetActiveで追従体の向き・動作・表示を制御。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerFollowerView.cs
// 帰属行: 52 / 52（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerFollowerView : MonoBehaviour
    {
        private PlayerModel _playerModel;

        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _spriteRenderer;


        public void Initialize()
        {

            _playerModel = GameArchitecture.Interface.GetModel<PlayerModel>();

            
            _playerModel.IsGrounded
                .Register(value => _animator.SetBool("IsGrounded", value))
                .UnRegisterWhenGameObjectDestroyed(gameObject);
            

            _playerModel.IsMoving
                .Register(value => _animator.SetBool("IsMoving", value))
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            _playerModel.Direction
                .Register(direction =>
                {
                    _spriteRenderer.flipX =
                        direction == Facing.Left;
                })
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            // 初期状態を反映
            _animator.SetBool(
                "IsMoving",
                _playerModel.IsMoving.Value
            );

            _spriteRenderer.flipX =
                _playerModel.Direction.Value == Facing.Left;
        }

        public void SetActive(bool value)
        {
            gameObject.SetActive(value);
        }
    }
}
