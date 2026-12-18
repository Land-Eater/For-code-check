// ============================================================
// 機能: カレンダーの初期実装と日付管理
// このファイルの役割: 最初に読む。DayTimeTable、SetEvent、ClearEvent。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Models/CalendarDayModel.cs
// 帰属行: 36 / 91（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

//------ 私の担当範囲 BEGIN ------
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

//------ 私の担当範囲 END ------
public struct EventData
{
    public string EventName;
    public Color EventColor;
}

public class CalendarDayModel : AbstractModel
//------ 私の担当範囲 BEGIN ------
{

//------ 私の担当範囲 END ------
    //----private----
    private int _thisDay = 0;
//------ 私の担当範囲 BEGIN ------

    //string型で "12:00" といった感じで 半角数字と 半角":"で記述
//------ 私の担当範囲 END ------
    //その日の予定を15分単位で管理するタイムテーブル, OnInitで初期化
    private Dictionary<string, EventData> _dayTimeTable = new Dictionary<string, EventData>();
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    //----public----   
    public Dictionary<string, EventData> DayTimeTable => _dayTimeTable; 
    public int ThisDay => _thisDay;
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnSetEvent { get; } = new EasyEvent<(int, string, EventData)>();
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnClearEvent { get; } = new EasyEvent<(int, string, EventData)>();
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------

    //----Instance----
    public CalendarDayModel(int dayIndex)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        _thisDay = dayIndex;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

    protected override void OnInit() { }
    

    //-------Set------
//------ 私の担当範囲 BEGIN ------

    public void SetThisDay(int dayNumber)
    {
        if (dayNumber <= 0) return;
//------ 私の担当範囲 END ------
        _thisDay = dayNumber;
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    public void SetEvent(string time, EventData eventData)
//------ 私の担当範囲 BEGIN ------
    {
        if (String.IsNullOrEmpty(time)) return;
//------ 私の担当範囲 END ------
        if (String.IsNullOrEmpty(eventData.EventName)) return;

        _dayTimeTable.Add(time, eventData);
        OnSetEvent.Trigger((ThisDay, time, eventData));
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
   public void ClearEvent(string time)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        if (_dayTimeTable.ContainsKey(time))
//------ 私の担当範囲 BEGIN ------
        {
//------ 私の担当範囲 END ------
            EventData eventName = _dayTimeTable[time];
            _dayTimeTable.Remove(time);
            OnClearEvent.Trigger((ThisDay,time,eventName));
        }
    }

    //--------Get--------
    public bool GetIsFree(string time)
    {
        if (_dayTimeTable.ContainsKey(time))
        {
            if (!String.IsNullOrEmpty(_dayTimeTable[time].EventName))
            {
                return false;
            }
//------ 私の担当範囲 BEGIN ------

            return true;
        }

        return true;
    }
//------ 私の担当範囲 END ------

    public EventData GetEventData(string time)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        if (String.IsNullOrEmpty(time)) return new EventData{EventName = "", EventColor = Color.red};
        if (_dayTimeTable.ContainsKey(time))
//------ 私の担当範囲 BEGIN ------
        {
//------ 私の担当範囲 END ------
            return _dayTimeTable[time];
//------ 私の担当範囲 BEGIN ------
        }

//------ 私の担当範囲 END ------
        return new EventData{ EventName = "", EventColor = Color.red };
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
}