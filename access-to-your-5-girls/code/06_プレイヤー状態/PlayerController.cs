// ============================================================
// 機能: プレイヤー状態の操作とモデル拡張
// このファイルの役割: 最初に読む。HealHP、Sleep、AddStressの委譲。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Controllers/PlayerController.cs
// 帰属行: 70 / 82（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using QFramework;
using UnityEngine;

public class PlayerController : MonoBehaviour, IController
{

    private IPlayerStatusModel _playerModel;

    private int HealValue;//HPの回復値(動的変更可能)
    private int HealSleepnessValue;//Sleepinessの回復量(動的変更可能)
    private int HealStressValue;//Stressの回復量(動的変更可能)
    
    
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
    
    // Start is called before the first frame update
    void Start()
    {
        _playerModel = this.GetModel<IPlayerStatusModel>();
        HealValue = 50;
        HealSleepnessValue = 50;
        HealStressValue = 50;
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            HealHP(HealValue);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Sleep(HealSleepnessValue);
        }

        if (Input.GetKey(KeyCode.Alpha3))
        {
            HealStress(HealStressValue);
        }
        */
    }

    public void HealHP(int value)
    {
        _playerModel.Heal(value);
    }

    public void SetHealValue(int getvalue)
    {
        this.HealValue = getvalue;
    }

    public void Sleep(int value)
    {
        _playerModel.Sleep(value);
    }

    public void SetHealSleepnessValue(int getvalue)
    {
        this.HealSleepnessValue = getvalue;
    }

    public void AddStress(int value)
    {
        _playerModel.AddStress(value);
    }

    public void SetHealStressValue(int getvalue)
    {
        this.HealStressValue = getvalue;
    }

    public void SetName(string name)
    {
        this.SendCommand(new NameSetCommand(name));
    }
}
