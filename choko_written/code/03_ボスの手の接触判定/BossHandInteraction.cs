// ============================================================
// 機能: ボスの手との接触・ノックバック
// このファイルの役割: 接触の振り分けとノックバック。HP減算部分は共同編集。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/BossHand/BossHandInteraction.cs
// 帰属行: 69 / 100（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using Enemy;
using PlayerV2;
using UnityEngine;
using VContainer;

namespace Boss
{
    public interface IBossHandContactReceiver
    {
        void HandleContact(BossHandTriggerType triggerType, Collider2D other);
        bool HandleStomp();
    }

    public class BossHandInteraction : MonoBehaviour, IDamageDealer, IBossHandContactReceiver
    {
        private const int DamageReceiveAmount = 1;
        
        [Header("Damage")]
        [SerializeField, Min(0)]
        private int _damage = 1;

        [Header("Knockback")] [SerializeField] 
        private int _knockbackVelocity = 10;

        private IBossModel _bossModel;

        int IDamageDealer.GetDamage => _damage;

        [Inject]
        public void InitializeBossInteraction(IBossModel bossModel)
        {
            _bossModel = bossModel;
        }

        public void HandleContact(BossHandTriggerType triggerType, Collider2D other)
        {
            switch (triggerType)
            {
                case BossHandTriggerType.Top:
                    HandleStomp();//other);
                    break;

                case BossHandTriggerType.Knockback:
                    HandleKnockback(other);
                    break;
            }
        }

        private Rigidbody2D _playerRb;
        private void Start()
        {
            _playerRb = FindAnyObjectByType<PlayerV2Root>().GetComponent<Rigidbody2D>();
        }

        public bool HandleStomp()//Collider2D other)
        {
            //Rigidbody2D rb = other.attachedRigidbody;

            //if (rb != null)
            //{
                //rb.AddForce(new Vector2(0,1) * _knockbackVelocity, ForceMode2D.Impulse);
            //}

            // 良くないコードです。マネしないでね。
            if (_playerRb.linearVelocityY >= 0) return false;

            _bossModel.DecreaseHp(DamageReceiveAmount);

            return true;
        }

        private void HandleKnockback(Collider2D other)
        {
            Rigidbody2D rb = other.attachedRigidbody;
            Vector2 direction = CalculateKnockbackVector(other);

            if (rb != null)
            {
                rb.AddForce(direction * _knockbackVelocity, ForceMode2D.Impulse);
            }
            
            /*
            Debug.Log(
                $"Before: {rb.linearVelocity}, direction: {direction}",
                this
            );
            */
        }

        private Vector2 CalculateKnockbackVector(Collider2D other)
        {
            Vector2 result = Vector2.zero;
            result.x = other.transform.position.x - transform.position.x;
            result.y = other.transform.position.y - transform.position.y;
        
            result.Normalize();
            return result;
        }
    }
}
