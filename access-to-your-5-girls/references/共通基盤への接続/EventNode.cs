// ============================================================
// 機能: 既存基盤への接続と日付の保存
// このファイルの役割: fireTimeとeventDayの2フィールド追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/SOScripts/EventNode.cs
// 帰属行: 2 / 51（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using UnityEngine;
using System.Collections.Generic;
using QFramework;

[CreateAssetMenu(menuName = "Game/Event Node", fileName = "event_")]
public class EventNode : ScriptableObject
{
    [Header("Identity")]
    public string nodeId;
    public string characterId;
//------ 私の担当範囲 BEGIN ------
    public string fireTime;//以下二つ、LandEater追加、発火する時間とその日時
    public int eventDay;
//------ 私の担当範囲 END ------

    [Header("On Fire")]
    public List<EventCommandSO> commands = new List<EventCommandSO>();
    
    [Header("Date Event")]
    [Tooltip("True の場合、このノードは全画面のデート用ウィンドウで処理。")]
    public bool isDateEvent = false;
    
    [Header("SavePoint")]
    [Tooltip("trueの場合、全画面表示にして、PopUP時に上下にスライドして表示する")]
    public bool isSavePoint = false;
    
    public bool CanFire(IController ctx) => true;

    public void Fire(IController ctx)
    {
        Debug.Log("Fire:" + isSavePoint);
        if (isSavePoint)
        {
            DialogueUIManager.Instance?.EnableMode(2);
        }
        if (isDateEvent)
        {
            DialogueUIManager.Instance?.ApplyDateBgmForCharacter(characterId);
            DialogueUIManager.Instance?.EnableMode(1);
        }
            

        // コマンド実行
        if (commands != null)
        {
            for (int i = 0; i < commands.Count; i++)
            {
                var cmd = commands[i];
                if (cmd != null) cmd.Execute(ctx);
            }
        }
    }
}