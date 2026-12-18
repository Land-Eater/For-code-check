// ============================================================
// 機能: 過去：直接入力を読む初期プレイヤー制御
// このファイルの役割: Initで当時の専用Model登録を確認。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerArchitecture.cs
// 帰属行: 14 / 14（空行・コメント含む）
// 対象版: 過去の実装 8fff99c442c2848deec812ffa2ff4fa3a4c51f2a
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerArchitecture : Architecture<PlayerArchitecture>
    {
        protected override void Init()
        {
            this.RegisterModel(new PlayerModel());
        }
        
    }
}
