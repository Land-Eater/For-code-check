// ============================================================
// 機能: 微小な変更の記録
// このファイルの役割: 空行だけの帰属。ロジックの担当ではありません。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Player/PlayerDamageReceiver.cs
// 帰属行: 1 / 86（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System.Collections;
using UnityEngine;
using Enemy;

public class PlayerDamageReceiver : MonoBehaviour
{
    [Header("ダメージ演出設定")]
    [SerializeField] private float _invincibleDuration = 2f;
    
    private IPlayerContext _context;
    private PlayerActionTracker _actionTracker;

    public void Initialize(IPlayerContext context, PlayerActionTracker actionTracker)
    {
        _context = context;
        _actionTracker = actionTracker;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckDamage(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        CheckDamage(collider);
    }

    private void CheckDamage(Collider2D other)
    {
        if (_context == null || _context.IsInvincible.Value) return;
//------ Land-Eater BEGIN (original lines 32-32) ------
        
//------ Land-Eater END ------
        var damageDealer = other.GetComponentInParent<IDamageDealer>();
        var coatingDealer = other.GetComponentInParent<ICoatingDealer>();
        if (damageDealer == null) return;
        // コーティングが成り立つ条件のときはダメージを無視する。
        if (coatingDealer != null)
        {
            if (_context.CurrentForm == Form.Liquid && coatingDealer.IsStunned) return;
        }

        var damageAmount = damageDealer.GetDamage;
        if (damageAmount <= 0) return;
        var sourceKind = other.GetComponentInParent<IDamageSourceInfo>()?.SourceKind ?? DamageSourceKind.Unknown;
        _context.DecreaseHp(damageAmount);
        Debug.Log($"敵からダメージ{damageAmount}を受けた！！残りHPは{_context.CurrentHp.Value}");
        _actionTracker?.RecordDamage(sourceKind, _context.CurrentHp.Value);
        OnTakeDamage();
        
        // 以降は古い機能です。
        /*
        // コーティングが成り立つ条件のときはダメージを無視する。
        if (_context.CurrentForm == Form.Liquid && other.TryGetComponent<ICoatingDealer>(out var coatingDealer))
        {
            if (coatingDealer.IsStunned)
            {
                return;
            }
        }
        
        if (other.TryGetComponent<IDamageDealer>(out var damageDealer))
        {
            var damageAmount = damageDealer.GetDamage;
            var sourceKind = other.GetComponentInParent<IDamageSourceInfo>()?.SourceKind ?? DamageSourceKind.Unknown;
            _context.DecreaseHp(damageAmount);
            _actionTracker?.RecordDamage(sourceKind, _context.CurrentHp.Value);
            Debug.Log($"敵からダメージ{damageAmount}を受けた！！残りHPは{_context.CurrentHp.Value}");

            OnTakeDamage();
        }
        */
    }

    private void OnTakeDamage()
    {
        AudioManager.I.PlaySe(SeId.PlayerDamaged);
        StartCoroutine(InvincibleCoroutine());
    }
    
    private IEnumerator InvincibleCoroutine()
    {
        _context.SetInvincible(true);
        yield return new WaitForSeconds(_invincibleDuration);
        _context.SetInvincible(false);
    }
}