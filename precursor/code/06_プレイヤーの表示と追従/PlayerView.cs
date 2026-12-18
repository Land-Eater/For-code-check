// ============================================================
// 機能: 状態に応じた表示と遅延追従
// このファイルの役割: 最初に読む。Initialize・UpDateFollowViews・ApllyDamageViewで状態の表示反映。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerView.cs
// 帰属行: 96 / 96（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerView : MonoBehaviour
    {
        private PlayerModel _playerModel;

        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        
        [SerializeField] private List<PlayerFollowerView> followViews = new　List<PlayerFollowerView>();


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
            
            _playerModel.CurrentHP
                .Register(value => UpDateFollowViews(value))
                .UnRegisterWhenGameObjectDestroyed(gameObject);
            
            _playerModel.IsDamageInvincible
                .Register(value => ApllyDamageView(value))
                .UnRegisterWhenGameObjectDestroyed(gameObject);
            
            foreach (var view in followViews)
            {
                view.Initialize();
            }

            // 初期状態を反映
            _animator.SetBool(
                "IsMoving",
                _playerModel.IsMoving.Value
            );
            
            UpDateFollowViews(_playerModel.CurrentHP.Value);

            _spriteRenderer.flipX =
                _playerModel.Direction.Value == Facing.Left;
        }

        private void ApllyDamageView(bool value)
        {
            Color color = _spriteRenderer.color;

            if (!value)
            {
                color.a = 1f;
            }
            else
            {
                color.a = 60f / 255f;
            }

            _spriteRenderer.color = color;
        }
        
        private void UpDateFollowViews(int HP)
        {
            for (int i = 0; i < followViews.Count; i++)
            {
                if (i < HP-1)
                {
                    followViews[i].SetActive(true);
                }
                else
                {
                    followViews[i].SetActive(false);
                }
            }
        }
    }
}
