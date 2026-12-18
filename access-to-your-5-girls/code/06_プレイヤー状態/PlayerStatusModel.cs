// ============================================================
// 機能: プレイヤー状態の操作とモデル拡張
// このファイルの役割: 眠気・ストレスの上限値、SetStress、ClampStatus等の追加箇所。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Models/PlayerStatusModel.cs
// 帰属行: 51 / 153（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

//------ 私の担当範囲 BEGIN ------
using System;
//------ 私の担当範囲 END ------
using QFramework;
using UnityEngine;

public interface IPlayerStatusModel : IModel
{
    // --- HP ---
    BindableProperty<int> HP { get; }      // 現在HP
    BindableProperty<int> MaxHP { get; }   // 最大HP（動的変更も可）
    // --- 他パラメータ ---
    BindableProperty<int> Sleepness { get; } // 眠気
    BindableProperty<int> MaxSleepness { get; } // 最大眠気 (動的変更も可)a
    BindableProperty<int> Stress { get; }     // ストレス
//------ 私の担当範囲 BEGIN ------
    BindableProperty<int> MaxStress { get; }  // 最大ストレス
//------ 私の担当範囲 END ------
    
    String PlayerName { get; } //主人公の名前

    // --- 操作 ---
    void Damage(int amount);     // HPを減らす（0未満にならない）
    void Heal(int amount);       // HPを回復（MaxHPを超えない）
    void SetHP(int value);       // 直接セット（クランプあり）
    void SetMaxHP(int value);    // MaxHPを変更（HPもクランプ）
    void Sleep(int amount);      //Sleepness を回復(MaxSleepiness を超えない)
    void SetSleepness(int value); //sleepness を直接セット(クランプあり)
    void SetMaxSleepness(int value); // MaxSleepinessを変更 (Sleepinessもクランプ)
    void AddStress(int amount); // Stress を回復
//------ 私の担当範囲 BEGIN ------
    void SetStress(int value); // Stress を直接セット
    void SetMaxStress(int value); // MaxStressを変更
//------ 私の担当範囲 END ------
    
    void SetPlayerName(string name); //プレイヤーの名前を決定

    IEasyEvent OnChanged { get; } // まとめて変化を聞きたい場合
}

public class PlayerStatusModel : AbstractModel, IPlayerStatusModel
{
    public BindableProperty<int> HP        { get; private set; } = new BindableProperty<int>(100);
    public BindableProperty<int> MaxHP     { get; private set; } = new BindableProperty<int>(100);
    public BindableProperty<int> Sleepness { get; private set; } = new BindableProperty<int>(0);
    public BindableProperty<int> MaxSleepness { get; private set; } = new BindableProperty<int>(100);
    public BindableProperty<int> Stress     { get; private set; } = new BindableProperty<int>(0);
//------ 私の担当範囲 BEGIN ------
    public BindableProperty<int> MaxStress { get; private set; } = new BindableProperty<int>(100);
//------ 私の担当範囲 END ------

    public string PlayerName { get; private set; }

    private readonly EasyEvent _onChanged = new EasyEvent();
    public IEasyEvent OnChanged { get { return _onChanged; } }

    protected override void OnInit()
    {
//------ 私の担当範囲 BEGIN ------
        // 既定: MaxHP=100, HP=100, MaxSleepiness=100, Sleepiness=0, MaxStress=100, Stress=0
        ClampStatus(HP,MaxHP);
//------ 私の担当範囲 END ------
        ClampStatus(Sleepness,MaxSleepness);
//------ 私の担当範囲 BEGIN ------
        ClampStatus(Stress,MaxStress);
//------ 私の担当範囲 END ------
    }

    public void Damage(int amount)
    {
        if (amount <= 0) return;
        SetHP(HP.Value - amount);
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        SetHP(HP.Value + amount);
    }
//------ 私の担当範囲 BEGIN ------
    
//------ 私の担当範囲 END ------
    public void SetHP(int value)
    {
        int clamped = Mathf.Clamp(value, 0, Mathf.Max(1, MaxHP.Value));
        if (HP.Value != clamped)
        {
            HP.Value = clamped;
            _onChanged.Trigger();
        }
    }
//------ 私の担当範囲 BEGIN ------
    
//------ 私の担当範囲 END ------
    public void SetMaxHP(int value)
    {
        int newMax = Mathf.Max(1, value);
        if (MaxHP.Value != newMax)
        {
            MaxHP.Value = newMax;
//------ 私の担当範囲 BEGIN ------
            ClampStatus(HP,MaxHP);
            _onChanged.Trigger();
        }
    }
    
    public void Sleep(int amount)
    {
//------ 私の担当範囲 END ------
        SetSleepness(Sleepness.Value + amount);
//------ 私の担当範囲 BEGIN ------
    }
    
//------ 私の担当範囲 END ------
    public void SetSleepness(int value)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        int clamped = Mathf.Clamp(value, 0, Mathf.Max(1, MaxSleepness.Value));
        if (Sleepness.Value != clamped)
//------ 私の担当範囲 BEGIN ------
        {
//------ 私の担当範囲 END ------
            Sleepness.Value = clamped;
//------ 私の担当範囲 BEGIN ------
            _onChanged.Trigger();
        }
    }
    
//------ 私の担当範囲 END ------
    public void SetMaxSleepness(int value)
    {
        int newMax = Mathf.Max(1, value);
        if (MaxSleepness.Value != newMax)
//------ 私の担当範囲 BEGIN ------
        {
//------ 私の担当範囲 END ------
            MaxSleepness.Value = newMax;
            ClampStatus(Sleepness,MaxSleepness);
            _onChanged.Trigger();
        }
    }

    public void AddStress(int amount)
//------ 私の担当範囲 BEGIN ------
    {
        SetStress(Stress.Value + amount);
    }

    public void SetStress(int value)
    {
        int clamped = Mathf.Clamp(value, 0, Mathf.Max(1, MaxStress.Value));
        if (Stress.Value != clamped)
        {
            Stress.Value = clamped;
            _onChanged.Trigger();
        }
    }

    public void SetMaxStress(int value)
//------ 私の担当範囲 END ------
    {
        int newMax = Mathf.Max(1, value);
//------ 私の担当範囲 BEGIN ------
        if (MaxStress.Value != newMax)
        {
            MaxStress.Value = newMax;
            ClampStatus(Stress,MaxStress);
            _onChanged.Trigger();
        }
    }
//------ 私の担当範囲 END ------
    
//------ 私の担当範囲 BEGIN ------
    private void ClampStatus(BindableProperty<int> status, BindableProperty<int> maxstatus)//ステータスの値と最大値を与えることでクランプする関数
//------ 私の担当範囲 END ------
    {
//------ 私の担当範囲 BEGIN ------
        int clamped = Mathf.Clamp(status.Value, 0, Mathf.Max(1, maxstatus.Value));
        if (status.Value != clamped) status.Value = clamped;
//------ 私の担当範囲 END ------
    }

    public void SetPlayerName(string name)
    {
        PlayerName = name;
    }
}

