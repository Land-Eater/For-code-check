// ============================================================
// 機能: 被ダメージ・無敵時間と死亡時の要求
// このファイルの役割: TryReceiveDamageで接触からControllerへの経路を確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 12 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Damage/PlayerDamageReceiver.cs
// 帰属行: 83 / 95（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が81/95（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

namespace player
{
    public sealed class PlayerDamageReceiver : MonoBehaviour
    {
        private PlayerController _controller;
        private bool _debugFlag = false;

        public void Initialize(PlayerController controller)
        {
            _controller = controller;

            if (_debugFlag)
            {
                Debug.Log(
                    $"[DamageReceiver] Initialized. Controller = {_controller}",
                    this
                );
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_debugFlag)
            {
                Debug.Log(
                    $"[DamageReceiver] Trigger Enter: {other.name}",
                    this
                );
            }
            TryReceiveDamage(other.gameObject);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_debugFlag)
            {
                Debug.Log(
                    $"[DamageReceiver] Collision Enter: {collision.gameObject.name}",
                    this
                );
            }
            TryReceiveDamage(collision.gameObject);
        }

        private void TryReceiveDamage(GameObject other)
        {
            if (_debugFlag)
            {
                Debug.Log(
                    $"[DamageReceiver] Checking DamageDealer on {other.name}",
                    this
                );
            }

            if (!other.TryGetComponent<DamageDealer>(out var dealer))
            {
                Debug.Log(
                    $"[DamageReceiver] DamageDealer NOT FOUND on {other.name}",
                    this
                );
                return;
            }

            if (_debugFlag)
            {
                Debug.Log(
                    $"[DamageReceiver] DamageDealer FOUND. Damage = {dealer.Damage.Amount}",
                    this
                );
            }
            TryReceiveDamage(dealer);
        }

        // 弾の移動経路で検出したヒットも、通常の接触と同じ処理へ集約する。
        public bool TryReceiveDamage(DamageDealer dealer)
        {
            if (!isActiveAndEnabled || dealer == null) return false;
            if (_controller == null)
            {
                Debug.LogError(
                    "[DamageReceiver] PlayerController is null!",
                    this
                );

                return false;
            }

            if (!dealer.TryGetDamage(gameObject, out DamageInfo damageInfo)) return false;
            _controller.OnDamageReceived(damageInfo);
            return true;
        }
    }
}
