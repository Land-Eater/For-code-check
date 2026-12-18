// ============================================================
// 機能: 過去：単純なダメージ量の供給
// このファイルの役割: 最初に読む。DamageプロパティがDamageInfoを生成。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/DamageDealer.cs
// 帰属行: 13 / 13（空行・コメント含む）
// 対象版: 過去の実装 a19ba08cbb54f6da4f4ae87bfa220a7a603fdab2
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

namespace player
{
    public sealed class DamageDealer : MonoBehaviour
    {
        [SerializeField]
        private int damage = 1;

        public DamageInfo Damage =>
            new DamageInfo(damage);
    }
}