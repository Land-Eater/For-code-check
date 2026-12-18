// ============================================================
// 機能: 機能の確認用コードとデータ
// このファイルの役割: 既存の起動対象を変更。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForDebug/DialogDebugger.cs
// 帰属行: 2 / 34（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using UnityEngine;
using QFramework;

public class DialogDebugger : MonoBehaviour, IController
{
    void Start()
    {
        var _ = GameArchitecture.Interface; // 起動
        
        this.SendCommand(new FireEventNodeCommand("day00_chat01_rine_Mashiro_predate1"));
        //this.SendCommand(new FireEventNodeCommand("A1_WL_Ramune_D08_1700_rine_Ramune_PreDate5_InviteRoundTwo"));
        //this.SendCommand(new FireEventNodeCommand("AppearTest.Chat"));
        //this.SendCommand(new FireEventNodeCommand("SavePoint.Chat"));
        
        //Add
        //this.SendCommand(new FireEventNodeCommand("day09_A1_WL_true_D09_0800_event_Master_CollectNote")); 
        //this.SendCommand(new FireEventNodeCommand("day09_A1_WL_true_D09_1300_event_Mashiro_TellHimari"));  
        
        //即死テスト用
        //this.SendCommand(new FireEventNodeCommand("day05_chat06_Ramune_date2"));
        //this.SendCommand(new FireEventNodeCommand("Shuka_D10_0800_event_Shuka_AnalizeNote"));
        //this.SendCommand(new FireEventNodeCommand("_Debug"));
        //this.SendCommand(new FireEventNodeCommand("D10_0730_event_Mashiro_Touch"));
        //this.SendCommand(new FireEventNodeCommand("A.Day1.Rine01"));
        //this.SendCommand(new FireEventNodeCommand("day04_chat02_Shion_date1"));
        //this.SendCommand(new FireEventNodeCommand("day01_chat01_Mashiro_date1"));
        //this.SendCommand(new FireEventNodeCommand("StatusTest.Chat"));
        //this.SendCommand(new StartNodeSequenceCommand("A.Day1.Chat01", "A.Day1.Chat02"));
//------ 私の担当範囲 BEGIN ------
        //this.SendCommand(new FireEventNodeCommand("_DebugForDailyEvent"));
        
//------ 私の担当範囲 END ------
        //this.SendCommand(new FireEventNodeCommand("TestForAdvanceDayJson"));
    }
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
}