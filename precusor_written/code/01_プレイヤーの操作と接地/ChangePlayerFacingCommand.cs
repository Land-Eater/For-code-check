// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: OnExecuteで向きの変更をModelへ反映。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 1 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/Command/ChangePlayerFacingCommand.cs
// 帰属行: 17 / 18（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using player;
using QFramework;
using UnityEngine;

public class ChangePlayerFacingCommand : AbstractCommand
{
    Facing _direction;
    public ChangePlayerFacingCommand(Facing facing)
    {
        _direction = facing;
    }

    protected override void OnExecute()
    {
        var model = GameArchitecture.Interface.GetModel<PlayerModel>();
        model.setDirection(_direction);
    }
}
