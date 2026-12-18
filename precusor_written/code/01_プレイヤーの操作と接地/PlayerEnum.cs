// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: Facing等の向き・状態に関する列挙。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerEnum.cs
// 帰属行: 17 / 17（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

namespace player
{
    public enum Facing
    {
        Left,
        Right
    }

    public enum PlayerMovingState
    {
        Grounded,
        Jumping,
        Falling
    }
}
