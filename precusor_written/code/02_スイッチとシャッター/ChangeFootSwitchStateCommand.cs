// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: OnExecuteで踏圧Modelへ状態を渡す。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/FootSwitch/ChangeFootSwitchStateCommand.cs
// 帰属行: 18 / 18（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;

public class ChangeFootSwitchStateCommand : AbstractCommand
{
    private FootSwitchModel _model;
    private bool _newValue;
    
    public ChangeFootSwitchStateCommand(FootSwitchModel model, bool newValue)
    {
        _model = model;
        _newValue = newValue;
    }

    protected override void OnExecute()
    {
        _model.SetIsOn(_newValue);
    }
}
