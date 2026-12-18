// ============================================================
// 機能: 被ダメージ・無敵時間と死亡時の要求
// このファイルの役割: 最初に読む。TakeDamage・EndInvincibilityで減算と無敵状態を確認。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Damage/PlayerDamageSystem.cs
// 帰属行: 52 / 52（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using QFramework;

namespace player
{
    public sealed class PlayerDamageSystem
        : AbstractSystem, IPlayerDamageSystem
    {
        private PlayerModel _playerModel;

        protected override void OnInit()
        {
            _playerModel = this.GetModel<PlayerModel>();
        }

        public void TakeDamage(DamageInfo damageInfo)
        {
            // 無敵時間中ならダメージを受けない
            if (_playerModel.IsDamageInvincible.Value)
            {
                return;
            }

            // 0以下のダメージは無視
            if (damageInfo.Amount <= 0)
            {
                return;
            }

            // HPを減らす
            int newHP = Math.Max(
                0,
                _playerModel.CurrentHP.Value - damageInfo.Amount
            );

            GameArchitecture.Interface.SendCommand(new SetCurrentHPCommand(newHP));

            // ダメージが成立したので無敵状態にする
            _playerModel.SetDamageInvincible(true);

            // 「ダメージが成立した」ことを通知
            // InvincibilityTimerがこれを受け取って時間計測を開始する
            this.SendEvent<PlayerDamagedEvent>();
        }

        public void EndInvincibility()
        {
            // 無敵時間終了
            _playerModel.SetDamageInvincible(false);
        }
    }
}