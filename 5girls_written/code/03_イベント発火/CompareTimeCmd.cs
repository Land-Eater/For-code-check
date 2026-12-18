// ============================================================
// 機能: 時刻に応じたイベントの検索と発火
// このファイルの役割: OnExecuteで該当する全イベントを既存コマンドへ渡す。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/QFramework/Commands/CompareTimeCmd.cs
// 帰属行: 32 / 32（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class CompareTimeCmd: AbstractCommand, IController
{
    private readonly string _eventTime;

    public CompareTimeCmd(string eventTime)
    {
        _eventTime = eventTime;
    }

    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
    
    protected override void OnExecute()
    {
        var model = this.GetModel<IEventNodeRegistryModel>();
        int count = model.Contains(_eventTime);
        List<EventNode> fireEventNodes = new List<EventNode>();
        //Debug.Log("CompareTimeCmd is Active");
        if (count != 0)
        {
            fireEventNodes = model.Get(_eventTime);
            foreach (var e in fireEventNodes)
            {
                this.SendCommand(new FireEventNodeCommand(e.nodeId));
            }
        }
    }
}
