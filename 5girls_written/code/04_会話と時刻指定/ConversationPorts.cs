// ============================================================
// 機能: 会話JSONからの時刻指定
// このファイルの役割: SetTimeという通知口の追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForConversation/Systems/Ports/ConversationPorts.cs
// 帰属行: 1 / 21（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;

public sealed class ConversationPorts
{
    // 時間・カレンダー
    public Action<int> ForwardTime;                        // 分進める
    public Action AdvanceDayAndRefreshCalendar;            // 1日進め＋再初期化
    public Action<int,string,string,int> SetCalendarEvent; // dayIndex0, HH:mm, name, type
//------ 私の担当範囲 BEGIN ------
    public Action<string> SetTime;                       // LandEater追加, hour min
//------ 私の担当範囲 END ------

    // メモ
    public Action<string,string> UpdateMemo;               // (key, word)

    // 履歴
    public Action<string> MarkNodeCompleted;               // nodeId

    // ステータス
    public Action<string,int> AddAffinity;                 // (heroineId, delta)
    public Action<string,int> AddTrust;
    public Action<string,int> AddYandere;
}