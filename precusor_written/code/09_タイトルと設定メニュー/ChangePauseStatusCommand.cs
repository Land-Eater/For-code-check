// ============================================================
// 機能: タイトルボタン・設定画面とポーズの接続
// このファイルの役割: OnExecuteでポーズ状態をModelへ渡す。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 8 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/SettingMenu/ChangePauseStatusCommand.cs
// 帰属行: 17 / 25（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

public class ChangePauseStatusCommand : AbstractCommand
{
    private bool _nextStatus;
    private readonly bool _playerInputOnly;
    
    public ChangePauseStatusCommand(bool nextStatus)
    {
        _nextStatus = nextStatus;
    }

    public ChangePauseStatusCommand(bool nextStatus, bool playerInputOnly) : this(nextStatus)
    {
        _playerInputOnly = playerInputOnly;
    }

    protected override void OnExecute()
    {
        PauseModel _model = this.GetModel<PauseModel>();
        if (_playerInputOnly) _model.SetPlayerInputPaused(_nextStatus);
        else _model.SetIsPaused(_nextStatus);
    }
}
