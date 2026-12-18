// ============================================================
// 機能: 時刻に応じたイベントの検索と発火
// このファイルの役割: 最初に読む。InitializeList、Get、Contains。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Models/EventNodeRegistryModel.cs
// 帰属行: 107 / 110（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;


public interface IEventNodeRegistryModel : IModel
{
    // 渡された時間をfireTimeとして持っているEventNodes内のEventNodeをリストとして列挙する
    List<EventNode> Get(string fireTime);
    
    // Time(時間)に何個予定が入っているか
    int Contains(string fireTime);

    //日付を入力して、それの日付でリストを初期化する関数
    void InitializeList(int dayNumber);

    /// <summary>登録数</summary>
    int Count { get; }
}
public class EventNodeRegistryModel : AbstractModel, IEventNodeRegistryModel
{
    public List<EventNode> EventNodes = new List<EventNode>();
    //Event Node の リスト
    
    protected override void OnInit()//初期値は0日目として管理、同じくイベントノードはEventNodesファイル直下にDay◯として日付ごとに管理
    {
        var all = Resources.LoadAll<EventNode>("ScriptableObjects/EventNodes/Day0");
        foreach (var e in all)
        {
            if (String.IsNullOrEmpty(e.fireTime))
            {
                Debug.LogError($"[EventNodeRegistry] {e.name} の fireTime が空です。");
                continue;
            }

            EventNodes.Add(e);
            //ForDebug
            Debug.Log(e.nodeId);
            Debug.Log(e.fireTime);
        }
    }

    public List<EventNode> Get(string fireTime)
    {
        List<EventNode> searchedEventNodes = new List<EventNode>();
        foreach (var e in EventNodes)
        {
            if (e.fireTime == fireTime)
            {
                searchedEventNodes.Add(e);
            }
        }

        if (searchedEventNodes.Count == 0)
        {
            return null;
        }
        else
        {
            return searchedEventNodes;
        }
    }

    public int Contains(string fireTime)
    {
        int count = 0;
        foreach (var e in EventNodes)
        {
            if (e.fireTime == fireTime)
            {
                count++;
            }
        }

        return count;
    }
    
    public int Count => EventNodes.Count;
    
    public void InitializeList(int dayNumber)
    {
        if (dayNumber < 0) return;

        EventNodes.Clear();
    
        Debug.Log(dayNumber);
        
        string path = "ScriptableObjects/EventNodes/Day" + dayNumber.ToString();
        Debug.Log("path");
        Debug.Log(path);
        var all = Resources.LoadAll<EventNode>(path);

        foreach (var e in all)
        {
            if (String.IsNullOrEmpty(e.fireTime))
            {
                Debug.LogError($"[EventNodeRegistry] {e.name} の fireTime が空です。");
                continue;
            }

            EventNodes.Add(e);
            //ForDebug
            Debug.Log(e.nodeId);
            Debug.Log(e.fireTime);
        }

    }
}
