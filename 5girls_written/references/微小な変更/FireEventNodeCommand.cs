// ============================================================
// 機能: 小さな修正・追加の記録
// このファイルの役割: ログ等の2行。既存の条件判定・イベント実行基盤は他作者。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Commands/FireEventNodeCommand.cs
// 帰属行: 2 / 35（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

// Assets/Scripts/Game/Commands/FireEventNodeCommand.cs
using UnityEngine;
using QFramework;

public class FireEventNodeCommand : AbstractCommand, IController
{
    private readonly string _nodeId;
    public FireEventNodeCommand(string nodeId) { _nodeId = nodeId; }

    // ★ これを実装することで、このコマンド自身を IController として渡せる
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;

    protected override void OnExecute()
    {
        var graph = this.GetModel<IEventGraphModel>();
        var node  = graph.Find(_nodeId);
        if (node == null)
        {
            Debug.LogWarning($"[Node] not found: {_nodeId}");
            return;
        }

        if (!node.CanFire(this)) 
        {
            Debug.Log($"[Node] CanFire NG: {_nodeId}");
            return;
        }
//------ 私の担当範囲 BEGIN ------
        
        Debug.Log($"[Node] Fire: {node}");
//------ 私の担当範囲 END ------

        node.Fire(this); // ← そのまま渡してOK
    }
}


