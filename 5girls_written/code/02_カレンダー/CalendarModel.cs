// ============================================================
// 機能: カレンダーの初期実装と日付管理
// このファイルの役割: 現在の日付・予定を管理。現在の共同編集箇所を確認。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Models/CalendarModel.cs
// 帰属行: 25 / 93（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

//------ 私の担当範囲 BEGIN ------
using System.Collections;
//------ 私の担当範囲 END ------
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using UnityEngine;
using QFramework;
//------ 私の担当範囲 END ------
using Unity.VisualScripting;
//------ 私の担当範囲 BEGIN ------
using UnityEngine.UIElements;

//------ 私の担当範囲 END ------
public interface ICalendarModel : IModel
//------ 私の担当範囲 BEGIN ------
{
//------ 私の担当範囲 END ------
    public List<CalendarDayModel> Days { get; }

    //EasyEventの購読に必要
//------ 私の担当範囲 BEGIN ------
    IReadonlyBindableProperty<int> TotalDayNumber { get; } //日数(ゲーム全体)(一か月とする)
//------ 私の担当範囲 END ------
    IReadonlyBindableProperty<int> CurrentDay { get; } //現在の日数
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnSetEvent { get; }
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnClearEvent { get; }


    //Controllerからの呼び出し
    public void SetTotaldayNumber(int newTotalDayNumber);
    public void SetCurrentDay(int newDayIndex);
    public void SetEvent(int dayIndex, string time, EventData eventName);
    public void ClearEvent(int dayIndex, string time);

    public void AdvanceDays(int daysToAdvance = 1); //全リスト要素(CalendarWeekDay)の日付経過処理
//------ 私の担当範囲 BEGIN ------
}
//------ 私の担当範囲 END ------

public class CalendarModel : AbstractModel, ICalendarModel
//------ 私の担当範囲 BEGIN ------
{
//------ 私の担当範囲 END ------
    //----private----
    List<CalendarDayModel> _days = new List<CalendarDayModel>();
//------ 私の担当範囲 BEGIN ------
    private BindableProperty<int> _totalDayNumber = new BindableProperty<int>(15);
//------ 私の担当範囲 END ------
    private BindableProperty<int> _currentDay = new BindableProperty<int>(0);

    //----Public----
    public List<CalendarDayModel> Days => _days;
//------ 私の担当範囲 BEGIN ------
    public IReadonlyBindableProperty<int> TotalDayNumber => _totalDayNumber;
//------ 私の担当範囲 END ------
    public IReadonlyBindableProperty<int> CurrentDay => _currentDay;
    public EasyEvent<(int DayIndex, bool IsPassed)> OnChangedPassed { get; } = new EasyEvent<(int, bool)>();
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnSetEvent { get; } = new EasyEvent<(int, string, EventData)>();
    public EasyEvent<(int dayIndex, string time, EventData eventData)> OnClearEvent { get; } = new EasyEvent<(int, string, EventData)>();
//------ 私の担当範囲 BEGIN ------

    protected override void OnInit()
    {
        for (int i = 0; i < TotalDayNumber.Value; i++) //チュートリアル + 全日数の初期化
        {
//------ 私の担当範囲 END ------
            CalendarDayModel dayModel = new CalendarDayModel(i);
            _days.Add(dayModel);

            //DayModelから購読＆Controllerに発行
            dayModel.OnSetEvent.Register(data => OnSetEvent.Trigger(data));
            dayModel.OnClearEvent.Register(data => OnClearEvent.Trigger(data));
//------ 私の担当範囲 BEGIN ------
        }
    }

//------ 私の担当範囲 END ------
    //----Set---
    public void SetTotaldayNumber(int newTotalDayNumber)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        if (newTotalDayNumber <= 0) return;
        _totalDayNumber.Value = newTotalDayNumber;
    }
    
    public void SetCurrentDay(int newCurrentDay)
    {
        _currentDay.Value = newCurrentDay;
    }

    public void SetEvent(int dayIndex, string time, EventData eventData) // 日にち, 時間, イベント名の順
    {
        _days[dayIndex].SetEvent(time, eventData);
    }

    public void ClearEvent(int dayIndex, string time)
    {
        _days[dayIndex].ClearEvent(time);
    }
    

    //-----Get------
    public bool GetIsFree(int dayIndex, string time)
    {
        return _days[dayIndex].GetIsFree(time);
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

    //----Logic----
    public void AdvanceDays(int daysToAdvance = 1)
//------ 私の担当範囲 BEGIN ------
    {
        if (CurrentDay.Value + daysToAdvance > TotalDayNumber.Value) return;

//------ 私の担当範囲 END ------
        _currentDay.Value += daysToAdvance;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

}