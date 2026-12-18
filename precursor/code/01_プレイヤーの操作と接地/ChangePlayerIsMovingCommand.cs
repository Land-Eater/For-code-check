// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: OnExecuteで移動状態をModelへ反映。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 1 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/Command/ChangePlayerIsMovingCommand.cs
// 帰属行: 18 / 19（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using player;
using QFramework;
using UnityEngine;

public class ChangePlayerIsMovingCommand : AbstractCommand
{
    private bool _isMoving;

    public ChangePlayerIsMovingCommand(bool isMoving)
    {
        _isMoving = isMoving;
    }

    protected override void OnExecute()
    {
        var model = GameArchitecture.Interface.GetModel<PlayerModel>();
        model.setIsMoving(_isMoving);
    }
}
