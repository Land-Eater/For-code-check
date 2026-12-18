// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: isCeilingCollision・OnCollisionEnter2Dで頭上衝突を判定。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerTopSensor.cs
// 帰属行: 44 / 44（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

namespace player
{
    public class PlayerTopSensor : MonoBehaviour
    {
        PlayerController _playerController;
        
        public void Initialize(PlayerController playerController)
        {
            _playerController = playerController;
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ground") && isCeilingCollision(collision))
            {
                _playerController.OnCeilingHit();
            }
        }
    
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                
            }
        }

        private bool isCeilingCollision(Collision2D collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);

                if (contact.normal.y < -0.5f)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
