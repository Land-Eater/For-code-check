// ============================================================
// 機能: 物体のコピー・ペーストとスロット解放
// このファイルの役割: OnTriggerEnter2D・IsPlayerで一度だけスロット解放。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/LockedCopyPasteSlot.cs
// 帰属行: 31 / 31（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

public sealed class LockedCopyPasteSlot : MonoBehaviour
{
    private bool _isUnlocked;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isUnlocked || !IsPlayer(other)) return;

        var model = GameArchitecture.Interface.GetModel<ClipBoardModel>();
        if (model == null) return;

        // Destroyが反映されるまでに複数のPlayer Colliderが入っても、一度だけ実行する。
        _isUnlocked = true;

        GameArchitecture.Interface.SendCommand(
            new SetClipBoardSlotCountCommand(model.SlotCount.Value + 1));

        Destroy(gameObject);
    }

    private static bool IsPlayer(Collider2D other)
    {
        if (other.CompareTag("Player")) return true;

        var body = other.attachedRigidbody;
        return body != null && body.CompareTag("Player");
    }
}
