// ============================================================
// 機能: 物体のコピー・ペーストとスロット解放
// このファイルの役割: OnExecuteでコピー元を検証しModelへ格納。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 5 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/Command/WriteClipBoardCommand.cs
// 帰属行: 17 / 22（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
public class WriteClipBoardCommand : AbstractCommand
{
    private ClipBoardModel Model;
    private ICopyable _CopyableObj;
    
    public WriteClipBoardCommand(ICopyable copyableObj)
    {
        _CopyableObj = copyableObj;
    }

    protected override void OnExecute()
    {
        if (_CopyableObj == null || _CopyableObj.IsPasted.Value) return;
        CopyableObjectData data = _CopyableObj.GetData();
        if (data == null || data.Prefab == null) return;
        Model = this.GetModel<ClipBoardModel>();
        if (Model.SlotCount.Value == 0) return;
        object copyState = _CopyableObj is ICopyableState stateful ? stateful.CaptureCopyState() : null;
        Model.SetCurrentData(data, copyState);
    }
}
