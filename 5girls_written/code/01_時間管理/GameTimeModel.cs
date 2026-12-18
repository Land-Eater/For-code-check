// ============================================================
// 機能: ゲーム内の時間管理
// このファイルの役割: 最初に読む。InitializeTime、MinuteToHour、ToStringFormat。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Models/GameTimeModel.cs
// 帰属行: 117 / 130（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public interface IGameTimeModel : IModel
{
    BindableProperty<int> Hour { get; }
    BindableProperty<int> Minute { get; }
    BindableProperty<string> Time { get; }

    public void InitializeTime(int hour, int minute);//1日の始まりなどに使用する初期化関数
    public void SetHour(int hour);//時間セット関数
    public void SetMinute(int minute);//分セット関数
    public void SetTime(string time);//Time セット関数
    public void ClampHour();//Hourのクランプ関数
    public void ClampMinute();
    public void MinuteToHour();//60分以上の分を時間に変換する関数
    public void ToStringFormat();//時間を string 型に変換する関数
    public void ForwardTime();//1分進める関数
    public void ForwardTime(int minutes);//任意の分数進める関数
    
}
public class GameTimeModel : AbstractModel, IGameTimeModel
{
    public BindableProperty<int> Hour { get; private set; } = new BindableProperty<int>(0);
    public BindableProperty<int> Minute { get; private set; } = new BindableProperty<int>(0);
    public BindableProperty<string> Time { get; private set; } = new BindableProperty<string>();

    // Start is called before the first frame update
    void Start()
    {
        InitializeTime(0,0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void OnInit()
    {
        InitializeTime(0,0);
        Debug.Log("Initialized");
    }

    public void InitializeTime(int hour, int minute)
    {
        SetHour(hour);
        SetMinute(minute);
        MinuteToHour();
        ToStringFormat();
    }

    public void SetHour(int hour)
    {
        //if (hour >= 24) return;
        if (hour < 0) return;
        Hour.Value = hour;
        ToStringFormat();
    }

    public void SetMinute(int minute)
    {
        //if (minute >= 60) return;
        if (minute < 0) return;
        Minute.Value = minute;
        ToStringFormat();
    }

    public void SetTime(string time)
    {
        if (String.IsNullOrEmpty(time)) return;
        Time.Value = time;
        
    }

    public void ClampHour()
    {
        int clamped = Mathf.Clamp(Hour.Value, 0, 23);
        if (Hour.Value != clamped) Hour.Value = clamped;
    }

    public void ClampMinute()
    {
        int clamped = Mathf.Clamp(Minute.Value, 0, 59);
        if (Minute.Value != clamped) Minute.Value = clamped;
    }

    public void MinuteToHour()
    {
        Debug.Log("Start");
        if (Minute.Value < 60) return;
        Debug.Log("End1");
        SetHour(Hour.Value + (Minute.Value / 60));
        SetMinute(Minute.Value % 60);
        ToStringFormat();
        Debug.Log("End2");
    }

    public void ToStringFormat()
    {
        SetTime(Hour.Value.ToString("00") + ":" + Minute.Value.ToString("00"));
    }

    public void ForwardTime()
    {
        SetMinute(Minute.Value + 1);
        MinuteToHour();
    }

    public void ForwardTime(int minutes)
    {
        // 現在を分に
        int current = Hour.Value * 60 + Minute.Value;
        
        int total = current + minutes;
        int day = 24 * 60;
        total = ((total % day) + day) % day;

        // 反映
        int newHour = total / 60;
        int newMinute = total % 60;
        SetHour(newHour);
        SetMinute(newMinute);
        ToStringFormat();
    }
}
