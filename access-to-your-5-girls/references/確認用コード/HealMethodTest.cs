// ============================================================
// 機能: 機能の確認用コードとデータ
// このファイルの役割: 状態変更の確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForDebug/HealMethodTest.cs
// 帰属行: 29 / 32（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using QFramework;
using UnityEngine;

public class HealMethodTest : MonoBehaviour , IController
{
    private IPlayerStatusModel _playerModel;
    public PlayerController pc;
    
    // Start is called before the first frame update
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
    void Awake()
    {
        _playerModel = this.GetModel<IPlayerStatusModel>();
        pc.HealHP(-50);
        Debug.Log("Heal HP");
        Debug.Log(_playerModel.HP.Value);
        pc.Sleep(50);
        Debug.Log("Sleep");
        Debug.Log(_playerModel.Sleepness.Value);
        pc.AddStress(50);
        Debug.Log("Heal Stress");
        Debug.Log(_playerModel.Stress.Value);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
