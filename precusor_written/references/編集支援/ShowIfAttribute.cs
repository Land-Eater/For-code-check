// ============================================================
// 機能: Inspectorでの設定支援
// このファイルの役割: コンストラクタとConditionNameで表示条件を指定。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/ShowIfAttribute.cs
// 帰属行: 11 / 11（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

public class ShowIfAttribute : PropertyAttribute
{
    public string ConditionName { get; }

    public ShowIfAttribute(string conditionName) : base(true)
    {
        ConditionName = conditionName;
    }
}