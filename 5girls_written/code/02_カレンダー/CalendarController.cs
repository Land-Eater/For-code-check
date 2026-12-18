// ============================================================
// 機能: カレンダーの初期実装と日付管理
// このファイルの役割: ModelとViewの接続。本人の初期実装から他作者の更新を含む。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Controllers/CalendarController.cs
// 帰属行: 23 / 96（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;
//------ 私の担当範囲 BEGIN ------
using System.Collections;
using System.Collections.Generic;
using QFramework;
//------ 私の担当範囲 END ------
using QFramework.Views;
//------ 私の担当範囲 BEGIN ------
using UnityEngine;

public class CalendarController : MonoBehaviour, IController
{
//------ 私の担当範囲 END ------
    [SerializeField] List<Color> typeColors = new List<Color>();

    [Header("Reference")]
    [SerializeField] private CalendarView calendarView;

    [SerializeField] private bool verboseLog = false;

    public static CalendarController Instance { get; private set; }

    private ICalendarModel _calendarModel;
//------ 私の担当範囲 BEGIN ------
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
//------ 私の担当範囲 END ------

    void Awake()
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        Instance = this;
        _calendarModel = this.GetModel<ICalendarModel>();

        //Modelから購読
//------ 私の担当範囲 BEGIN ------
        _calendarModel.TotalDayNumber.RegisterWithInitValue(date => OnChangeDate(date));
//------ 私の担当範囲 END ------
        _calendarModel.CurrentDay.RegisterWithInitValue(day => OnChangeDay(day-1));
        _calendarModel.OnSetEvent.Register(data => OnSetEvent(data.dayIndex, data.time, data.eventData));
        _calendarModel.OnClearEvent.Register(data => OnClearEvent(data.dayIndex, data.time, data.eventData));

        //Viewから購読
        calendarView.OnClick.Register(day => calendarView.ShowEventDescription(_calendarModel.Days[day].DayTimeTable));
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    //public Method
    public void SetEvent(int dayIndex, string time, string eventName, int type)
    {
        _calendarModel.SetEvent(dayIndex, time, new EventData { EventName = eventName, EventColor = typeColors[type] });
    }
    public void AdvanceDays() => _calendarModel.AdvanceDays();


    /*
//------ 私の担当範囲 BEGIN ------
    void Update()
    {
//------ 私の担当範囲 END ------
        //Debug
//------ 私の担当範囲 BEGIN ------
        if (Input.GetKeyDown(KeyCode.Q))
        {
//------ 私の担当範囲 END ------
            _calendarModel.AdvanceDays();
//------ 私の担当範囲 BEGIN ------
        }

//------ 私の担当範囲 END ------
        if (Input.GetKeyDown(KeyCode.E))
//------ 私の担当範囲 BEGIN ------
        {
//------ 私の担当範囲 END ------
            _calendarModel.SetEvent(2, "18:00", new EventData { EventName = "RedEvent", EventColor = Color.red});
//------ 私の担当範囲 BEGIN ------
        }
//------ 私の担当範囲 END ------
        if (Input.GetKeyDown(KeyCode.R))
        {
            _calendarModel.SetEvent(2, "20:00", new EventData {EventName = "BlueEvent", EventColor =   Color.blue});
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            _calendarModel.ClearEvent(2, "20:00");
        }
        
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
    */
    
    //Viewに送る
    private void OnChangeDate(int date)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        if (verboseLog) Debug.Log("Date" + date);
        calendarView.SetCellSize(date);
        calendarView.InstantiateDays(date);

    }

    private void OnChangeDay(int dayIndex)
    {
        if (verboseLog) Debug.Log("CurrentDay" + (dayIndex + 1));
        calendarView.ChangeDayCursor(dayIndex);
    }
    
    private void OnSetEvent(int dayIndex, string time, EventData eventData)
    {
        if (verboseLog) Debug.LogFormat("OnSetEvent; day:{0}, time:{1}, name{2}", dayIndex+1, time, eventData);
        calendarView.InstantiateEvent(dayIndex, time, eventData);

    }
    void OnClearEvent(int dayIndex, string time, EventData eventData)
    {
        if (verboseLog) Debug.LogFormat("OnClearEvent; day:{0}, time:{1}, name{2}", dayIndex+1, time, eventData);
        calendarView.DestroyEvent(dayIndex, time);
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
}