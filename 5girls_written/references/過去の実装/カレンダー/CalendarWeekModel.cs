// ============================================================
// 機能: カレンダーの過去の実装
// このファイルの役割: 初期の週・日付管理。後に他作者がCalendarModelへ改名・再構成。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/QFramework/Models/CalendarWeekModel.cs
// 帰属行: 65 / 65（元ファイルの空行・コメント含む）
// 対象版: 過去の実装 e729d18a
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;
using UnityEngine.UIElements;

public interface ICalendarWeekModel : IModel
{
    BindableProperty<int> DateNumber { get; }//日数(ゲーム全体)
    BindableProperty<int> DayCount { get; }//日数カウント用
    List<CalendarDayModel> WeekDays { get; }//本体,index 0　をチュートリアルとして扱い それ以降 index 1 = 1日目...となる

    public void AddDay();//日数の動的追加関数
    public void SetDayNumber(int newDayNumber);//日数の更新
    public int GetDateNumber();
    public void UpdateDay();//全リスト要素(CalendarWeekDay)の日付経過処理
    
    IEasyEvent OnChanged { get; }
}
public class CalendarWeekModel : AbstractModel, ICalendarWeekModel
{
    public BindableProperty<int> DateNumber { get; } = new BindableProperty<int>(15);
    public BindableProperty<int> DayCount { get; } = new BindableProperty<int>(0);
    public List<CalendarDayModel> WeekDays { get; } = new List<CalendarDayModel>();
    
    private readonly EasyEvent _onChanged = new EasyEvent();
    public IEasyEvent OnChanged { get { return _onChanged; } }

    protected override void OnInit()
    {
        for (int i = 0; i < DateNumber.Value; i++)//チュートリアル + 全日数の初期化
        {
            WeekDays.Add(new CalendarDayModel(i));
        }
    }

    public void AddDay()
    {
        WeekDays.Add(new CalendarDayModel(DateNumber.Value));
        SetDayNumber(DateNumber.Value + 1);
    }

    public void SetDayNumber(int newDayNumber)
    {
        if (newDayNumber <= 0) return;
        DateNumber.Value = newDayNumber;
        _onChanged.Trigger();
    }

    public int GetDateNumber()
    {
        return DateNumber.Value;
    }

    public void UpdateDay()
    {
        if (DayCount.Value + 1 > DateNumber.Value) return;
        DayCount.Value++;
        foreach(CalendarDayModel day in WeekDays)
        {
            day.ProcessDay();
        }
        _onChanged.Trigger();
    }
}
